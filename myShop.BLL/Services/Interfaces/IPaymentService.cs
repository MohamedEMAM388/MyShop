using myShop.BLL.DTOS;
using myShop.BLL.DTOS.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myShop.BLL.Services.Interfaces
{
    public interface IPaymentService
    {
            Task<string> CreateCheckoutSessionAsync(
                CheckOutDTO checkout,
                CartDto cart,
                string userId,
                Guid orderId
            );

    }
}
