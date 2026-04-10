using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.BLL.Services.InterfaceServices
{
    public interface IRecommendationService
    {
        Task<List<int>> GetRecommendations(int userId);
    }
}
