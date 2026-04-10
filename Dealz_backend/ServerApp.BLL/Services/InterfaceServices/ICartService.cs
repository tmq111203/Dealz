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
    public interface ICartService : IBaseService<Cart>
    {
        Task<List<CartItemVm>> GetCartItemsAsync(int userId);
        Task<ServiceResult> UpdateCartAsync(InputCartItemVm input);
        Task<ServiceResult> RemoveFromCartAsync(InputCartItemVm input);
        Task<decimal> GetCartTotalAsync(int userId);
        Task<CartVm> GetCartByUserIdAsync(int userId);
        Task<ServiceResult> ClearCartAsync(int userId);
    }
}
