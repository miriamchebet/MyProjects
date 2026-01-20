using EMS.Models;
using EMS.Services;
using EMS.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using EMS.Models.Admin;

namespace EMS.Services
{
    public interface IUserService { 

        Task<(IdentityResult Result, string? UserId)> RegisterUserAsync(RegisterViewModel user, string role);
        //Task<(IdentityResult Result, string? UserId)> RegisterUserAndReturnIdAsync(string email, string password, string role); // optional
        Task<IdentityResult> UpdateUserAsync(UpdateViewModel user, string role);
        Task<ApplicationUser?> GetUserByEmailAsync(string email);
        Task<ApplicationUser> GetCurrentUserAsync();
        string GetCurrentUserId();
        Task AssignRoleAsync(ApplicationUser newUser, string v);
        Task CreateUserAsync(ApplicationUser newUser, string defaultPassword);
        Task<bool> AssignRoleToUserAsync(object userId, string v);
        Task GetUserRolesAsync(ApplicationUser currentUser);
        Task FindUserByEmailAsync(string principalEmail);
    }
}
