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
    public interface IProductReviewService : IBaseService<ProductReview>
    {
        Task<IEnumerable<ProductReviewVm>> GetAllProductReviewAsync();
        Task<ProductReviewVm> AddProductReviewAsync(InputProductReviewVm productReviewVm);
        Task<ProductReviewVm> UpdateProductReviewAsync(int id, InputProductReviewVm productReviewVm);

        Task<ProductReviewVm> DeleteProductReviewAsync(int id);

        Task<ProductReviewVm?> GetByProductReviewIdAsync(int id);
        Task<IEnumerable<ProductReviewVm>> GetProductReviewByProductIdAsync(int ProductId);
        Task<IEnumerable<ProductReviewVm>> GetProductReviewByUserIdAsync(int UserId);
    }
}
