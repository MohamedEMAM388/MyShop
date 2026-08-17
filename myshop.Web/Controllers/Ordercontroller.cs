using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using myShop.BLL.DTOS;
using myShop.BLL.Services.Interfaces;
using Stripe.Checkout;
using System.Security.Claims;

namespace myshop.PL.Controllers
{
    public class Ordercontroller : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ICartService _cartService;
        private readonly IPaymentService _paymentService;
        public Ordercontroller(IOrderService orderService , ICartService cartService, 
                        IPaymentService paymentService)
        {
            _orderService = orderService;
            _cartService = cartService;
            _paymentService = paymentService;
        }
        public async Task<IActionResult> Index()
        {
            var cart =  _cartService.GetCart();
            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CheckOutDTO checkOut)
        {
            if (!ModelState.IsValid)
                return View("Index", _cartService.GetCart());

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var cart = _cartService.GetCart();

            if (cart.Items.Count == 0)
            {
                ModelState.AddModelError(
                    "",
                    "Your cart is empty.");

                return View("Index", cart);
            }

            // 1. Create Pending Order
            var order = await _orderService.CreatePendingOrderAsync(
                checkOut,
                userId);

            // 2. Create Stripe Checkout Session
            var paymentUrl = await _paymentService.CreateCheckoutSessionAsync(
                checkOut,
                cart,
                userId,
                order.Id);

            // 3. Redirect user to Stripe
            return Redirect(paymentUrl);
        }

        [HttpGet]
        public async Task<IActionResult> Success(string session_id)
        {
            var service = new SessionService();

            var session = await service.GetAsync(session_id);

            if (session.PaymentStatus != "paid")
                return RedirectToAction("Cancel");

            var orderIdString = session.Metadata["OrderId"];

            if (!Guid.TryParse(orderIdString, out var orderId))
                return BadRequest();

            await _orderService.MarkOrderAsPaidAsync(orderId);

            _cartService.ClearCart();

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Cancel(Guid? orderId)
        {
            if (orderId.HasValue)
            {
                await _orderService.CancelOrderAsync(orderId.Value);
            }

            return View();
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> MyOrders()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var orders = await _orderService.GetOrdersByUserAsync(userId);

            return View(orders);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var order = await _orderService.GetOrderDetailsAsync(id, userId);

            if (order is null)
                return NotFound();

            return View(order);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelOrder(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var cancelled = await _orderService.CancelOrderAsync(id, userId);

            if (!cancelled)
            {
                TempData["Error"] = "This order can no longer be cancelled.";
            }

            return RedirectToAction("MyOrders");
        }
    }
}
