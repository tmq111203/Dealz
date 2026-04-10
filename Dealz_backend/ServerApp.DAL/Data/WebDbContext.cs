using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using ServerApp.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ServerApp.DAL.Models.AuthenticationModels;

namespace ServerApp.DAL.Data
{
    public class WebDbContext : IdentityDbContext<User, IdentityRole<int>, int>
    {
        public WebDbContext(DbContextOptions<WebDbContext> options) : base(options) { }

        // DbSet for each table
        public DbSet<User> Users { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductReview> ProductReviews { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<SellerBankInfo> SellerBankInfos { get; set; }
        public DbSet<SellerWallet> SellerWallets { get; set; }
        public DbSet<WithdrawalRequest> WithdrawalRequests { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User - Cart (1-1)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Cart)
                .WithOne(c => c.User)
                .HasForeignKey<Cart>(c => c.UserID)
                .OnDelete(DeleteBehavior.Cascade);

            // User - Orders (1-N)
            modelBuilder.Entity<User>()
                .HasMany(u => u.Orders)
                .WithOne(o => o.User)
                .HasForeignKey(o => o.UserID)
                .OnDelete(DeleteBehavior.Cascade);

            // User - Products (Seller) (1-N)
            modelBuilder.Entity<User>()
                .HasMany(u => u.Products)
                .WithOne(p => p.Seller)
                .HasForeignKey(p => p.SellerID)
                .OnDelete(DeleteBehavior.Restrict); // Không tự động xóa sản phẩm nếu xóa user seller

            // User - ProductReviews (1-N)
            modelBuilder.Entity<User>()
                .HasMany(u => u.ProductReviews)
                .WithOne(r => r.User)
                .HasForeignKey(r => r.UserID)
                .OnDelete(DeleteBehavior.Cascade);

            // Category - Products (1-N)
            modelBuilder.Entity<Category>()
                .HasMany(c => c.Products)
                .WithOne(p => p.Category)
                .HasForeignKey(p => p.CategoryID)
                .OnDelete(DeleteBehavior.Restrict); // Không tự động xóa sản phẩm nếu xóa Category

            // Product - OrderDetails (1-N)
            modelBuilder.Entity<Product>()
                .HasMany(p => p.OrderDetails)
                .WithOne(od => od.Product)
                .HasForeignKey(od => od.ProductID)
                .OnDelete(DeleteBehavior.Cascade);

            // Product - CartItems (1-N)
            modelBuilder.Entity<Product>()
                .HasMany(p => p.CartItems)
                .WithOne(ci => ci.Product)
                .HasForeignKey(ci => ci.ProductID)
                .OnDelete(DeleteBehavior.Cascade);

            // Product - ProductReviews (1-N)
            modelBuilder.Entity<Product>()
                .HasMany(p => p.ProductReviews)
                .WithOne(r => r.Product)
                .HasForeignKey(r => r.ProductID)
                .OnDelete(DeleteBehavior.Cascade);

            // Order - OrderDetails (1-N)
            modelBuilder.Entity<Order>()
                .HasMany(o => o.OrderDetails)
                .WithOne(od => od.Order)
                .HasForeignKey(od => od.OrderID)
                .OnDelete(DeleteBehavior.Cascade);

            // Order - Promotion (N-1, Optional)
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Promotion)
                .WithMany(p => p.Orders)
                .HasForeignKey(o => o.PromoID)
                .OnDelete(DeleteBehavior.SetNull);

            // Cart - CartItems (1-N)
            modelBuilder.Entity<Cart>()
                .HasMany(c => c.CartItems)
                .WithOne(ci => ci.Cart)
                .HasForeignKey(ci => ci.CartID)
                .OnDelete(DeleteBehavior.Cascade);

            // User - SellerBankInfo (1-1)
            modelBuilder.Entity<User>()
                .HasOne(u => u.SellerBankInfo)
                .WithOne(sb => sb.User)
                .HasForeignKey<SellerBankInfo>(sb => sb.SellerId)
                .OnDelete(DeleteBehavior.Cascade);

            // User - SellerWallet (1-1)
            modelBuilder.Entity<User>()
                .HasOne(u => u.SellerWallet)
                .WithOne(sw => sw.User)
                .HasForeignKey<SellerWallet>(sw => sw.SellerId)
                .OnDelete(DeleteBehavior.Cascade);

            // User - WithdrawalRequest (1-N)
            modelBuilder.Entity<User>()
                .HasMany(u => u.WithdrawalRequest)
                .WithOne(o => o.User)
                .HasForeignKey(o => o.SellerId)
                .OnDelete(DeleteBehavior.Cascade);

            //Seed data
            modelBuilder.Entity<User>().HasData(
        new User { Id = 1, UserName = "admin", Email = "admin@example.com", Role = "admin", PasswordHash = "admin123", CreatedAt = DateTime.UtcNow },
        new User { Id = 2, UserName = "seller01", Email = "seller01@example.com", Role = "seller", PasswordHash = "seller123", CreatedAt = DateTime.UtcNow },
        new User { Id = 3, UserName = "customer01", Email = "customer01@example.com", Role = "customer", PasswordHash = "customer123", CreatedAt = DateTime.UtcNow }
    );

            // 2. Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryID = 1, Name = "Electronics" },
                new Category { CategoryID = 2, Name = "Books" },
                new Category { CategoryID = 3, Name = "Fashion" }
            );

