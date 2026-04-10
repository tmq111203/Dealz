using ServerApp.DAL.Data;
using ServerApp.DAL.Models;
using ServerApp.DAL.Repositories.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.DAL.Infrastructure
{
    public interface IUnitOfWork : IDisposable
    {
        WebDbContext Context { get; }

        // Các repository tương ứng với các DbSet trong DbContext
        IGenericRepository<User> UserRepository { get; }
        IGenericRepository<Product> ProductRepository { get; }
        IGenericRepository<Category> CategoryRepository { get; }
        IGenericRepository<Order> OrderRepository { get; }
        IGenericRepository<OrderDetail> OrderDetailRepository { get; }
        IGenericRepository<Cart> CartRepository { get; }
        IGenericRepository<CartItem> CartItemRepository { get; }
        IGenericRepository<Promotion> PromotionRepository { get; }
        IGenericRepository<ProductReview> ProductReviewRepository { get; }
        


        // Phương thức Generic Repository
        IGenericRepository<TEntity> GenericRepository<TEntity>() where TEntity : class;

        // Các phương thức quản lý thay đổi trong cơ sở dữ liệu
        int SaveChanges();
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        // Quản lý các giao dịch (transactions)
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();
    }
}
