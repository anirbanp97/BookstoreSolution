using Bookstore.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Bookstore.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IApiClientService _api;

        public AccountController(IApiClientService api)
        {
            _api = api;
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        //public async Task<IActionResult> Register(string username, string email, string password)
        //{
        //    if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        //    {
        //        ModelState.AddModelError("", "All fields are required.");
        //        return View();
        //    }

        //    var req = new RegisterRequest
        //    {
        //        Username = username.Trim(),
        //        Email = email.Trim(),
        //        Password = password,
        //        Role = "Customer"
        //    };

        //    //var newId = await _api.RegisterAsync(req);
        //    //if (newId == null)
        //    //{
        //    //    ModelState.AddModelError("", "Registration failed. Email may already be used.");
        //    //    return View();
        //    //}

        //    // Auto-login after registration (optional)
        //    //var loginRes = await _api.LoginAsync(new LoginRequest { Email = email, Password = password });
        //    //if (loginRes != null)
        //    //{
        //    //    await SignInUserAsync(loginRes);
        //    //    return RedirectToAction("Index", "Home");
        //    //}

        //    //// fallback
        //    //return RedirectToAction("Login");
        //}

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password, string? returnUrl = null)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Email and password are required.");
                return View();
            }

            //var res = await _api.LoginAsync(new LoginRequest { Email = email.Trim(), Password = password });
            //if (res == null)
            //{
            //    ModelState.AddModelError("", "Invalid credentials.");
            //    return View();
            //}

            //await SignInUserAsync(res);

            //if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            //    return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        private async Task SignInUserAsync(UserInfo user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Username ?? user.Email ?? "User"),
                new Claim(ClaimTypes.Email, user.Email ?? ""),
            };

            if (!string.IsNullOrEmpty(user.Role))
            {
                claims.Add(new Claim(ClaimTypes.Role, user.Role));
            }

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        }

        // Optional access denied page
        [HttpGet]
        public IActionResult AccessDenied() => View();
    }
}
