using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using myShop.BLL.QueryParams;
using myShop.BLL.Services.Interfaces;

namespace myshop.PL.Controllers
{
    public class AdminController : Controller
    {
        private readonly IOrderService _orderService;

        public AdminController(IOrderService orderService)
        {
            _orderService = orderService;

        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> AdminOrders(
            [FromQuery] OrderQueryParams queryParameter)
        {
            var orders = await _orderService
                .GetAllOrdersAsync(queryParameter);

            return View(orders);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> AdminDetails(Guid id)
        {
            var order = await _orderService.GetOrderDetailsAsync(id);

            if (order is null)
                return NotFound();

            return View(order);
        }
    }
}
