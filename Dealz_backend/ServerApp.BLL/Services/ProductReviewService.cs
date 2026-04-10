using Microsoft.EntityFrameworkCore;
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
    public class ProductReviewService : BaseService<ProductReview>, IProductReviewService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductReviewService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ProductReviewVm> AddProductReviewAsync(InputProductReviewVm productReviewVm)
        {
            ValidateModelPropertiesWithAttribute(productReviewVm);

            // Kiểm tra người dùng đã mua sản phẩm hay chưa
            var hasPurchased = await _unitOfWork.GenericRepository<OrderDetail>().AnyAsync(od =>
                od.ProductID == productReviewVm.ProductID &&
                od.Order.UserID == productReviewVm.UserID &&
                od.Order.Status == "completed" // Chỉ tính những đơn đã hoàn thành
            );

            if (!hasPurchased)
            {
                throw new ExceptionBusinessLogic("You can only review a product you have purchased.");
            }

            // Kiểm tra đã review sản phẩm này chưa
            var findCategory = await _unitOfWork.GenericRepository<ProductReview>().GetAsync(pr =>
                (pr.UserID == productReviewVm.UserID) && (pr.ProductID == productReviewVm.ProductID)
            );

            if (findCategory != null)
            {
                throw new ExceptionBusinessLogic("You already rating this product.");
            }

            try
            {
                var productReview = new ProductReview
                {
                    ProductID = productReviewVm.ProductID,
                    UserID = productReviewVm.UserID,
                    Rating = productReviewVm.Rating,
                    Comment = productReviewVm.Comment,
                    CreatedAt = DateTime.Now
                };
                await AddAsync(productReview);
                return new ProductReviewVm
                {
                    ReviewID = productReview.ReviewID,
                    ProductID = productReview.ProductID,
                    UserID = productReview.UserID,
                    Rating = productReview.Rating,
                    Comment = productReview.Comment,
                    CreatedAt = productReview.CreatedAt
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

        public async Task<ProductReviewVm> DeleteProductReviewAsync(int id)
        {
            var productReview = await GetByIdAsync(id);
            if (productReview == null)
            {
                throw new ExceptionNotFound("Product review not found");
            }
            try
            {
                var isdelete = await DeleteAsync(productReview);
                if (isdelete)
                {
                    return new ProductReviewVm
                    {
                        ReviewID = productReview.ReviewID,
                        ProductID = productReview.ProductID,
                        UserID = productReview.UserID,
                        Rating = productReview.Rating,
                        Comment = productReview.Comment,
                        CreatedAt = productReview.CreatedAt
                    };
                }
                else
                {
                    throw new ArgumentException("Failed to delete product review");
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

        public async Task<IEnumerable<ProductReviewVm>> GetAllProductReviewAsync()
        {
            try
            {
                var productReviews = await GetAllAsync();
                var productReviewsVm = productReviews.Select(pr => new ProductReviewVm
                {
                    ReviewID = pr.ReviewID,
                    ProductID = pr.ProductID,
                    UserID = pr.UserID,
                    Rating = pr.Rating,
                    Comment = pr.Comment,
                    CreatedAt = pr.CreatedAt
                }).ToList();
                return productReviewsVm;
            }
            catch (Exception ex)
            {
                // Log lỗi nếu cần
                Console.WriteLine($"Error: {ex.Message}");

                // Ném lại ngoại lệ để bên ngoài xử lý
                throw new ArgumentException($"{ex.Message}", ex);
            }
        }

        public async Task<ProductReviewVm?> GetByProductReviewIdAsync(int id)
        {
            try
            {
                var productReview = await GetByIdAsync(id);
                return new ProductReviewVm
                {
                    ReviewID = productReview.ReviewID,
                    ProductID = productReview.ProductID,
                    UserID = productReview.UserID,
                    Rating = productReview.Rating,
                    Comment = productReview.Comment,
                    CreatedAt = productReview.CreatedAt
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

        public async Task<IEnumerable<ProductReviewVm>> GetProductReviewByProductIdAsync(int ProductId)
        {
            try
            {
                var productReviews = await GetAllAsync(r => r.ProductID == ProductId);
                if (productReviews == null) return null;
                var productReviewsVm = productReviews.Select(pr => new ProductReviewVm
                {
                    ReviewID = pr.ReviewID,
                    ProductID = pr.ProductID,
                    UserID = pr.UserID,
                    Rating = pr.Rating,
                    Comment = pr.Comment,
                    CreatedAt = pr.CreatedAt
                }).ToList();

                return productReviewsVm;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                throw new ArgumentException($"{ex.Message}", ex);
            }
        }

        public async Task<IEnumerable<ProductReviewVm>> GetProductReviewByUserIdAsync(int UserId)
        {
            try
            {
                var productReviews = await GetAllAsync(r => r.UserID == UserId);
                if (productReviews == null) return null;
                var productReviewsVm = productReviews.Select(pr => new ProductReviewVm
                {
                    ReviewID = pr.ReviewID,
                    ProductID = pr.ProductID,
                    UserID = pr.UserID,
                    Rating = pr.Rating,
                    Comment = pr.Comment,
                    CreatedAt = pr.CreatedAt
                }).ToList();

                return productReviewsVm;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                throw new ArgumentException($"{ex.Message}", ex);
            }
        }

        public async Task<ProductReviewVm> UpdateProductReviewAsync(int id, InputProductReviewVm productReviewVm)
        {
            ValidateModelPropertiesWithAttribute(productReviewVm);
            // Kiểm tra xem Product có tồn tại không
            var existingProductReview = await GetByIdAsync(id);
            if (existingProductReview == null)
            {
                throw new ExceptionBusinessLogic("Comment not found.");
            }
            try
            {
                existingProductReview.ProductID = productReviewVm.ProductID;
                existingProductReview.UserID = productReviewVm.UserID;
                existingProductReview.Rating = productReviewVm.Rating;
                existingProductReview.Comment = productReviewVm.Comment;
                await UpdateAsync(existingProductReview);
                return new ProductReviewVm
                {
                    ReviewID = existingProductReview.ReviewID,
                    ProductID = existingProductReview.ProductID,
                    UserID = existingProductReview.UserID,
                    Rating = existingProductReview.Rating,
                    Comment = existingProductReview.Comment,
                    CreatedAt = existingProductReview.CreatedAt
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
