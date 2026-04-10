using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ServerApp.DAL.Models;
using ServerApp.DAL.Data;
using ServerApp.BLL.Services.InterfaceServices;
using ServerApp.BLL.Services;
using ServerApp.DAL.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using ServerApp.BLL.ViewModels;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Hangfire;
using Hangfire.MemoryStorage;
namespace ServerApp.PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddHangfire(config =>
            {
                config.UseMemoryStorage(); // ✅ Đây là lệnh đúng sau khi cài đúng package
            });
            builder.Services.AddHangfireServer();
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddSwaggerGen(c =>
            {
                //c.SwaggerDoc("v1", new OpenApiInfo { Title = "MyAPI", Version = "v1" });
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = @"JWT Authorization header using the Bearer scheme. \r\n\r\n 
                      Enter 'Bearer' [space] and then your token in the text input below.
                      \r\n\r\nExample: 'Bearer 12345abcdef'",
                    Name = "Authorization",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {{
                          new OpenApiSecurityScheme
                          {
                              Reference = new OpenApiReference
                              {
                                  Type = ReferenceType.SecurityScheme,
                                  Id = "Bearer"
                              }
                          },
                         new string[] {}
                    }
                });
            });

            // Cấu hình Cookie Authentication
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.Cookie.Name = "MobileSalePhoneCookie";
                    options.Cookie.SameSite = SameSiteMode.None; // Cho phép cookie gửi qua cross-origin
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Chỉ gửi cookies qua HTTPS
                    options.LoginPath = "/login";  // Đường dẫn khi người dùng chưa đăng nhập
                    options.LogoutPath = "/logout";  // Đường dẫn khi người dùng đăng xuất
                });

            // Register DbContext
            builder.Services.AddDbContext<WebDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            // Cấu hình CORS cho phép gửi cookies từ frontend
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowSpecificOrigin", policy =>
                {
                    policy.WithOrigins("http://localhost:4200") // Nguồn gốc của frontend
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                });
            });

            // đăng ký cache
            builder.Services.AddMemoryCache();

            // Đăng ký services
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<ICartService, CartService>();
            builder.Services.AddScoped<ICartItemService, CartItemService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddSingleton<IEmailService, EmailService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
            builder.Services.AddScoped<ICacheService, CacheService>();
            builder.Services.AddScoped<IOrderService, OrderService>();
            builder.Services.AddScoped<IOrderDetailService, OrderDetailService>();
            builder.Services.AddScoped<IProductReviewService, ProductReviewService>();
            builder.Services.AddScoped<IPromotionService, PromotionService>();
            builder.Services.AddSingleton<IVnPayService, VnPayService>();
            builder.Services.AddScoped<ISellerWalletService, SellerWalletService>();
            builder.Services.AddScoped<IWithdrawalRequestService, WithdrawalRequestService>();
            builder.Services.AddScoped<ISellerBankInfoService, SellerBankInfoService>();
            builder.Services.AddHttpClient<IRecommendationService, RecommendationService>();
            builder.Services.AddScoped<ITrainModelService, TrainModelService>();

            builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

            builder.Services.AddIdentity<User, IdentityRole<int>>()
                .AddEntityFrameworkStores<WebDbContext>()
                .AddDefaultTokenProviders();
            //builder.Services.AddDefaultIdentity < ApplicationUser().AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>();

            builder.Services.AddAuthentication(config =>
            {
                config.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                config.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                config.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(builder.Configuration["JWT:Secret"].ToString())),
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["JWT:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["JWT:Audience"],
                    // Thêm phần xử lý để gia hạn thời gian hết hạn của token nếu cần
                    ValidateLifetime = true,  // Xác thực thời gian sống của token
                    ClockSkew = TimeSpan.Zero  // Giảm độ trễ khi kiểm tra thời gian hết hạn
                };
            });

            var app = builder.Build();
            using (var scope = app.Services.CreateScope())
            {
                var recurringJobs = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();

                recurringJobs.AddOrUpdate(
                    "TrainRecommendationModel",
                    () => TrainModelJob.RunAsync(), // background task bạn muốn gọi
                    Cron.Daily
                );
            }
            // Seed data khi khởi chạy ứng dụng
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var context = services.GetRequiredService<WebDbContext>();


                //context.Database.EnsureDeleted();
                // Áp dụng migrations nếu chưa có
                //context.Database.EnsureCreated();

                // Gọi seed data
                //await SeedData.SeedAsync(context);
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseCors("AllowSpecificOrigin");
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
