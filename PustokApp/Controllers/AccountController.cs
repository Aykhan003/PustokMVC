using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PustokApp.Data;
using PustokApp.Models;
using PustokApp.ViewModels;

namespace PustokApp.Controllers
{
    public class AccountController
        (
        PustokDbContext context,
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole> roleManager,
        SignInManager<AppUser> signInManager
        )
        : Controller
    {
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(UserRegisterVm userRegisterVm)
        {
            if (!ModelState.IsValid)
                return View();
            var user = await userManager.FindByNameAsync(userRegisterVm.UserName);
            if (user != null)
            {
                ModelState.AddModelError("UserName", "This username already exists");
                return View();
            }
            user = await userManager.FindByEmailAsync(userRegisterVm.Email);
            if (user != null)
            {
                ModelState.AddModelError("Email", "This email already exists");
                return View();
            }
            user = new AppUser
            {
                FullName = userRegisterVm.FullName,
                UserName = userRegisterVm.UserName,
                Email = userRegisterVm.Email
            };
            var result = await userManager.CreateAsync(user, userRegisterVm.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View();
            }
            await userManager.AddToRoleAsync(user, "Member");
            return RedirectToAction("login", "account");
        }

        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(UserLoginVm userLoginVm, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid)
            { 
                return View();
            }
            AppUser? user = await userManager.FindByNameAsync(userLoginVm.UserNameorEmail);
            if (user == null || await userManager.IsInRoleAsync(user, "Admin"))
            {

                user = await userManager.FindByEmailAsync(userLoginVm.UserNameorEmail);
                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "Username or password is incorrect");
                    return View();
                }
            }
            
            var result = await signInManager.PasswordSignInAsync(user, userLoginVm.Password, userLoginVm.RememberMe, true);
            if(result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Your account is locked. Please try again later.");
                return View();
            }
            
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Username or password is incorrect");
                return View();
            }
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction("index", "home");
        }
        [Authorize(Roles = "Member")]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("index", "home");
        }
    }
}
