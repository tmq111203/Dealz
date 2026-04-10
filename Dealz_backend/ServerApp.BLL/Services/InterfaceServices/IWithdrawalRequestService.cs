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
    public interface IWithdrawalRequestService : IBaseService<WithdrawalRequest>
    {
        Task<IEnumerable<WithdrawalRequestVm>> GetAllVmAsync();
        Task<WithdrawalRequestVm?> GetVmByIdAsync(int id);
        Task<int> AddAsync(InputWithdrawalRequestVm inputVm);
        Task<int> UpdateAsync(int id, InputWithdrawalRequestVm inputVm);
        Task<int> DeleteVmAsync(int id);
    }
}
