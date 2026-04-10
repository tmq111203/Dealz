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
    public interface ISellerBankInfoService : IBaseService<SellerBankInfo>
    {
        Task<IEnumerable<SellerBankInfoVm>> GetAllVmAsync();
        Task<SellerBankInfoVm?> GetVmByIdAsync(int id);
        Task<int> AddAsync(InputSellerBankInfoVm inputVm);
        Task<int> UpdateAsync(int id, InputSellerBankInfoVm inputVm);
        Task<int> DeleteVmAsync(int id);
        Task<SellerBankInfoVm?> GetSellerBankInfoBySellerIdAsync(int sellerId);
    }
}
