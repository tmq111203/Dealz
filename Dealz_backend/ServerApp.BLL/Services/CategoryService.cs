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
    public class CategoryService : BaseService<Category>, ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CategoryVm> AddCategoryAsync(InputCategoryVm categoryVm)
        {
            ValidateModelPropertiesWithAttribute(categoryVm);

            // Kiểm tra xem Product đã tồn tại hay chưa
            var findCategory = await _unitOfWork.GenericRepository<Category>().GetAsync(c =>
                c.Name == categoryVm.Name
            );

            if (findCategory != null)
            {
                throw new ExceptionBusinessLogic("Category name is already in use.");
            }

            try
            {
                var category = new Category
                {
                    Name = categoryVm.Name
                };
                await AddAsync(category);
                return new CategoryVm
                {
                    CategoryID = category.CategoryID,
                    Name = category.Name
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

        public async Task<CategoryVm> DeleteCategoryAsync(int id)
        {
            var category = await GetByIdAsync(id);
            if (category == null)
            {
                throw new ExceptionNotFound("Category not found");
            }
            try
            {
                var isdelete = await DeleteAsync(category);
                if (isdelete)
                {
                    return new CategoryVm
                    {
                        CategoryID = category.CategoryID,
                        Name = category.Name
                    };
                }
                else
                {
                    throw new ArgumentException("Failed to delete category");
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

        public async Task<IEnumerable<CategoryVm>> GetAllCategoryAsync()
        {
            try
            {
                var categories = await GetAllAsync();
                var categoriesVm = categories.Select(c => new CategoryVm
                {
                    CategoryID = c.CategoryID,
                    Name= c.Name
                }).ToList();
                return categoriesVm;
            }
            catch (Exception ex)
            {
                // Log lỗi nếu cần
                Console.WriteLine($"Error: {ex.Message}");

                // Ném lại ngoại lệ để bên ngoài xử lý
                throw new ArgumentException($"{ex.Message}", ex);
            }
        }

        public async Task<CategoryVm?> GetByCategoryIdAsync(int id)
        {
            try
            {
                var category = await GetByIdAsync(id);
                return new CategoryVm
                {
                    CategoryID = category.CategoryID,
                    Name = category.Name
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

        public async Task<CategoryVm> UpdateCategoryAsync(int id, InputCategoryVm categoryVm)
        {
            ValidateModelPropertiesWithAttribute(categoryVm);
            // Kiểm tra xem Product có tồn tại không
            var existingCategory = await GetByIdAsync(id);
            if (existingCategory == null)
            {
                throw new ExceptionBusinessLogic("Category not found.");
            }
            try
            {
                existingCategory.Name = categoryVm.Name;
                await UpdateAsync(existingCategory);
                return new CategoryVm
                {
                    CategoryID = existingCategory.CategoryID,
                    Name = existingCategory.Name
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
