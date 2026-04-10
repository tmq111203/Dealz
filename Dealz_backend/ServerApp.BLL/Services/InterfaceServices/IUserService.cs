using Microsoft.AspNetCore.Identity;
using ServerApp.BLL.Services.Base;
using ServerApp.BLL.ViewModels;
using ServerApp.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp.BLL.Services.InterfaceServices
{
    public interface IUserService : IBaseService<User>
    {
        Task<int> AddUserAsync(UserVm userVm);
        Task<bool> UpdateUserAsync(int id, UserVm userVm);

        Task<bool> DeleteUserByIdAsync(int id);
        Task<bool> DeleteUsersByIdAsync(List<int> userIds);

        Task<UserVm?> GetByUserIdAsync(int id);

        Task<PagedResult<UserVm>> GetAllUserAsync(int? pageNumber, int? pageSize);
        Task<User?> GetUserByEmailAsync(string email);
        Task<PagedResult<UserVm>> FilterUsersAsync(string? searchTerm, int? days, int? pageNumber, int? pageSize);
        Task<IdentityResult> ChangePasswordAsync(int userId, ChangePasswordVm model);
        Task<UserVm> GetCurrentUserAsync(string userId);
    }
}
