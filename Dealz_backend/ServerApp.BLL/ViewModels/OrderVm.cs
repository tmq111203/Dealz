using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.BLL.ViewModels
{
    public class InputOrderVm
    {
        public int UserID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public int? PromoID { get; set; } // Nullable
        public bool? IsPaid { get; set; }
        public DateTime? PaidAt { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Postcode { get; set; }
    }
    public class OrderVm
    {
        public int OrderID { get; set; }
        public int UserID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public int? PromoID { get; set; } // Nullable
        public bool? IsPaid { get; set; }
        public DateTime? PaidAt { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Postcode { get; set; }
    }
    public class orderUserInfo
    {
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Postcode { get; set; }
    }
    public class SellerOrderVm
    {
        public int OrderID { get; set; }
        public int UserID { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public bool? IsPaid { get; set; }
        public DateTime? PaidAt { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Postcode { get; set; }
        public List<SellerOrderDetailVm> Details { get; set; } = new();
    }
    public class TotalBill
    {
        public List<int> OrderIds { get; set; }
        public decimal TotalAmount { get; set; }

    }
}
