using ServerApp.BLL.Services.InterfaceServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.BLL.ViewModels
{
    public class RecommendationResponse
    {
        public int UserId { get; set; }
        public List<RecommendedProduct> Recommendations { get; set; }
    }

    public class RecommendedProduct
    {
        public int product_id { get; set; }
        public float Score { get; set; }
    }
}
