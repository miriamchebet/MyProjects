using EMS.Models;
using EMS.Services;
using EMS.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using EMS.Models.Admin;

namespace EMS.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager; 
        private readonly IHttpContextAccessor _httpContextAccessor;
        public UserService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IHttpContextAccessor httpContextAccessor)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<(IdentityResult Result, string? UserId)> RegisterUserAsync(RegisterViewModel user, string role)
        {
            var appUser = new ApplicationUser
            {
                UserName = user.Email,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                IDNo = user.IDNo,
                PasswordHash=user.Password,
            };

            var result = await _userManager.CreateAsync(appUser, appUser.PasswordHash);

            if (!result.Succeeded)
                return (result,null);

            if (!await _roleManager.RoleExistsAsync(role))
                await _roleManager.CreateAsync(new IdentityRole(role));

            await _userManager.AddToRoleAsync(appUser, role);

            return (result, appUser.Id);
        }

        public async Task<IdentityResult> UpdateUserAsync(UpdateViewModel vm, string role)
        {
            var user = await _userManager.FindByIdAsync(vm.Id);
            if (user == null)
                return IdentityResult.Failed(new IdentityError { Description = "User not found." });

            // Update email or username
            user.Email =vm.Email;
            user.FirstName =vm.FirstName;
            user.LastName =vm.LastName;
            user.IDNo = vm.IDNo;
            user.ProfilePhoto = vm.ProfilePhoto;

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
                return updateResult;

            // Handle role updates
            var currentRoles = await _userManager.GetRolesAsync(user);

            var removeRolesResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeRolesResult.Succeeded)
                return removeRolesResult;

            if (!await _roleManager.RoleExistsAsync(role))
                await _roleManager.CreateAsync(new IdentityRole(role));

            var addRoleResult = await _userManager.AddToRoleAsync(user, role);
            return addRoleResult;
        }
        public async Task<ApplicationUser?> GetUserByEmailAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email);
        }

        public async Task<ApplicationUser> GetCurrentUserAsync()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            return await _userManager.GetUserAsync(user);
        }

        public string GetCurrentUserId()
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
    }
}
