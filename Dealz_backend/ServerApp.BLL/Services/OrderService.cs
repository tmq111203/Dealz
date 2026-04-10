using MailKit.Search;
using Newtonsoft.Json;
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
    public class OrderService : BaseService<Order>, IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICartService _cartService;

        public OrderService(IUnitOfWork unitOfWork, ICartService cartService) : base(unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _cartService = cartService;
        }

        public async Task<List<SellerOrderVm>> GetOrdersByUserAsync(int userId)
        {
            // Lấy tất cả các OrderDetail có Order thuộc về user này, và bao gồm thông tin Product và Order
            var orderDetails = await _unitOfWork.GenericRepository<OrderDetail>()
                .GetAllAsync(
                    od => od.Order.UserID == userId,
                    includesProperties: "Product,Order"
                );

            var groupedOrders = orderDetails.GroupBy(od => od.OrderID);

            var result = new List<SellerOrderVm>();

            foreach (var group in groupedOrders)
            {
                var firstDetail = group.First();
                var order = firstDetail.Order;

                var sellerOrderVm = new SellerOrderVm
                {
                    OrderID = order.OrderID,
                    UserID = order.UserID,
                    OrderDate = order.OrderDate,
                    Status = order.Status,
                    TotalAmount = order.TotalAmount,
                    IsPaid = order.IsPaid,
                    PaidAt = order.PaidAt,
                    FirstName = order.FirstName,
                    LastName = order.LastName,
                    Address = order.Address,
                    Phone = order.Phone,
                    Postcode = order.Postcode,
                    Details = group.Select(od => new SellerOrderDetailVm
                    {
                        ProductID = od.ProductID,
                        ProductName = od.Product.Name,
                        Quantity = od.Quantity,
                        UnitPrice = od.UnitPrice
                    }).ToList()
                };

                result.Add(sellerOrderVm);
            }

            return result;
        }

        public async Task<OrderVm?> GetOrderByIdAsync(int orderId)
        {
            var order = await _unitOfWork.GenericRepository<Order>().GetByIdAsync(orderId);
            if (order == null) return null;

            return new OrderVm
            {
                OrderID = order.OrderID,
                UserID = order.UserID,
                OrderDate = order.OrderDate,
                Status = order.Status,
                PromoID = order.PromoID,
                TotalAmount = order.TotalAmount,
                IsPaid = order.IsPaid,
                PaidAt = order.PaidAt,
                FirstName = order.FirstName,
                LastName = order.LastName,
                Address = order.Address,
                Phone = order.Phone,
                Postcode = order.Postcode,
            };
        }

        public async Task<ServiceResult> CancelOrderByCustomerAsync(int orderId, int userId)
        {
            var order = await _unitOfWork.GenericRepository<Order>().GetByIdAsync(orderId);
            if (order == null || order.UserID != userId || order.Status != "Pending")
                return ServiceResult.Failed("Không thể hủy đơn hàng.");

            order.Status = "Cancelled by Customer";
            await _unitOfWork.GenericRepository<Order>().UpdateAsync(order);
            await _unitOfWork.SaveChangesAsync();
            return ServiceResult.SuccessResult("Đã hủy đơn hàng.");
        }

        public async Task<ServiceResult> ConfirmOrderBySellerAsync(int orderId, int sellerId)
        {
            var order = await _unitOfWork.GenericRepository<Order>().GetByIdAsync(orderId);
            if (order == null) return ServiceResult.Failed("Không tìm thấy đơn hàng.");

            var orderDetails = await _unitOfWork.GenericRepository<OrderDetail>()
                .GetAllAsync(od => od.OrderID == orderId, includesProperties: "Product");

            if (!orderDetails.All(od => od.Product.SellerID == sellerId))
                return ServiceResult.Failed("Bạn không có quyền xác nhận đơn hàng này.");

            order.Status = "Confirmed by Seller";
            await _unitOfWork.GenericRepository<Order>().UpdateAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return ServiceResult.SuccessResult("Đã xác nhận đơn hàng.");
        }

        public async Task<ServiceResult> UpdateOrderStatusBySellerAsync(int orderId, string newStatus, int sellerId)
        {
            var order = await _unitOfWork.GenericRepository<Order>().GetByIdAsync(orderId);
            if (order == null) return ServiceResult.Failed("Không tìm thấy đơn hàng.");

            var orderDetails = await _unitOfWork.GenericRepository<OrderDetail>()
                .GetAllAsync(od => od.OrderID == orderId, includesProperties: "Product");

            if (!orderDetails.All(od => od.Product.SellerID == sellerId))
                return ServiceResult.Failed("Bạn không có quyền cập nhật đơn hàng này.");

            order.Status = newStatus;
            await _unitOfWork.GenericRepository<Order>().UpdateAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return ServiceResult.SuccessResult("Cập nhật trạng thái thành công.");
        }

        public async Task<ServiceResult> CancelOrderBySellerAsync(int orderId, int sellerId)
        {
            var order = await _unitOfWork.GenericRepository<Order>().GetByIdAsync(orderId);
            if (order == null) return ServiceResult.Failed("Không tìm thấy đơn hàng.");

            var orderDetails = await _unitOfWork.GenericRepository<OrderDetail>()
                .GetAllAsync(od => od.OrderID == orderId, includesProperties: "Product");

            if (!orderDetails.All(od => od.Product.SellerID == sellerId))
                return ServiceResult.Failed("Bạn không có quyền hủy đơn hàng này.");

            order.Status = "Cancelled by Seller";
            await _unitOfWork.GenericRepository<Order>().UpdateAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return ServiceResult.SuccessResult("Đã hủy đơn hàng.");
        }

        public async Task<TotalBill> CreateOrderFromCartAsync(int userId, orderUserInfo orderUserInfo)
        {
            var cartItems = await _cartService.GetCartItemsAsync(userId);
            if (!cartItems.Any()) throw new ArgumentException("GIỏ hàng trống");

            var productIds = cartItems.Select(ci => ci.ProductID).ToList();
            var products = await _unitOfWork.GenericRepository<Product>()
                .GetAllAsync(p => productIds.Contains(p.ProductID));

            var cartItemsWithSeller = cartItems.Select(ci =>
            {
                var product = products.First(p => p.ProductID == ci.ProductID);
                return new { Product = product, ci.Quantity };
            });

            var groupedBySeller = cartItemsWithSeller.GroupBy(x => x.Product.SellerID);

            var createdOrders = new List<Order>();
            decimal total = 0;

            foreach (var group in groupedBySeller)
            {
                var orderTotal = group.Sum(x => x.Product.Price * x.Quantity);

                var order = new Order
                {
                    UserID = userId,
                    OrderDate = DateTime.Now,
                    Status = "Pending",
                    TotalAmount = orderTotal,
                    IsPaid = false,
                    PaidAt = DateTime.Now,
                    FirstName = orderUserInfo.FirstName,
                    LastName = orderUserInfo.LastName,
                    Address = orderUserInfo.Address,
                    Phone = orderUserInfo.Phone,
                    Postcode = orderUserInfo.Postcode,
                };

                await _unitOfWork.GenericRepository<Order>().AddAsync(order);
                await _unitOfWork.SaveChangesAsync();

                createdOrders.Add(order);
                total += order.TotalAmount;
                foreach (var item in group)
                {
                    if (item.Product.Stock < item.Quantity)
                        throw new ArgumentException($"Không đủ hàng cho sản phẩm {item.Product.Name}.");

                    item.Product.Stock -= item.Quantity;

                    await _unitOfWork.GenericRepository<OrderDetail>().AddAsync(new OrderDetail
                    {
                        OrderID = order.OrderID,
                        ProductID = item.Product.ProductID,
                        Quantity = item.Quantity,
                        UnitPrice = item.Product.Price
                    });

                    await _unitOfWork.GenericRepository<Product>().UpdateAsync(item.Product);
                }
            }

            await _cartService.ClearCartAsync(userId);
            await _unitOfWork.SaveChangesAsync();

            // Lấy đơn đầu tiên làm đại diện để thanh toán (tuỳ yêu cầu, bạn có thể tính tổng nếu muốn)
            var mainOrder = createdOrders.First();
            var allOrderIds = createdOrders.Select(o => o.OrderID).ToList();

            var result = new TotalBill
            {
                OrderIds = allOrderIds,
                TotalAmount = total
            };

            return result;
        }
        public async Task<List<SellerOrderVm>> GetOrdersBySellerAsync(int sellerId)
        {
            // Lấy các OrderDetail có liên quan đến seller này
            var orderDetails = await _unitOfWork.GenericRepository<OrderDetail>()
                .GetAllAsync(od => od.Product.SellerID == sellerId, includesProperties: "Product,Order");

            // Nhóm theo OrderID
            var groupedOrders = orderDetails
                .GroupBy(od => od.OrderID);

            var result = new List<SellerOrderVm>();

            foreach (var group in groupedOrders)
            {
                var firstDetail = group.First();
                var order = firstDetail.Order;

                var sellerOrderVm = new SellerOrderVm
                {
                    OrderID = order.OrderID,
                    UserID = order.UserID,
                    OrderDate = order.OrderDate,
                    Status = order.Status,
                    TotalAmount = order.TotalAmount, // hoặc tính lại theo sản phẩm của seller
                    IsPaid = order.IsPaid,
                    PaidAt = order.PaidAt,
                    FirstName = order.FirstName,
                    LastName = order.LastName,
                    Address = order.Address,
                    Phone = order.Phone,
                    Postcode = order.Postcode,
                    Details = group.Select(od => new SellerOrderDetailVm
                    {
                        ProductID = od.ProductID,
                        ProductName = od.Product.Name,
                        Quantity = od.Quantity,
                        UnitPrice = od.UnitPrice
                    }).ToList()
                };

                result.Add(sellerOrderVm);
            }

            return result;
        }
    }

}
