using myshop.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace myShop.DAL.Repositories.Interfaces
{
    public interface IOrderRepository : IGenericRepository<Order, Guid>
    {
        // orders for a specific customer, newest first (no item details needed for the list page)
        Task<List<Order>> GetOrdersByUserAsync(string userId);

        // a single order with its items + product info loaded, for the details page
        Task<Order?> GetOrderWithDetailsAsync(Guid orderId);
    }
}
