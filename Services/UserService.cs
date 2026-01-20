using EMS.Models;
using EMS.Models.Admin;
using EMS.Models.ViewModels;
using EMS.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http; // Added required using
using System.Security.Claims;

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

        // --- Identity Management Methods ---

        public async Task<(IdentityResult Result, string? UserId)> RegisterUserAsync(RegisterViewModel user, string role)
        {
            var appUser = new ApplicationUser
            {
                UserName = user.Email,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                IDNo = user.IDNo,
                // CRITICAL FIX: Removed the unsafe direct assignment to PasswordHash.
                // The correct password (clear-text) is passed to CreateAsync.
            };

            // Use the clear-text password from the ViewModel for hashing/creation
            var result = await _userManager.CreateAsync(appUser, user.Password);

            if (!result.Succeeded)
                return (result, null);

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

            // Update user properties
            user.Email = vm.Email;
            user.UserName = vm.Email; // Keep UserName and Email synchronized
            user.FirstName = vm.FirstName;
            user.LastName = vm.LastName;
            user.IDNo = vm.IDNo;
            user.ProfilePhoto = vm.ProfilePhoto;

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
                return updateResult;

            // Handle role updates (remove old, add new)
            var currentRoles = await _userManager.GetRolesAsync(user);
            var removeRolesResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeRolesResult.Succeeded)
                return removeRolesResult;

            if (!await _roleManager.RoleExistsAsync(role))
                await _roleManager.CreateAsync(new IdentityRole(role));

            var addRoleResult = await _userManager.AddToRoleAsync(user, role);
            return addRoleResult;
        }

        // --- User Lookup Methods ---

        public async Task<ApplicationUser?> GetUserByEmailAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email);
        }

        // --- Current User Context Methods (FIXED) ---

        public async Task<ApplicationUser?> GetCurrentUserAsync()
        {
            var principal = _httpContextAccessor.HttpContext?.User;
            if (principal == null) return null;
            return await _userManager.GetUserAsync(principal);
        }

        public string? GetCurrentUserId()
        {
            // This is the functional implementation that retrieves the user ID from claims.
            return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        // --- Role and Creation Helper Methods ---

        // Assuming IUserService requires a simple AssignRole method
        public async Task AssignRoleAsync(ApplicationUser newUser, string role)
        {
            if (!await _roleManager.RoleExistsAsync(role))
                await _roleManager.CreateAsync(new IdentityRole(role));

            await _userManager.AddToRoleAsync(newUser, role);
        }

        // Assuming IUserService requires a simple CreateUser method
        public async Task CreateUserAsync(ApplicationUser newUser, string defaultPassword)
        {
            await _userManager.CreateAsync(newUser, defaultPassword);
        }

        // Assuming IUserService requires a specific AssignRoleToUserAsync method
        public async Task<bool> AssignRoleToUserAsync(string userId, string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                await _roleManager.CreateAsync(new IdentityRole(roleName));
            }

            var result = await _userManager.AddToRoleAsync(user, roleName);
            return result.Succeeded;
        }

        Task<bool> IUserService.AssignRoleToUserAsync(object userId, string v)
        {
            throw new NotImplementedException();
        }

        public Task GetUserRolesAsync(ApplicationUser currentUser)
        {
            throw new NotImplementedException();
        }

        public Task FindUserByEmailAsync(string principalEmail)
        {
            throw new NotImplementedException();
        }
    }
}