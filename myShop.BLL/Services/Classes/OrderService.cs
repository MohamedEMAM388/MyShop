using AutoMapper;
using Microsoft.AspNetCore.Identity;
using myshop.Entities.Models;
using myShop.BLL.DTOS;
using myShop.BLL.QueryParams;
using myShop.BLL.Services.EmailService;
using myShop.BLL.Services.Interfaces;
using myShop.BLL.Specifications;
using myShop.DAL.Models;
using myShop.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myShop.BLL.Services.Classes
{
    public class OrderService : IOrderService
    {
        private readonly ICartService _cartService;
        private readonly IEmailService _emailService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public OrderService(ICartService cartService , 
                    IEmailService emailService, IUnitOfWork unitOfWork ,
                    UserManager<ApplicationUser> userManager , IMapper mapper) 
        {
            _cartService = cartService;
            _emailService = emailService;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _mapper = mapper;
        }
  
        public async Task<Order> CreatePendingOrderAsync(
            CheckOutDTO checkout,
            string userId)
        {
            var cart = _cartService.GetCart();

            if (cart.Items.Count == 0)
                throw new Exception("Cart is empty");

            var order = new Order
            {
                Id = Guid.NewGuid(),
                ApplicationUserId = userId,
                OrderDate = DateTime.UtcNow,
                Name = checkout.Name,
                PhoneNumber = checkout.PhoneNumber,
                Address = checkout.Address,
                TotalPrice = cart.OrderTotal,
                Status = OrderStatus.Pending
            };

            foreach (var item in cart.Items)
            {
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Price = item.Price,
                    Quantity = item.Quantity
                });
            }

            await _unitOfWork
                .GetGenericRepository<Order, Guid>()
                .AddAsync(order);

            var result = await _unitOfWork.SaveChangesAsync() > 0;

            if (!result)
                throw new Exception("Unable to create order.");

            return order;
        }

        public async Task<bool> MarkOrderAsPaidAsync(Guid orderId)
        {
            var order = await _unitOfWork
                .GetGenericRepository<Order, Guid>()
                .GetByIdAsync(orderId);

            if (order is null)
                return false;

            order.Status = OrderStatus.Paid;

            _unitOfWork
                .GetGenericRepository<Order, Guid>()
                .Update(order);

            var result = await _unitOfWork.SaveChangesAsync() > 0;

            if (!result)
                return false;

            var user = await _userManager.FindByIdAsync(order.ApplicationUserId);

            if (user?.Email is not null)
            {
                await SendOrderConfirmationEmailAsync(
                    order,
                    user.Email);
            }

            _cartService.ClearCart();

            return true;
        }

        public Task<bool> CancelOrderAsync(Guid orderId)
        {
            return CancelOrderInternalAsync(orderId, userId: null);
        }

        public Task<bool> CancelOrderAsync(Guid orderId, string userId)
        {
            return CancelOrderInternalAsync(orderId, userId);
        }

        private async Task<bool> CancelOrderInternalAsync(Guid orderId, string? userId)
        {
            var order = await _unitOfWork
                .GetGenericRepository<Order, Guid>()
                .GetByIdAsync(orderId);

            if (order is null)
                return false;

            // when a userId is supplied (customer-initiated cancel), make sure they own the order
            if (userId is not null && order.ApplicationUserId != userId)
                return false;

            // Don't cancel an order that's already been paid or cancelled.
            if (order.Status != OrderStatus.Pending)
                return false;

            order.Status = OrderStatus.Cancelled;

            _unitOfWork
                .GetGenericRepository<Order, Guid>()
                .Update(order);

            return await _unitOfWork.SaveChangesAsync() > 0;
        }

        public async Task<List<Order>> GetOrdersByUserAsync(string userId)
        {
            return await _unitOfWork.OrderRepository.GetOrdersByUserAsync(userId);
        }

        public async Task<Order?> GetOrderDetailsAsync(Guid orderId, string userId)
        {
            var order = await _unitOfWork.OrderRepository.GetOrderWithDetailsAsync(orderId);

            if (order is null || order.ApplicationUserId != userId)
                return null;

            return order;
        }

        private async Task SendOrderConfirmationEmailAsync(
                           Order order ,string email)
        {
            var path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "EmailTemplates",
                "OrderConfirmation.html");

            var body = await File.ReadAllTextAsync(path);

            body = body.Replace("{{CustomerName}}", order.Name);
            body = body.Replace("{{OrderId}}", order.Id.ToString());
            body = body.Replace(
                "{{OrderDate}}",
                order.OrderDate.ToString("dd/MM/yyyy"));

            body = body.Replace("{{Status}}",order.Status.ToString());

            body = body.Replace("{{Address}}", order.Address);

            body = body.Replace("{{PhoneNumber}}",order.PhoneNumber);

            body = body.Replace("{{Total}}", order.TotalPrice.ToString("0.00"));

            var orderItems = "";

            foreach (var item in order.OrderItems)
            {
                orderItems += $"""
            <div style="padding:10px 0; border-bottom:1px solid #eee;">
                <strong>Product ID:</strong> {item.ProductId}
                <span style="float:right;">
                    {item.Quantity} × ${item.Price:0.00}
                </span>
            </div>
            """;
            }

            body = body.Replace("{{OrderItems}}", orderItems);

            await _emailService.SendAsync(
                email,
                "Order Confirmation - myShop",
                body);
        }



        public async Task<PaginatedList<OrderDTO>> GetAllOrdersAsync(
            OrderQueryParams queryParameter)
        {
            // 1. Create specification
            var spec = new OrderSpecification(queryParameter);

            // 2. Get paginated orders
            var repo = _unitOfWork
                .GetGenericRepository<Order, Guid>();

            var orders = await repo
                .GetAllWithSpecification(spec);

            // 3. Get total orders count
            var totalCount = await repo.CountAsync();

            // 4. Map Order -> OrderDTO
            var orderDtos = _mapper
                .Map<List<OrderDTO>>(orders);

            // 5. Return paginated result
            return new PaginatedList<OrderDTO>(
                orderDtos,
                totalCount,
                queryParameter.PageIndex,
                queryParameter.PageSize);
        }

        public async Task<Order?> GetOrderDetailsAsync(Guid orderId)
        {
            return await _unitOfWork
                .OrderRepository
                .GetOrderWithDetailsAsync(orderId);
        }
    }
}
