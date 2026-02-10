using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using personalFinanceManager.Managers;
using personalFinanceManager.Models;
using System.Security.Claims;
using System.Threading.Tasks;

namespace personalFinanceManager.Controllers
{
    public class AccountController(UserManager _userManager) : Controller
    {
        [AllowAnonymous]
        public IActionResult Login()
        {
            var viewModel = new LoginVM();
            return View(viewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginVM viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var found = _userManager.Login(viewModel);

            if (found.UserId == 0) 
            { 
                ViewBag.message = "Invalid email or password.";
                return View();
            }
            else
            {
                List<Claim> claims = new List<Claim>()
                {
                    new Claim(ClaimTypes.NameIdentifier, found.UserId.ToString()),
                    new Claim(ClaimTypes.Name, found.Username)
                };
                ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync
                    (
                    CookieAuthenticationDefaults.AuthenticationScheme, 
                    new ClaimsPrincipal(claimsIdentity),
                    new AuthenticationProperties() {AllowRefresh = true}
                    );

                return RedirectToAction("Index", "Home");
            }
        }

        public IActionResult Register()
        {
            var viewModel = new UserVM();
            return View();
        }

        [HttpPost]
        public IActionResult Register(UserVM viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            try 
            {
                var response = _userManager.Register(viewModel);

                if (response!=0)
                {
                    ViewBag.message = "Registration successful. Please log in.";
                    ViewBag.Class = "alert-success";
                }
                else
                {
                    ViewBag.message = "Registration failed. Please try again.";
                    ViewBag.Class = "alert-danger";
                }
            }
            catch (Exception ex)
            {
                ViewBag.message = $"An error occurred: {ex.Message}";
                ViewBag.Class = "alert-danger";
            }

            return View();
        }
    }
}
