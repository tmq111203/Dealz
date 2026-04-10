using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.DAL.Models
{
    public class User : IdentityUser<int> // IdentityUser với khóa chính kiểu int
    {
        // Bổ sung thêm các thuộc tính mở rộng
        public string Role { get; set; } // Nếu cần Role riêng ngoài hệ thống IdentityRole
        public bool Status { get; set; } = true;
        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public virtual ICollection<Order> Orders { get; set; }
        public virtual Cart Cart { get; set; }
        public virtual ICollection<Product> Products { get; set; }
        public virtual ICollection<ProductReview> ProductReviews { get; set; }
        public virtual SellerBankInfo SellerBankInfo { get; set; }
        public virtual SellerWallet SellerWallet { get; set; }
        public virtual ICollection<WithdrawalRequest> WithdrawalRequest { get; set; }
    }
}
