using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.BLL.ViewModels
{
    public class ServiceResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public ServiceResult() { }
        public ServiceResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }
        public static ServiceResult SuccessResult(string message = "Success")
        => new ServiceResult(true, message);

        public static ServiceResult Failed(string message = "Failed")
            => new ServiceResult(false, message);
    }
}
