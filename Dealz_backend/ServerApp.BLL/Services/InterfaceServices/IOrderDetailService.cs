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
    public interface IOrderDetailService : IBaseService<OrderDetail>
    {
        Task<List<OrderDetailVm>> GetOrderDetailsAsync(int orderId);
    }
}
