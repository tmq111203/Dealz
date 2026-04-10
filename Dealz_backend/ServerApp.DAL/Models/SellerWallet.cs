using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.DAL.Models
{
    public class SellerWallet
    {
        [Key]
        public int SellerWalletId { get; set; }
        public int SellerId { get; set; }
        public decimal Balance { get; set; }
        public decimal PendingAmount { get; set; }
        public DateTime LastUpdated { get; set; }
        public virtual User User { get; set; }
    }
}
