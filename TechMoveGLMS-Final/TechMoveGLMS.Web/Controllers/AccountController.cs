using Microsoft.AspNetCore.Mvc;
using TechMoveGLMS.Shared.Models;
using TechMoveGLMS.Web.Services;

namespace TechMoveGLMS.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApiService _api;

        public AccountController(ApiService api)
        {
            _api = api;
        }

        // GET: /Account/Login
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto dto, string? returnUrl = null)
        {
            var auth = await _api.LoginAsync(dto);
            if (auth == null)
            {
                ModelState.AddModelError("", "Invalid username or password.");
                return View(dto);
            }

            // Store JWT in session - used by ApiService on every request
            HttpContext.Session.SetString("JwtToken", auth.Token);
            HttpContext.Session.SetString("Username", auth.Username);

            TempData["Success"] = $"Welcome back, {auth.Username}!";
            return Redirect(returnUrl ?? "/");
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
