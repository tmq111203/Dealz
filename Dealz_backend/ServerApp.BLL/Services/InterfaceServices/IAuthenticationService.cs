using Microsoft.AspNetCore.Mvc;
using ServerApp.BLL.ViewModels;
using ServerApp.BLL.ViewModels.Authentication;
using ServerApp.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.BLL.Services.InterfaceServices
{
    public interface IAuthenticationService
    {
        Task<ServiceResult> RegisterUserAsync(UserVm register);
        Task<IActionResult> LoginUserAsync(LoginVm loginVm);
        Task<IActionResult> ForgotPasswordUserAsync(string email);
        Task<IActionResult> ResetPasswordUserAsync(ResetPasswordVm resetPasswordVm);
        Task<ServiceResult> VerifyEmailAsync(string email, string code);
        Task<AuthResultVm> RefreshTokenAsync(string refreshToken);
    }
}
