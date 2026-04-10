using Microsoft.AspNetCore.Http.HttpResults;
using ServerApp.BLL.Services.Base;
using ServerApp.BLL.Services.InterfaceServices;
using ServerApp.BLL.ViewModels;
using ServerApp.DAL.Infrastructure;
using ServerApp.DAL.Models;
using ServerApp.DAL.Repositories.Generic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ServerApp.BLL.Services
{
    public class ProductService : BaseService<Product>, IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<Product> _productRepository;
        public ProductService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ProductVm> AddProductAsync(InputProductVm productVm)
        {
            ValidateModelPropertiesWithAttribute(productVm);

            // Kiểm tra xem Product đã tồn tại hay chưa
            var findProduct = await _unitOfWork.GenericRepository<Product>().GetAsync(p =>
                (p.Name == productVm.Name) && (p.SellerID == productVm.SellerID)
            );

            if (findProduct != null)
            {
                throw new ExceptionBusinessLogic("Product name is already in use.");
            }

            try
            {
                var product = new Product
                {
                    Name = productVm.Name,
                    Description = productVm.Description,
                    Price = productVm.Price,
                    Stock = productVm.Stock,
                    Image = productVm.Image,
                    CategoryID = productVm.CategoryID,
                    SellerID = productVm.SellerID,
                    CreatedAt = DateTime.Now,
                };
                await AddAsync(product);
                return new ProductVm
                {
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    Stock = product.Stock,
                    Image = product.Image,
                    CategoryID = product.CategoryID,
                    SellerID = product.SellerID,
                    CreatedAt = product.CreatedAt,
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

        public async Task<ProductVm> DeleteProductAsync(int id)
        {
            var product = await GetByIdAsync(id);
            if (product == null)
            {
                throw new ExceptionNotFound("Product not found");
            }
            try
            {
                var isdelete = await DeleteAsync(product);
                if (isdelete)
                {
                    return new ProductVm
                    {
                        ProductID = product.ProductID,
                        Name = product.Name,
                        Description = product.Description,
                        Price = product.Price,
                        Stock = product.Stock,
                        Image = product.Image,
                        CategoryID = product.CategoryID,
                        SellerID = product.SellerID,
                        CreatedAt = product.CreatedAt,
                    };
                }
                else
                {
                    throw new ArgumentException("Failed to delete product");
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

        public async Task<IEnumerable<ProductVm>> GetAllProductAsync()
        {
            try
            {
                var products = await GetAllAsync();
                var productVms = products.Select(p => new ProductVm
                {
                    ProductID = p.ProductID,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Stock = p.Stock,
                    Image = p.Image,
                    CategoryID = p.CategoryID,
                    SellerID = p.SellerID,
                    CreatedAt = p.CreatedAt
                }).ToList();
                return productVms;
            }
            catch (Exception ex)
            {
                // Log lỗi nếu cần
                Console.WriteLine($"Error: {ex.Message}");

                // Ném lại ngoại lệ để bên ngoài xử lý
                throw new ArgumentException($"{ex.Message}", ex);
            }
        }

        public async Task<ProductVm?> GetByProductIdAsync(int id)
        {
            try
            {
                var product = await GetByIdAsync(id);
                return new ProductVm
                {
                    ProductID = product.ProductID,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    Stock = product.Stock,
                    Image = product.Image,
                    CategoryID = product.CategoryID,
                    SellerID = product.SellerID,
                    CreatedAt = product.CreatedAt,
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

        public async Task<IEnumerable<ProductVm>> GetNewestProductsAsync()
        {
            try
            {
                var query = await GetAllAsync();
                var newestProducts = query
                    .OrderByDescending(product => product.CreatedAt)
                    .Take(4)
                    .Select(p => new ProductVm
                    {
                        ProductID = p.ProductID,
                        Name = p.Name,
                        Description = p.Description,
                        Price = p.Price,
                        Stock = p.Stock,
                        Image = p.Image,
                        CategoryID = p.CategoryID,
                        SellerID = p.SellerID,
                        CreatedAt = p.CreatedAt,
                    }).ToList();
                return newestProducts;
            }
            catch (Exception ex)
            {
                // Log lỗi nếu cần
                Console.WriteLine($"Error: {ex.Message}");

                // Ném lại ngoại lệ để bên ngoài xử lý
                throw new ArgumentException($"{ex.Message}", ex);
            }
        }

        public async Task<ProductVm> UpdateProductAsync(int id, InputProductVm productVm)
        {
            ValidateModelPropertiesWithAttribute(productVm);
            // Kiểm tra xem Product có tồn tại không
            var existingProduct = await GetByIdAsync(id);
            if (existingProduct == null)
            {
                throw new ExceptionBusinessLogic("Product not found.");
            }
            try
            {
                existingProduct.Name = productVm.Name;
                existingProduct.Description = productVm.Description;
                existingProduct.Price = productVm.Price;
                existingProduct.Stock = productVm.Stock;
                existingProduct.Image = productVm.Image;
                existingProduct.CategoryID = productVm.CategoryID;
                existingProduct.SellerID = productVm.SellerID;
                existingProduct.CreatedAt = productVm.CreatedAt;
                await UpdateAsync(existingProduct);
                return new ProductVm
                {
                    ProductID = existingProduct.ProductID,
                    Name = existingProduct.Name,
                    Description = existingProduct.Description,
                    Price = existingProduct.Price,
                    Stock = existingProduct.Stock,
                    Image = existingProduct.Image,
                    CategoryID = existingProduct.CategoryID,
                    SellerID = existingProduct.SellerID,
                    CreatedAt = existingProduct.CreatedAt,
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

        public Task<int> UpdateProductAsync(Product product)
        {
            throw new NotImplementedException();
        }
        public async Task<(IEnumerable<ProductVm>, int totalPages)> FilterProductsAsync(FilterRequest filterRequest)
        {
            try
            {
                var query = await GetAllAsync(includesProperties: "Category");

                // Lọc theo Hãng sản xuất
                if (filterRequest.Category != null && filterRequest.Category.Any())
                {
                    query = query.Where(p => p.Category != null && filterRequest.Category.Contains(p.Category.Name));
                }

                // Lọc theo Giá bán
                if (filterRequest.Prices != null && filterRequest.Prices.Any())
                {
                    foreach (var price in filterRequest.Prices)
                    {
                        switch (price)
                        {
                            case "under2m":
                                query = query.Where(p => p.Price < 2000000);
                                break;
                            case "2to5m":
                                query = query.Where(p => p.Price >= 2000000 && p.Price <= 5000000);
                                break;
                            case "5to10m":
                                query = query.Where(p => p.Price >= 5000000 && p.Price <= 10000000);
                                break;
                            case "10to15m":
                                query = query.Where(p => p.Price >= 10000000 && p.Price <= 15000000);
                                break;
                            case "above15m":
                                query = query.Where(p => p.Price >= 15000000);
                                break;
                        }
                    }
                }

                // Sắp xếp
                switch (filterRequest.Sort)
                {
                    case "banchay":
                        query = query.OrderByDescending(p => p.OrderDetails
                            .Where(oi => oi.Order.Status == "completed" && oi.ProductID == p.ProductID)
                            .Sum(oi => oi.Quantity));
                        break;
                    case "giathap":
                        query = query.OrderBy(p => p.Price);
                        break;
                    case "giacao":
                        query = query.OrderByDescending(p => p.Price);
                        break;
                }
                query = query.Where(p => p.Name.Contains(filterRequest.Search, StringComparison.OrdinalIgnoreCase));
                // Chuyển query về IQueryable để có thể sử dụng CountAsync
                var queryableQuery = query.AsQueryable();
                // Tính tổng số sản phẩm (dùng cho totalPages)
                int totalProducts = queryableQuery.Count();

                // Phân trang - Giới hạn tối đa 15 sản phẩm mỗi trang
                int pageNumber = filterRequest.PageNumber ?? 1;
                int pageSize = filterRequest.PageSize ?? 15;

                // Tính tổng số trang
                int totalPages = (int)Math.Ceiling((double)totalProducts / pageSize);

                var pagedQuery = query.Skip((pageNumber - 1) * pageSize).Take(pageSize);
                // Chuyển sang ViewModel và trả về
                var products = pagedQuery.Select(product => new ProductVm
                {
                    ProductID = product.ProductID,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    Stock = product.Stock,
                    Image = product.Image,
                    CategoryID = product.CategoryID,
                    SellerID = product.SellerID,
                    CreatedAt = product.CreatedAt,
                }).ToList();
                return (products, totalPages);
            }
            catch (Exception ex)
            {
                // Ghi log lỗi hoặc xử lý tùy vào yêu cầu dự án
                Console.WriteLine($"An error occurred: {ex.Message}");
                return (Enumerable.Empty<ProductVm>(), 0);
            }
        }

        public async Task<IEnumerable<ProductVm>> GetProductsBySellerAsync(int SellerID)
        {
            try
            {
                var Products = await GetAllAsync(r => r.SellerID == SellerID);
                if (Products == null) return null;
                var ProductsVm = Products.Select(pr => new ProductVm
                {
                    ProductID = pr.ProductID,
                    Name = pr.Name,
                    Description = pr.Description,
                    Price = pr.Price,
                    Stock = pr.Stock,
                    Image = pr.Image,
                    CategoryID = pr.CategoryID,
                    SellerID = pr.SellerID,
                    CreatedAt = pr.CreatedAt
                }).ToList();

                return ProductsVm;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                throw new ArgumentException($"{ex.Message}", ex);
            }
        }
    }
}
