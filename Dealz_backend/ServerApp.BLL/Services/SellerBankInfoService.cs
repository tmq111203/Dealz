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
    public class SellerBankInfoService: BaseService<SellerBankInfo>, ISellerBankInfoService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SellerBankInfoService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<SellerBankInfoVm>> GetAllVmAsync()
        {
            var entities = await GetAllAsync();
            return entities.Select(e => new SellerBankInfoVm
            {
                SellerBankId = e.SellerBankId,
                SellerId = e.SellerId,
                BankName = e.BankName,
                AccountNumber = e.AccountNumber,
                AccountHolder = e.AccountHolder,
                CreatedAt = e.CreatedAt
            });
        }

        public async Task<SellerBankInfoVm?> GetVmByIdAsync(int id)
        {
            var e = await GetByIdAsync(id);
            if (e == null) return null;

            return new SellerBankInfoVm
            {
                SellerBankId = e.SellerBankId,
                SellerId = e.SellerId,
                BankName = e.BankName,
                AccountNumber = e.AccountNumber,
                AccountHolder = e.AccountHolder,
                CreatedAt = e.CreatedAt
            };
        }

        public async Task<int> AddAsync(InputSellerBankInfoVm inputVm)
        {
            var entity = new SellerBankInfo
            {
                SellerId = inputVm.SellerId,
                BankName = inputVm.BankName,
                AccountNumber = inputVm.AccountNumber,
                AccountHolder = inputVm.AccountHolder,
                CreatedAt = inputVm.CreatedAt
            };

            return await base.AddAsync(entity);
        }

        public async Task<int> UpdateAsync(int id, InputSellerBankInfoVm inputVm)
        {
            var entity = await GetByIdAsync(id);
            if (entity == null) return 0;

            entity.SellerId = inputVm.SellerId;
            entity.BankName = inputVm.BankName;
            entity.AccountNumber = inputVm.AccountNumber;
            entity.AccountHolder = inputVm.AccountHolder;
            entity.CreatedAt = inputVm.CreatedAt;

            return await base.UpdateAsync(entity);
        }

        public async Task<int> DeleteVmAsync(int id)
        {
            return await base.DeleteAsync(id);
        }

        public async Task<SellerBankInfoVm?> GetSellerBankInfoBySellerIdAsync(int sellerId)
        {
            var bankInfo = await GetOneAsync(b => b.SellerId == sellerId);
            if (bankInfo == null) return null;

            return new SellerBankInfoVm
            {
                SellerBankId = bankInfo.SellerBankId,
                SellerId = bankInfo.SellerId,
                BankName = bankInfo.BankName,
                AccountNumber = bankInfo.AccountNumber,
                AccountHolder = bankInfo.AccountHolder,
                CreatedAt = bankInfo.CreatedAt
            };
        }
    }
}
