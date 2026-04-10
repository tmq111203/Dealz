using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.BLL.ViewModels
{
    public class PaymentWebhookDto
    {
        public int OrderId { get; set; }
        public string PaymentGateway { get; set; }
        public string TransactionId { get; set; }
        public decimal PaidAmount { get; set; }
    }
    public class VnPaymentRequestModel
    {
        public List<int> OrderIds { get; set; }
        public string FullName { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
