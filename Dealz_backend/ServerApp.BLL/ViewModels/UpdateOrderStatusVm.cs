using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.BLL.ViewModels
{
    public class UpdateOrderStatusVm
    {
        public int OrderID { get; set; }
        public string NewStatus { get; set; }
    }
}
