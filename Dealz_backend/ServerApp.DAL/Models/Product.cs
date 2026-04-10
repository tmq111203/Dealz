using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.DAL.Models
{
    public class Product
    {
        [Key]
        public int ProductID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        [Url]
        [StringLength(2048)]
        public string Image { get; set; }
        public int CategoryID { get; set; }
        public int SellerID { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public virtual Category Category { get; set; }
        public virtual User Seller { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
        public virtual ICollection<CartItem> CartItems { get; set; }
        public virtual ICollection<ProductReview> ProductReviews { get; set; }
    }
}
