using Microsoft.EntityFrameworkCore;
using myshop.DataAccess;
using myshop.Entities.Models;
using myShop.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace myShop.DAL.Repositories.Classes
{
    public class OrderRepository : GenericRepository<Order, Guid>, IOrderRepository
    {
        private readonly ApplicationDbContext _applicationDb;

        public OrderRepository(ApplicationDbContext applicationDb) : base(applicationDb)
        {
            _applicationDb = applicationDb;
        }

        public async Task<List<Order>> GetOrdersByUserAsync(string userId)
        {
            return await _applicationDb.Orders
                .AsNoTracking()
                .Where(o => o.ApplicationUserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<Order?> GetOrderWithDetailsAsync(Guid orderId)
        {
            return await _applicationDb.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }
    }
}