            // 3. Seed Products
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    ProductID = 1,
                    Name = "Smartphone X",
                    Description = "Latest model",
                    Price = 999,
                    Stock = 50,
                    CategoryID = 1,
                    SellerID = 2,
                    CreatedAt = DateTime.UtcNow,
                    Image = "https://example.com/images/smartphone.jpg"
                },
                new Product
                {
                    ProductID = 2,
                    Name = "Laptop Pro",
                    Description = "High performance laptop",
                    Price = 1500,
                    Stock = 30,
                    CategoryID = 1,
                    SellerID = 2,
                    CreatedAt = DateTime.UtcNow,
                    Image = "https://example.com/images/laptop.jpg"
                },
                new Product
                {
                    ProductID = 3,
                    Name = "Novel Y",
                    Description = "Best-seller book",
                    Price = 20,
                    Stock = 100,
                    CategoryID = 2,
                    SellerID = 2,
                    CreatedAt = DateTime.UtcNow,
                    Image = "https://example.com/images/book.jpg"
                }
            );

            // 4. Seed Promotions
            modelBuilder.Entity<Promotion>().HasData(
                new Promotion { PromoID = 1, Code = "SALE10", Discount = 10, StartDate = DateTime.UtcNow.AddDays(-10), EndDate = DateTime.UtcNow.AddDays(10) },
                new Promotion { PromoID = 2, Code = "NEWUSER20", Discount = 20, StartDate = DateTime.UtcNow.AddDays(-5), EndDate = DateTime.UtcNow.AddDays(30) }
            );

            // 5. Seed Cart (cho customer01)
            modelBuilder.Entity<Cart>().HasData(
                new Cart { CartID = 1, UserID = 3 }
            );

            // 6. Seed CartItems
            modelBuilder.Entity<CartItem>().HasData(
                new CartItem { CartItemID = 1, CartID = 1, ProductID = 1, Quantity = 2 },
                new CartItem { CartItemID = 2, CartID = 1, ProductID = 3, Quantity = 1 }
            );

            // 7. Seed Orders
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderID = 1, UserID = 3, OrderDate = DateTime.UtcNow.AddDays(-2), TotalAmount = 1019, Status = "completed", PromoID = 1 },
                new Order { OrderID = 2, UserID = 3, OrderDate = DateTime.UtcNow.AddDays(-1), TotalAmount = 20, Status = "pending", PromoID = null }
            );

            // 8. Seed OrderDetails
            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailID = 1, OrderID = 1, ProductID = 1, Quantity = 1, UnitPrice = 999 },
                new OrderDetail { OrderDetailID = 2, OrderID = 1, ProductID = 3, Quantity = 1, UnitPrice = 20 },
                new OrderDetail { OrderDetailID = 3, OrderID = 2, ProductID = 3, Quantity = 1, UnitPrice = 20 }
            );

            // 9. Seed ProductReviews
            modelBuilder.Entity<ProductReview>().HasData(
                new ProductReview { ReviewID = 1, ProductID = 1, UserID = 3, Rating = 5, Comment = "Excellent phone!", CreatedAt = DateTime.UtcNow.AddDays(-1) },
                new ProductReview { ReviewID = 2, ProductID = 3, UserID = 3, Rating = 4, Comment = "Good book.", CreatedAt = DateTime.UtcNow.AddDays(-1) }
            );
        }
    }
}
