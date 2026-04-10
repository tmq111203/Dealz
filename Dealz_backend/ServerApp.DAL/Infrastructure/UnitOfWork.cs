using Microsoft.EntityFrameworkCore.Storage;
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
    public class UnitOfWork : IUnitOfWork
    {
        private readonly WebDbContext _context;
        private IDbContextTransaction _currentTransaction;
        public UnitOfWork(WebDbContext context)
        {
            _context = context;
        }
        public WebDbContext Context => _context;

        // Các repository cho từng thực thể
        private IGenericRepository<User>? _userRepository;
        private IGenericRepository<Product>? _productRepository;
        private IGenericRepository<Category>? _categoryRepository;
        private IGenericRepository<Order>? _orderRepository;
        private IGenericRepository<OrderDetail>? _orderDetailRepository;
        private IGenericRepository<Cart>? _cartRepository;
        private IGenericRepository<CartItem>? _cartItemRepository;
        private IGenericRepository<Promotion>? _promotionRepository;
        private IGenericRepository<ProductReview>? _productReviewRepository;

        // Các repository của từng DbSet
        public IGenericRepository<User> UserRepository =>
            _userRepository ??= new GenericRepository<User>(_context);
        public IGenericRepository<Product> ProductRepository =>
            _productRepository ??= new GenericRepository<Product>(_context);
        public IGenericRepository<Category> CategoryRepository =>
            _categoryRepository ??= new GenericRepository<Category>(_context);
        public IGenericRepository<Order> OrderRepository =>
            _orderRepository ??= new GenericRepository<Order>(_context);
        public IGenericRepository<OrderDetail> OrderDetailRepository =>
            _orderDetailRepository ??= new GenericRepository<OrderDetail>(_context);
        public IGenericRepository<Cart> CartRepository =>
            _cartRepository ??= new GenericRepository<Cart>(_context);
        public IGenericRepository<CartItem> CartItemRepository =>
            _cartItemRepository ??= new GenericRepository<CartItem>(_context);
        public IGenericRepository<Promotion> PromotionRepository =>
            _promotionRepository ??= new GenericRepository<Promotion>(_context);
        public IGenericRepository<ProductReview> ProductReviewRepository =>
            _productReviewRepository ??= new GenericRepository<ProductReview>(_context);

        // Phương thức Generic Repository
        public IGenericRepository<TEntity> GenericRepository<TEntity>() where TEntity : class
        {
            return new GenericRepository<TEntity>(_context);
        }

        // Lưu thay đổi trong context
        public int SaveChanges()
        {
            return _context.SaveChanges();
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        // Quản lý transaction
        public async Task BeginTransactionAsync()
        {
            if (_currentTransaction != null)
                throw new InvalidOperationException("A transaction is already in progress.");

            _currentTransaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            await _context.Database.CommitTransactionAsync();
        }

        public async Task RollbackTransactionAsync()
        {
            await _context.Database.RollbackTransactionAsync();
        }

        // Dispose
        public void Dispose()
        {
            _context.Dispose();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
        public async Task CommitAsync()
        {
            if (_currentTransaction == null)
                throw new InvalidOperationException("No transaction in progress.");

            try
            {
                await _context.SaveChangesAsync();
                await _currentTransaction.CommitAsync();
            }
            catch
            {
                await RollbackAsync();
                throw;
            }
            finally
            {
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }
        public async Task RollbackAsync()
        {
            if (_currentTransaction != null)
            {
                await _currentTransaction.RollbackAsync();
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }
    }
}
