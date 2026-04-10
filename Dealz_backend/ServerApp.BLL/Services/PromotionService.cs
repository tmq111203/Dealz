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
    public class PromotionService : BaseService<Promotion>, IPromotionService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PromotionService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PromotionVm> AddPromotionAsync(InputPromotionVm promotionVm)
        {
            ValidateModelPropertiesWithAttribute(promotionVm);

            // Kiểm tra xem code đã tồn tại hay chưa
            var findPromotion = await _unitOfWork.GenericRepository<Promotion>().GetAsync(c =>
                c.Code == promotionVm.Code
            );

            if (findPromotion != null)
            {
                throw new ExceptionBusinessLogic("Code name is existed.");
            }

            try
            {
                var promotion = new Promotion
                {
                    Code = promotionVm.Code,
                    Discount = promotionVm.Discount,
                    StartDate = promotionVm.StartDate,
                    EndDate = promotionVm.EndDate,
                };
                await AddAsync(promotion);
                return new PromotionVm
                {
                    PromoID = promotion.PromoID,
                    Code = promotion.Code,
                    Discount = promotion.Discount,
                    StartDate = promotion.StartDate,
                    EndDate = promotion.EndDate
                };
            }
            catch (Exception ex)
            {
                // Log lỗi nếu cần
                Console.WriteLine($"Error: {ex.Message}");

                // Ném lại ngoại lệ để bên ngoài xử lý
                throw new ArgumentException($"{ex.Message}", ex);
            }
        }

        public async Task<PromotionVm> DeletePromotionAsync(int id)
        {
            var promotion = await GetByIdAsync(id);
            if (promotion == null)
            {
                throw new ExceptionNotFound("Code not found");
            }
            try
            {
                var isdelete = await DeleteAsync(promotion);
                if (isdelete)
                {
                    return new PromotionVm
                    {
                        PromoID = promotion.PromoID,
                        Code = promotion.Code,
                        Discount = promotion.Discount,
                        StartDate = promotion.StartDate,
                        EndDate = promotion.EndDate
                    };
                }
                else
                {
                    throw new ArgumentException("Failed to delete code");
                }
            }
            catch (Exception ex)
            {
                // Log lỗi nếu cần
                Console.WriteLine($"Error: {ex.Message}");

                // Ném lại ngoại lệ để bên ngoài xử lý
                throw new ArgumentException($"{ex.Message}", ex);
            }
        }

        public async Task<IEnumerable<PromotionVm>> GetAllPromotionAsync()
        {
            try
            {
                var promotions = await GetAllAsync();
                var promotionsVm = promotions.Select(c => new PromotionVm
                {
                    PromoID = c.PromoID,
                    Code = c.Code,
                    Discount = c.Discount,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate
                }).ToList();
                return promotionsVm;
            }
            catch (Exception ex)
            {
                // Log lỗi nếu cần
                Console.WriteLine($"Error: {ex.Message}");

                // Ném lại ngoại lệ để bên ngoài xử lý
                throw new ArgumentException($"{ex.Message}", ex);
            }
        }

        public async Task<PromotionVm?> GetByPromotionIdAsync(int id)
        {
            try
            {
                var promotion = await GetByIdAsync(id);
                return new PromotionVm
                {
                    PromoID = promotion.PromoID,
                    Code = promotion.Code,
                    Discount = promotion.Discount,
                    StartDate = promotion.StartDate,
                    EndDate = promotion.EndDate
                };
            }
            catch (Exception ex)
            {
                // Log lỗi nếu cần
                Console.WriteLine($"Error: {ex.Message}");

                // Ném lại ngoại lệ để bên ngoài xử lý
                throw new ArgumentException($"{ex.Message}", ex);
            }
        }

        public async Task<PromotionVm> UpdatePromotionAsync(int id, InputPromotionVm promotionVm)
        {
            ValidateModelPropertiesWithAttribute(promotionVm);
            // Kiểm tra xem Product có tồn tại không
            var existingPromotion = await GetByIdAsync(id);
            if (existingPromotion == null)
            {
                throw new ExceptionBusinessLogic("Code not found.");
            }
            try
            {
                existingPromotion.Code = promotionVm.Code;
                existingPromotion.Discount = promotionVm.Discount;
                existingPromotion.StartDate = promotionVm.StartDate;
                existingPromotion.EndDate = promotionVm.EndDate;
                await UpdateAsync(existingPromotion);
                return new PromotionVm
                {
                    PromoID = existingPromotion.PromoID,
                    Code = existingPromotion.Code,
                    Discount = existingPromotion.Discount,
                    StartDate = existingPromotion.StartDate,
                    EndDate = existingPromotion.EndDate
                };
            }
            catch (Exception ex)
            {
                // Log lỗi nếu cần
                Console.WriteLine($"Error: {ex.Message}");

                // Rollback transaction nếu có lỗi
                await _unitOfWork.RollbackTransactionAsync();

                // Ném lại ngoại lệ để bên ngoài xử lý
                throw new ArgumentException($"{ex.Message}", ex);
            }
        }
    }
}
