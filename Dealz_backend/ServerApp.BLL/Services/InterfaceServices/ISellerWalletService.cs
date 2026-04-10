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
    public interface ISellerWalletService : IBaseService<SellerWallet>
    {
        Task<IEnumerable<SellerWalletVm>> GetAllVmAsync();
        Task<SellerWalletVm?> GetVmByIdAsync(int id);
        Task<int> AddAsync(InputSellerWalletVm inputVm);
        Task<int> UpdateAsync(int id, InputSellerWalletVm inputVm);
        Task<int> DeleteVmAsync(int id);
        Task<SellerWalletVm?> GetWalletInfoBySellerIdAsync(int sellerId);
    }

}
