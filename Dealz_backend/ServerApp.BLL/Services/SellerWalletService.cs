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
    public class SellerWalletService : BaseService<SellerWallet>, ISellerWalletService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SellerWalletService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<SellerWalletVm>> GetAllVmAsync()
        {
            var entities = await GetAllAsync();
            return entities.Select(e => new SellerWalletVm
            {
                SellerWalletId = e.SellerWalletId,
                SellerId = e.SellerId,
                Balance = e.Balance,
                PendingAmount = e.PendingAmount,
                LastUpdated = e.LastUpdated
            });
        }

        public async Task<SellerWalletVm?> GetVmByIdAsync(int id)
        {
            var e = await GetByIdAsync(id);
            if (e == null) return null;

            return new SellerWalletVm
            {
                SellerWalletId = e.SellerWalletId,
                SellerId = e.SellerId,
                Balance = e.Balance,
                PendingAmount = e.PendingAmount,
                LastUpdated = e.LastUpdated
            };
        }

        public async Task<int> AddAsync(InputSellerWalletVm inputVm)
        {
            var entity = new SellerWallet
            {
                SellerId = inputVm.SellerId,
                Balance = inputVm.Balance,
                PendingAmount = inputVm.PendingAmount,
                LastUpdated = inputVm.LastUpdated
            };

            return await base.AddAsync(entity);
        }

        public async Task<int> UpdateAsync(int id, InputSellerWalletVm inputVm)
        {
            var entity = await GetByIdAsync(id);
            if (entity == null) return 0;

            entity.SellerId = inputVm.SellerId;
            entity.Balance = inputVm.Balance;
            entity.PendingAmount = inputVm.PendingAmount;
            entity.LastUpdated = inputVm.LastUpdated;

            return await base.UpdateAsync(entity);
        }

        public async Task<int> DeleteVmAsync(int id)
        {
            return await base.DeleteAsync(id);
        }
        public async Task<SellerWalletVm?> GetWalletInfoBySellerIdAsync(int sellerId)
        {
            var wallet = await GetOneAsync(
                filter: w => w.SellerId == sellerId
            );

            if (wallet == null)
                return null;

            return new SellerWalletVm
            {
                SellerWalletId = wallet.SellerWalletId,
                SellerId = wallet.SellerId,
                Balance = wallet.Balance,
                PendingAmount = wallet.PendingAmount,
                LastUpdated = wallet.LastUpdated
            };
        }
    }
}
