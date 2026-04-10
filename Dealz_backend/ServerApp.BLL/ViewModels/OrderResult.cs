using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.BLL.ViewModels
{
    public class OrderResult
    {
        public string Message { get; set; }
        public int OrderId { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
