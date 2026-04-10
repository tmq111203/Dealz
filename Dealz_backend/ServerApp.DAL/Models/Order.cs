using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.DAL.Models
{
    public class Order
    {
        [Key]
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

        // Navigation properties
        public virtual User User { get; set; }
        public virtual Promotion Promotion { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
    }
}
