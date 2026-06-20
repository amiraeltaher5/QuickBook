using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using QuickBookPro.Models;
using QuickBookPro.ViewModels;

namespace QuickBookPro.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        // Register
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM vm)
        {
            if (ModelState.IsValid)
            {
                AppUser newUser = new()
                {
                    UserName = vm.UserName,
                    Address = vm.Address,
                };

                IdentityResult res = await _userManager.CreateAsync(newUser, vm.Password);

                if (res.Succeeded)
                {
                    // Add Claim
                    await _userManager.AddClaimAsync(newUser, new System.Security.Claims.Claim("Address", vm.Address ?? ""));

                    // Assign Role
                    if (!await _roleManager.RoleExistsAsync("User"))
                        await _roleManager.CreateAsync(new IdentityRole("User"));

                    await _userManager.AddToRoleAsync(newUser, "User");

                    await _signInManager.SignInAsync(newUser, isPersistent: false);
                    return RedirectToAction("Index", "Booking");
                }
                else
                {
                    foreach (var error in res.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }
            return View(vm);
        }

        // Login
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVM vm)
        {
            if (ModelState.IsValid)
            {
                var res = await _signInManager.PasswordSignInAsync(vm.Username, vm.Password, vm.RememberMe, true);

                if (res.Succeeded)
                {
                    return RedirectToAction("Index", "Booking");
                }
                else
                {
                    ModelState.AddModelError("", "Invalid username or password.");
                }
            }
            return View(vm);
        }

        // Logout
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
}