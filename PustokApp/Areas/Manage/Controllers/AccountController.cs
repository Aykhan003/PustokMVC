using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PustokApp.Models;

namespace PustokApp.Areas.Manage.Controllers
{
    [Area("Manage")]
    public class AccountController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;

        public AccountController(RoleManager<IdentityRole> roleManager, UserManager<AppUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public IActionResult Login()
        {
            return View();
        }

        public async Task<IActionResult> CreateRoles()
        {
            string[] roles = { "Member", "Admin" };

            foreach (var role in roles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    await _roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            return Ok("Default roles created.");
        }

        public async Task<IActionResult> CreateAdminUser()
        {
            var user = new AppUser
            {
                UserName = "admin",
                FullName = "Admin User",
                Email = "admin@company.com"
            };
            var result = await _userManager.CreateAsync(user, "Admin123!");
            if (!result.Succeeded)
            {
                return Json(result.Errors);
            }
            return Content("Admin user created successfully.");

        }
    }
}
