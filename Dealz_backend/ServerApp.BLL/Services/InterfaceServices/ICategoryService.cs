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
    public interface ICategoryService : IBaseService<Category>
    {
        Task<IEnumerable<CategoryVm>> GetAllCategoryAsync();
        Task<CategoryVm> AddCategoryAsync(InputCategoryVm categoryVm);
        Task<CategoryVm> UpdateCategoryAsync(int id, InputCategoryVm categoryVm);

        Task<CategoryVm> DeleteCategoryAsync(int id);

        Task<CategoryVm?> GetByCategoryIdAsync(int id);
    }
}
