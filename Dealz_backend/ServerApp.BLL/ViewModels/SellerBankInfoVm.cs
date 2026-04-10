using ServerApp.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.BLL.ViewModels
{
    public class InputSellerBankInfoVm
    {
        public int SellerId { get; set; }  // FK đến bảng User hoặc Seller
        public string BankName { get; set; }
        public string AccountNumber { get; set; }
        public string AccountHolder { get; set; }
        public DateTime CreatedAt { get; set; }
    }
    public class SellerBankInfoVm
    {
        public int SellerBankId { get; set; }
        public int SellerId { get; set; }  // FK đến bảng User hoặc Seller
        public string BankName { get; set; }
        public string AccountNumber { get; set; }
        public string AccountHolder { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
