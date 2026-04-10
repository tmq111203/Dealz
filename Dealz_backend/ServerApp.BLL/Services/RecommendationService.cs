using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using ServerApp.BLL.Services.InterfaceServices;
using ServerApp.BLL.ViewModels;
namespace ServerApp.BLL.Services
{
    public class RecommendationService : IRecommendationService
    {
        private readonly HttpClient _httpClient;

        public RecommendationService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<int>> GetRecommendations(int userId)
        {
            var response = await _httpClient.GetFromJsonAsync<RecommendationResponse>($"http://localhost:8000/recommend/{userId}");
            return response?.Recommendations?.Select(r => r.product_id).ToList() ?? new List<int>();
        }
    }
}
