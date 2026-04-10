using Microsoft.EntityFrameworkCore;
using ServerApp.BLL.Services.Base;
using ServerApp.BLL.Services.InterfaceServices;
using ServerApp.BLL.ViewModels;
using ServerApp.DAL.Infrastructure;
using ServerApp.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.BLL.Services
{
    public class CartService : BaseService<Cart>, ICartService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CartService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<List<CartItemVm>> GetCartItemsAsync(int userId)
        {
            var cart = await _unitOfWork.GenericRepository<Cart>()
                .GetQuery()
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserID == userId);

            if (cart == null || cart.CartItems == null)
                return new List<CartItemVm>();

            return cart.CartItems.Select(item => new CartItemVm
            {
                CartItemID = item.CartItemID,
                CartID = item.CartID,
                ProductID = item.ProductID,
                ProductName = item.Product.Name,
                Quantity = item.Quantity,
                Price = item.Product.Price,
                ImageUrl = item.Product.Image
            }).ToList();
        }

        public async Task<ServiceResult> UpdateCartAsync(int userId, int productId, int quantity)
        {
            var cart = await _unitOfWork.GenericRepository<Cart>()
                .GetQuery()
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserID == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserID = userId,
                    CartItems = new List<CartItem>()
                };
                await _unitOfWork.GenericRepository<Cart>().AddAsync(cart);
                await _unitOfWork.SaveChangesAsync(); // Lưu lại để có CartID
            }

            var cartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductID == productId);

            if (cartItem != null)
            {
                if (quantity <= 0)
                {
                    _unitOfWork.GenericRepository<CartItem>().Delete(cartItem);
                }
                else
                {
                    cartItem.Quantity = quantity;
                    _unitOfWork.GenericRepository<CartItem>().Update(cartItem);
                }
            }
            else if (quantity > 0)
            {
                var newCartItem = new CartItem
                {
                    CartID = cart.CartID,
                    ProductID = productId,
                    Quantity = quantity
                };
                await _unitOfWork.GenericRepository<CartItem>().AddAsync(newCartItem);
            }

            await _unitOfWork.SaveChangesAsync();
            return new ServiceResult(true, "Cart updated successfully.");
        }

        public async Task<ServiceResult> UpdateCartAsync(InputCartItemVm input)
        {
            return await UpdateCartAsync(input.CartID != 0
                ? (await _unitOfWork.GenericRepository<Cart>()
                    .GetByIdAsync(input.CartID))?.UserID ?? 0
                : 0, input.ProductID, input.Quantity);
        }

        public async Task<ServiceResult> RemoveFromCartAsync(int userId, int productId)
        {
            var cart = await _unitOfWork.GenericRepository<Cart>()
                .GetQuery()
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserID == userId);

            if (cart == null) return new ServiceResult(false, "Cart not found.");

            var cartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductID == productId);
            if (cartItem == null) return new ServiceResult(false, "Product not in cart.");

            _unitOfWork.GenericRepository<CartItem>().Delete(cartItem);
            await _unitOfWork.SaveChangesAsync();

            return new ServiceResult(true, "Product removed from cart.");
        }

        public async Task<ServiceResult> RemoveFromCartAsync(InputCartItemVm input)
        {
            return await RemoveFromCartAsync(input.CartID != 0
                ? (await _unitOfWork.GenericRepository<Cart>()
                    .GetByIdAsync(input.CartID))?.UserID ?? 0
                : 0, input.ProductID);
        }

        public async Task<decimal> GetCartTotalAsync(int userId)
        {
            var cart = await _unitOfWork.GenericRepository<Cart>()
                .GetQuery()
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserID == userId);

            if (cart == null || cart.CartItems == null)
                return 0;

            return cart.CartItems.Sum(ci => ci.Quantity * (ci.Product?.Price ?? 0));
        }
        public async Task<ServiceResult> ClearCartAsync(int userId)
        {
            var cartItems = await _unitOfWork.GenericRepository<CartItem>()
                .GetAllAsync(ci => ci.Cart.UserID == userId);

            foreach (var item in cartItems)
            {
                await _unitOfWork.GenericRepository<CartItem>().DeleteAsync(item.CartItemID);
            }

            await _unitOfWork.SaveChangesAsync();
            return ServiceResult.SuccessResult("Đã xóa giỏ hàng.");
        }

        public async Task<CartVm> GetCartByUserIdAsync(int userId)
        {
            try
            {
                var cart = await _unitOfWork.GenericRepository<Cart>().FirstOrDefaultAsync(r => r.UserID == userId);
                if(cart == null)
                {
                    cart = new Cart()
                    {
                        UserID = userId
                    };
                    await AddAsync(cart);
                }
                return new CartVm
                {
                    CartID = cart.CartID,
                    UserID = cart.UserID
                };
            }
            catch (Exception ex)
            {
                // Log lỗi nếu cần
                Console.WriteLine($"Error: {ex.Message}");

                // Ném lại ngoại lệ để bên ngoài xử lý
                throw new ArgumentException($"{ex.Message}", ex);
            }
        }
    }
}
