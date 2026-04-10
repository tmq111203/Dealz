using ServerApp.BLL.Services.Base;
using ServerApp.BLL.ViewModels;
using ServerApp.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.BLL.Services.InterfaceServices
{
    public interface ICartItemService : IBaseService<CartItem>
    {
        Task<List<CartItemVm>> GetCartItemsByCartIdAsync(int cartId);
        Task<ServiceResult> AddOrUpdateCartItemAsync(InputCartItemVm input);
        Task<ServiceResult> RemoveCartItemAsync(int cartItemId);
        Task<CartItemVm?> GetCartItemByIdAsync(int cartItemId);
    }
}
