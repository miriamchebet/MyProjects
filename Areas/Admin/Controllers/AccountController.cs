using EMS.Models;
using EMS.Models.Admin;
using global::EMS.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace EMS.Areas.Admin.Controllers
{
    namespace EMS.Areas.Admin.Controllers
    {
        [Area("Admin")]
        [Authorize(Roles = "Admin")]
        //[Route("Admin/[controller]")] // Explicit route
        public class AccountController : Controller
        {
            private readonly UserManager<ApplicationUser> _userManager;
            private readonly RoleManager<IdentityRole> _roleManager;
            private readonly SignInManager<ApplicationUser> _signInManager;

            public AccountController(
                UserManager<ApplicationUser> userManager,
                RoleManager<IdentityRole> roleManager,
                SignInManager<ApplicationUser> signInManager)
            {
                _userManager = userManager;
                _roleManager = roleManager;
                _signInManager = signInManager;
            }

            // ===== ROLE MANAGEMENT =====
            [HttpGet]
            public IActionResult Roles()
            {
                var roles = _roleManager.Roles.ToList();
                return View(roles);
            }

            [HttpPost("CreateRole", Name = "CreateRole")] // Add Name
            [ValidateAntiForgeryToken]
            
            public async Task<IActionResult> CreateRole(string roleName)
            {
                if (!string.IsNullOrWhiteSpace(roleName) && !await _roleManager.RoleExistsAsync(roleName))
                {
                    await _roleManager.CreateAsync(new IdentityRole(roleName.Trim()));
                    TempData["Success"] = "Role created successfully.";
                }
                return RedirectToAction(nameof(Roles));
            }

            [HttpPost]
            public async Task<IActionResult> DeleteRole(string id)
            {
                var role = await _roleManager.FindByIdAsync(id);
                if (role != null)
                {
                    await _roleManager.DeleteAsync(role);
                    TempData["Success"] = "Role deleted.";
                }
                return RedirectToAction(nameof(Roles));
            }

            // ===== USER MANAGEMENT =====
            [HttpGet]
            public async Task<IActionResult> Register()
            {
                var roles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
                var model = new RegisterViewModel { AvailableRoles = roles };
                return View(model);
            }

            [HttpPost]
            public async Task<IActionResult> Register(RegisterViewModel model)
            {
                model.AvailableRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();

                if (ModelState.IsValid)
                {
                    var user = new ApplicationUser { UserName = model.Email, Email = model.Email };
                    var result = await _userManager.CreateAsync(user, model.Password);

                    if (result.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(user, model.Role);
                        TempData["Success"] = "User created and assigned to role.";
                        return RedirectToAction(nameof(Users));
                    }

                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }

                return View(model);
            }

            [HttpGet]
            public IActionResult Users()
            {
                var users = _userManager.Users.ToList();
                return View(users);
            }

            [HttpPost]
            public async Task<IActionResult> DeleteUser(string id)
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user != null)
                {
                    await _userManager.DeleteAsync(user);
                    TempData["Success"] = "User deleted successfully.";
                }

                return RedirectToAction(nameof(Users));
            }

            // ===== AUTHENTICATION =====
            [AllowAnonymous]
            [HttpGet]
            public IActionResult Login(string? returnUrl = null)
            {
                ViewData["ReturnUrl"] = returnUrl;
                return View();
            }

            [AllowAnonymous]
            [HttpPost]
            public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
            {
                if (!ModelState.IsValid)
                    return View(model);

                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);

                if (result.Succeeded)
                {
                    var user = await _userManager.FindByEmailAsync(model.Email);
                    var roles = await _userManager.GetRolesAsync(user);

                    if (roles.Contains("Admin"))
                        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                    else if (roles.Contains("EstateManager"))
                        return RedirectToAction("Index", "Dashboard", new { area = "Manager" });
                    else if (roles.Contains("Tenant"))
                        return RedirectToAction("Index", "Dashboard", new { area = "Tenant" });
                    else
                        return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("", "Invalid login attempt");
                return View(model);
            }

            [HttpPost]
            public async Task<IActionResult> Logout()
            {
                await _signInManager.SignOutAsync();
                return RedirectToAction("Login", "Account");
            }
        }
    }

}
