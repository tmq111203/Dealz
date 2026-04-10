using ServerApp.BLL.Services.Base;
using ServerApp.BLL.ViewModels;
using ServerApp.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.BLL.Services.InterfaceServices
{
    public interface IProductService : IBaseService<Product>
    {
        Task<IEnumerable<ProductVm>> GetAllProductAsync();
        //Task<IEnumerable<ProductVm>> GetAllProductAsync(
        //Expression<Func<Product, bool>>? filter = null,
        //Func<IQueryable<Product>, IOrderedQueryable<Product>>? orderBy = null);

        Task<(IEnumerable<ProductVm>, int totalPages)> FilterProductsAsync(FilterRequest filterRequest);
        Task<ProductVm> AddProductAsync(InputProductVm productVm);
        Task<ProductVm> UpdateProductAsync(int id, InputProductVm productVm);
        Task<int> UpdateProductAsync(Product product);

        Task<ProductVm> DeleteProductAsync(int id);

        Task<ProductVm?> GetByProductIdAsync(int id);
        //Task<bool> AddProductToCartAsync(int productId, CartVm cartVm);
        Task<IEnumerable<ProductVm>> GetNewestProductsAsync();
        Task<IEnumerable<ProductVm>> GetProductsBySellerAsync(int SellerID);
        //Task<PagedResult<ProductVm>> GetAllProductAsync(
        //int? pageNumber, int? pageSize, string sortField = "updatedDate",
        //Expression<Func<Product, bool>>? filter = null, bool orderBy = true);

        //Task<IEnumerable<ProductVm>> SearchProductsByNameAsync(string name);
        //Task<IEnumerable<ProductVm>> GetTopDiscountedProductsAsync();
    }
}
