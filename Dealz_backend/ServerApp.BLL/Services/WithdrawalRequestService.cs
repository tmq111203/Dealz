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
    public class WithdrawalRequestService : BaseService<WithdrawalRequest>, IWithdrawalRequestService
    {
        private readonly IUnitOfWork _unitOfWork;

        public WithdrawalRequestService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<WithdrawalRequestVm>> GetAllVmAsync()
        {
            var entities = await GetAllAsync();
            return entities.Select(e => new WithdrawalRequestVm
            {
                WithdrawalRequestId = e.WithdrawalRequestId,
                SellerId = e.SellerId,
                Amount = e.Amount,
                Status = e.Status,
                RequestedAt = e.RequestedAt,
                ProcessedAt = e.ProcessedAt
            });
        }

        public async Task<WithdrawalRequestVm?> GetVmByIdAsync(int id)
        {
            var e = await GetByIdAsync(id);
            if (e == null) return null;

            return new WithdrawalRequestVm
            {
                WithdrawalRequestId = e.WithdrawalRequestId,
                SellerId = e.SellerId,
                Amount = e.Amount,
                Status = e.Status,
                RequestedAt = e.RequestedAt,
                ProcessedAt = e.ProcessedAt
            };
        }

        public async Task<int> AddAsync(InputWithdrawalRequestVm inputVm)
        {
            var entity = new WithdrawalRequest
            {
                SellerId = inputVm.SellerId,
                Amount = inputVm.Amount,
                Status = inputVm.Status,
                RequestedAt = inputVm.RequestedAt,
                ProcessedAt = inputVm.ProcessedAt
            };

            return await base.AddAsync(entity);
        }

        public async Task<int> UpdateAsync(int id, InputWithdrawalRequestVm inputVm)
        {
            var entity = await GetByIdAsync(id);
            if (entity == null) return 0;

            entity.SellerId = inputVm.SellerId;
            entity.Amount = inputVm.Amount;
            entity.Status = inputVm.Status;
            entity.RequestedAt = inputVm.RequestedAt;
            entity.ProcessedAt = inputVm.ProcessedAt;

            return await base.UpdateAsync(entity);
        }

        public async Task<int> DeleteVmAsync(int id)
        {
            return await base.DeleteAsync(id);
        }
    }
}
