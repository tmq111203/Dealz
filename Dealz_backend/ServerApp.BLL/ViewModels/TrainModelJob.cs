using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.BLL.ViewModels
{
    public static class TrainModelJob
    {
        public static async Task RunAsync()
        {
            var client = new HttpClient();
            await client.PostAsync("http://localhost:8000/api/aitraining/run", null);
        }
    }
}
