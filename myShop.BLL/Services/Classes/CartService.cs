using Microsoft.AspNetCore.Http;
using myshop.Models;
using myShop.BLL.DTOS.ShoppingCart;
using myShop.BLL.Services.Interfaces;
using myShop.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace myShop.BLL.Services.Classes
{
    public class CartService : ICartService
    {
        // httpcontex have info for current http request  
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUnitOfWork _unitOfWork;

        // key for store cart in session
        private const string CartSessionKey = "Cart";


        public CartService(IHttpContextAccessor httpContextAccessor , IUnitOfWork unitOfWork)
        {
            _httpContextAccessor = httpContextAccessor;
            _unitOfWork = unitOfWork;
        }
        public async Task AddItem(int productId)
        {
            var product = await _unitOfWork
                 .GetGenericRepository<Product , int>()
                .GetByIdAsync(productId);

            if (product is null)
                throw new Exception("Product not found.");

            var cart = GetCart();

            var existingItem = cart.Items
                                   .FirstOrDefault(x => x.ProductId == productId);

            if (existingItem is not null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.Items.Add(new CartItemDTO
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = 1,
                    ImageUrl = product.Img
                });
            }

            SaveCart(cart);
        }

        public void ClearCart()
        {
            var httpContext = _httpContextAccessor.HttpContext
                        ?? throw new InvalidOperationException("HttpContext is not available.");

            var session = httpContext.Session;
            session.Remove(CartSessionKey);
        } // done 

        public void DecreaseQuantity(int productid)
        {
            var cart = GetCart();

            var item = cart.Items
                       .FirstOrDefault(x => x.ProductId == productid);

            if (item is null)
                return;

            item.Quantity--;
            if (item.Quantity <= 0)
            {
                cart.Items.Remove(item);
            }

            SaveCart(cart);
        }

        public CartDto GetCart()
        { 
            var httpContext = _httpContextAccessor.HttpContext
             ?? throw new InvalidOperationException("HttpContext is not available.");

            var session = httpContext.Session;

            var jsonCart = session.GetString(CartSessionKey);

            // check if jsoncart is null
            if (string.IsNullOrWhiteSpace(jsonCart))
                return new CartDto();

          
            var cartDto = JsonSerializer.Deserialize<CartDto>(jsonCart);

            if (cartDto == null)
                return new CartDto();

            return cartDto;
        } // done 

        public void IncreaseQuantity(int productid)
        {
            var cart = GetCart();

            var item = cart.Items.
                       FirstOrDefault(x => x.ProductId == productid);

            if (item is null)
                return;

            item.Quantity++;
            SaveCart(cart);
        } // done 

        public void RemoveItem(int productid)
        {
            // get cart 
            var cart = GetCart();
            // check if item exist in cart 
            var existingItem = cart.Items.
                               FirstOrDefault(x => x.ProductId == productid);

            // check if item not null
            if(existingItem is not null)
                   cart.Items.Remove(existingItem);
            SaveCart(cart);

        } // done 

        #region Helper Method

        private void SaveCart(CartDto cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);

            var httpContext = _httpContextAccessor.HttpContext
                ?? throw new InvalidOperationException("HttpContext is not available.");
            var session = httpContext.Session;
            session.SetString(
                    CartSessionKey,
                    cartJson
                );
        }

        #endregion
    }
}
