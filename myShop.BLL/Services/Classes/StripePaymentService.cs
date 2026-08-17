using myShop.BLL.DTOS;
using myShop.BLL.DTOS.ShoppingCart;
using myShop.BLL.Services.Interfaces;
using Stripe.Checkout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myShop.BLL.Services.Classes
{
    public class StripePaymentService : IPaymentService
    {
        public async Task<string> CreateCheckoutSessionAsync(
            CheckOutDTO checkout,
            CartDto cart,
            string userId,
            Guid orderId)
        {
            var options = new SessionCreateOptions
            {
                Mode = "payment",

                SuccessUrl = "https://localhost:7020/Order/Success?session_id={CHECKOUT_SESSION_ID}",
                CancelUrl = $"https://localhost:7020/Order/Cancel?orderId={orderId}",

                Metadata = new Dictionary<string, string>
        {
            { "OrderId", orderId.ToString() }
        },

                LineItems = cart.Items.Select(item => new SessionLineItemOptions
                {
                    Quantity = item.Quantity,

                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "usd",
                        UnitAmountDecimal = item.Price * 100,

                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.ProductName
                        }
                    }
                }).ToList()
            };

            var service = new SessionService();

            var session = await service.CreateAsync(options);

            return session.Url;
        }
    }
}
