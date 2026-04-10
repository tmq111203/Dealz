using ServerApp.DAL.Models;
using ServerApp.DAL.Repositories.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.DAL.Repositories.Interface
{
    public interface IProductReviewRepository : IGenericRepository<ProductReview>
    {
    }
}
