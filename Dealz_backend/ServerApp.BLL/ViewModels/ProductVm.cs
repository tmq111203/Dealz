using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.BLL.ViewModels
{
    public class InputProductVm
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Image { get; set; }
        public int CategoryID { get; set; }
        public int SellerID { get; set; }
        public DateTime CreatedAt { get; set; }
    }
    public class ProductVm
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Image { get; set; }
        public int CategoryID { get; set; }
        public int SellerID { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
