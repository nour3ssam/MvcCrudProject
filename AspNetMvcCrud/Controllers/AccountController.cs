using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using AspNetMvcCrud.Models;
using AspNetMvcCrud.ViewModel.Identity;
using System.Threading.Tasks;

namespace AspNetMvcCrud.Controllers
{
    public class AccountController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> RegisterUniqueEmail(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return Json(true);
            }

            return Json("Email is already taken.");
        }

        public IActionResult RegisterValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return Json("Password is required.");

            if (password.Length < 6)
                return Json("Password is too short.");

            if (!password.Any(char.IsUpper))
                return Json("Password must contain at least one uppercase letter.");

            if (!password.Any(char.IsLower))
                return Json("Password must contain at least one lowercase letter.");

            if (!password.Any(char.IsDigit))
                return Json("Password must contain at least one digit.");

            if (password.All(char.IsLetterOrDigit))
                return Json("Password must contain at least one special character.");

            return Json(true); 
        }





        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveRegister(RegisterViewModel registerViewModel)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser user = new ApplicationUser
                {
                    UserName = registerViewModel.UserName,
                    Email = registerViewModel.Email,
                  //  PasswordHash = registerViewModel.Password
                };
                IdentityResult result = await _userManager.CreateAsync(user, registerViewModel.Password);
                if (result.Succeeded)
                {
                    // assign Role
                   await _userManager.AddToRoleAsync(user, "user");

                    // Generate Cookie
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("", item.Description);

                }
            }

            return View("Register", registerViewModel);
        }





        [Authorize(Roles = "admin")]
        public IActionResult AdminRegister()
        {
            var roles = _roleManager.Roles.ToList();
            ViewBag.Roles = new SelectList(roles, "Name", "Name");
            return View();
        }



        [Authorize(Roles = "admin")]
        [HttpPost]
        public async Task<IActionResult> AdminSaveRegister(AdminRegisterViewModel adminRegisterViewModel)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser user = new ApplicationUser
                {
                    UserName = adminRegisterViewModel.UserName,
                    Email = adminRegisterViewModel.Email,
                    //  PasswordHash = registerViewModel.Password
                };
                IdentityResult result = await _userManager.CreateAsync(user, adminRegisterViewModel.Password);
                if (result.Succeeded)
                {
                    //if (!await _roleManager.RoleExistsAsync(adminRegisterViewModel.Role))
                    //{
                    //    await _roleManager.CreateAsync(new IdentityRole(adminRegisterViewModel.Role));
                    //}
                    // Assign Role
                    await _userManager.AddToRoleAsync(user, adminRegisterViewModel.Role);
                    return RedirectToAction("Index", "Home");
                }
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("", item.Description);

                }
            }

            return View("Register", adminRegisterViewModel);
        }





        public IActionResult Login()
        {
            return View();

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveLogin(LoginViewModel loginViewModel)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser user = await _userManager.FindByEmailAsync(loginViewModel.Email);
                if (user != null)
                {
                    bool check = await _userManager.CheckPasswordAsync(user, loginViewModel.Password);
                    if (check)
                    {
                        await _signInManager.SignInAsync(user, loginViewModel.RememberMe);
                        return RedirectToAction("Index", "Home");
                    }
   
                }
                ModelState.AddModelError("", "Username Or Password Wrong");
            }
            return View("Login", loginViewModel);
        }




        [Authorize]
        public async Task<IActionResult> SignOut()
        {
            await _signInManager.SignOutAsync();
            return View("Login");

        }

    }

}
