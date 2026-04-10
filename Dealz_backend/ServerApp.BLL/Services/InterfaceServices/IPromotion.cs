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
    public interface IPromotionService : IBaseService<Promotion>
    {
        Task<IEnumerable<PromotionVm>> GetAllPromotionAsync();
        Task<PromotionVm> AddPromotionAsync(InputPromotionVm promotionVm);
        Task<PromotionVm> UpdatePromotionAsync(int id, InputPromotionVm promotionVm);

        Task<PromotionVm> DeletePromotionAsync(int id);

        Task<PromotionVm?> GetByPromotionIdAsync(int id);
    }
}
