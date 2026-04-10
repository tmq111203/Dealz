using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.BLL.ViewModels
{
    public class InputCartVm
    {
        public int UserID { get; set; }
    }
    public class CartVm
    {
        public int CartID { get; set; }
        public int UserID { get; set; }
    }
}
