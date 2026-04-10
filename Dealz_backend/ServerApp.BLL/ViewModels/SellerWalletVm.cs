using ServerApp.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.BLL.ViewModels
{
    public class InputSellerWalletVm
    {
        public int SellerId { get; set; }
        public decimal Balance { get; set; }
        public decimal PendingAmount { get; set; }
        public DateTime LastUpdated { get; set; }
    }
    public class SellerWalletVm
    {
        public int SellerWalletId { get; set; }
        public int SellerId { get; set; }
        public decimal Balance { get; set; }
        public decimal PendingAmount { get; set; }
        public DateTime LastUpdated { get; set; }
    }
}
