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
    public interface IOrderService : IBaseService<Order>
    {
        Task<List<SellerOrderVm>> GetOrdersByUserAsync(int userId);
        Task<OrderVm?> GetOrderByIdAsync(int orderId);
        Task<ServiceResult> CancelOrderByCustomerAsync(int orderId, int userId);
        Task<ServiceResult> ConfirmOrderBySellerAsync(int orderId, int sellerId);
        Task<ServiceResult> UpdateOrderStatusBySellerAsync(int orderId, string newStatus, int sellerId);
        Task<ServiceResult> CancelOrderBySellerAsync(int orderId, int sellerId);
        Task<TotalBill> CreateOrderFromCartAsync(int userId, orderUserInfo orderUserInfo);
        Task<List<SellerOrderVm>> GetOrdersBySellerAsync(int sellerId);
    }

}
