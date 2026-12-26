using Microsoft.AspNetCore.Mvc;
using TASK_5.Services;
using TASK_5.DTO_s.ACCOUNT_DTO;
using TASK_5.Exceptions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace TASK_5.Controllers
{
    
    public class AccountController : Controller
    {
        private readonly AccountService _service;
        public AccountController(AccountService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Register(RegisterDto newUser)
        {
            if (!ModelState.IsValid)
            {
                return View(newUser); 
            }
            try
            {
                await _service.RegisterAsync(newUser);
            }
            catch (EmailAlreadyExistsException ex)
            {
                ModelState.AddModelError("Email", ex.Message);
                return View(newUser);
            }
            TempData["Success"] =
                "Registration successful! Please check your email.";
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var user = await _service.LoginAsync(dto);

            if (user == null)
            {
                ModelState.AddModelError("",
                    "Invalid email, password or blocked account.");

                return View(dto);
            }

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Name),
        new Claim(ClaimTypes.Email, user.Email)
    };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return RedirectToAction("Index", "Users");
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmEmail(string token)
        {
            bool result = await _service.ConfirmEmailAsync(token);

            if (result)
            {
                TempData["Success"] = "Email confirmed successfully!";
            }
            else
            {
                TempData["Error"] = "Invalid or expired confirmation link.";
            }

            return RedirectToAction("Login");
        }

    }
}
// Account: POST Register() ; POST Login() ; POST LogOut() ; GET EmailVerify(); GET Register(); GET Login();
// User : POST Block() ; POST Unblock() ; DELETE Delete() ; DELETE DeleteUnverified() ; GET Users ();