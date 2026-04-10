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
    public class CartItemService : BaseService<CartItem>, ICartItemService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CartItemService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<List<CartItemVm>> GetCartItemsByCartIdAsync(int cartId)
        {
            var items = await _unitOfWork.GenericRepository<CartItem>()
                .GetQuery()
                .Include(ci => ci.Product)
                .Where(ci => ci.CartID == cartId)
                .Select(ci => new CartItemVm
                {
                    CartItemID = ci.CartItemID,
                    CartID = ci.CartID,
                    ProductID = ci.ProductID,
                    ProductName = ci.Product.Name,
                    Quantity = ci.Quantity,
                    Price = ci.Product.Price,
                    ImageUrl = ci.Product.Image
                })
                .ToListAsync();

            return items;
        }

        public async Task<ServiceResult> AddOrUpdateCartItemAsync(InputCartItemVm input)
        {
            var cartItemRepo = _unitOfWork.GenericRepository<CartItem>();

            var existingItem = await cartItemRepo.GetQuery()
                .FirstOrDefaultAsync(ci => ci.CartID == input.CartID && ci.ProductID == input.ProductID);

            if (existingItem != null)
            {
                existingItem.Quantity += input.Quantity;
                await cartItemRepo.UpdateAsync(existingItem);
            }
            else
            {
                var newItem = new CartItem
                {
                    CartID = input.CartID,
                    ProductID = input.ProductID,
                    Quantity = input.Quantity
                };
                await cartItemRepo.AddAsync(newItem);
            }

            await _unitOfWork.SaveChangesAsync();
            return new ServiceResult(true, "Cart item added or updated.");
        }

        public async Task<ServiceResult> RemoveCartItemAsync(int cartItemId)
        {
            var repo = _unitOfWork.GenericRepository<CartItem>();
            var item = await repo.GetByIdAsync(cartItemId);
            if (item == null)
                return new ServiceResult(false, "Cart item not found");

            repo.Delete(item);
            await _unitOfWork.SaveChangesAsync();
            return new ServiceResult(true, "Cart item removed");
        }

        public async Task<CartItemVm?> GetCartItemByIdAsync(int cartItemId)
        {
            var item = await _unitOfWork.GenericRepository<CartItem>()
                .GetQuery()
                .Include(ci => ci.Product)
                .Where(ci => ci.CartItemID == cartItemId)
                .Select(ci => new CartItemVm
                {
                    CartItemID = ci.CartItemID,
                    CartID = ci.CartID,
                    ProductID = ci.ProductID,
                    ProductName = ci.Product.Name,
                    Quantity = ci.Quantity,
                    Price = ci.Product.Price,
                    ImageUrl = ci.Product.Image
                })
                .FirstOrDefaultAsync();

            return item;
        }
    }
}
