using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.BLL.Services
{
    public interface ITrainModelService
    {
        Task<bool> RunTrainingScriptAsync();
    }

    public class TrainModelService : ITrainModelService
    {
        public async Task<bool> RunTrainingScriptAsync()
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "python", // Hoặc đường dẫn đầy đủ tới python.exe nếu cần
                    Arguments = "../../AI/recommendation_api/update_data_and_train.py",
                    WorkingDirectory = "../../AI/recommendation_api",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(psi);

                if (process == null)
                    return false;

                string output = await process.StandardOutput.ReadToEndAsync();
                string errors = await process.StandardError.ReadToEndAsync();

                await process.WaitForExitAsync();

                // Ghi log nếu cần
                Console.WriteLine("PYTHON OUTPUT:\n" + output);
                Console.WriteLine("PYTHON ERRORS:\n" + errors);
                Console.WriteLine("WorkingDirectory: " + Directory.GetCurrentDirectory());
                Console.WriteLine(output);
                if (!string.IsNullOrWhiteSpace(errors))
                    Console.WriteLine("ERROR: " + errors);

                return process.ExitCode == 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.Message);
                return false;
            }
        }
    }
}
