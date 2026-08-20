using myshop.Entities.Models;
using myShop.BLL.DTOS;
using myShop.BLL.QueryParams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myShop.BLL.Services.Interfaces
{
    public interface IOrderService
    {

        Task<Order> CreatePendingOrderAsync(
            CheckOutDTO checkout,
            string userId);

        Task<bool> MarkOrderAsPaidAsync(Guid orderId);

        // used by the Stripe cancel redirect, where we trust the orderId from our own CancelUrl
        Task<bool> CancelOrderAsync(Guid orderId);

        // used when the customer cancels from "My Orders" - only lets them cancel their own order
        Task<bool> CancelOrderAsync(Guid orderId, string userId);

        Task<List<Order>> GetOrdersByUserAsync(string userId);

        // returns null if the order doesn't exist OR doesn't belong to userId
        Task<Order?> GetOrderDetailsAsync(Guid orderId);

        Task<Order?> GetOrderDetailsAsync(Guid orderId, string userId);

        Task<PaginatedList<OrderDTO>> GetAllOrdersAsync(
            OrderQueryParams queryParameter);
    }
}
