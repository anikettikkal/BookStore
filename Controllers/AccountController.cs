using BookStore.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace BookStore.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
    LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.Username == "admin"
                &&
                model.Password == "admin123")
            {
                var claims = new List<Claim>
                { new Claim(ClaimTypes.Name, model.Username) };


                var identity =
                    new ClaimsIdentity(
                        claims,
                        CookieAuthenticationDefaults
                            .AuthenticationScheme);

                var principal =
                    new ClaimsPrincipal(identity);

                await HttpContext
                    .SignInAsync(
                        CookieAuthenticationDefaults
                            .AuthenticationScheme,
                        principal);

                return RedirectToAction(
                    "Index",
                    "Books");
            }

            ModelState.AddModelError(
                "",
                "Invalid username or password");

            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults
                    .AuthenticationScheme);

            return RedirectToAction(
                "Login");
        }
        [HttpGet]
        public IActionResult ChangePin()
        {
            return View();
        }

        [HttpPost]  
        public IActionResult ChangePin(string AccountNumber, string Pin)
        {
            TempData["Message"] = $"AccountNumber: {AccountNumber}, Pin Changed to: {Pin}";
            return RedirectToAction("PinChangeSuccess");
        }

        public IActionResult PinChangeSuccess()
        {
            return View();
        }

    }

}
