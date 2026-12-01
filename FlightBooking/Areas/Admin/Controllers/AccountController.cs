using System.Security.Claims;
using FlightBooking.Areas.Admin.Models;
using FlightBooking.Settings;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace FlightBooking.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AllowAnonymous]
    public class AccountController : Controller
    {
        public const string AdminUser = "admin";

        private readonly AdminAuthSettings _settings;
        private readonly IPasswordHasher<string> _hasher;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            IOptions<AdminAuthSettings> settings,
            IPasswordHasher<string> hasher,
            ILogger<AccountController> logger)
        {
            _settings = settings.Value;
            _hasher = hasher;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToLocal(returnUrl);

            ViewBag.NotConfigured = string.IsNullOrWhiteSpace(_settings.PasswordHash);
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            ViewBag.NotConfigured = string.IsNullOrWhiteSpace(_settings.PasswordHash);
            if (!ModelState.IsValid)
                return View(model);

            if (!IsValid(model.Username, model.Password))
            {
                _logger.LogWarning("Başarısız admin girişi. Kullanıcı: {Username}, IP: {Ip}",
                    model.Username, HttpContext.Connection.RemoteIpAddress);
                ModelState.AddModelError(string.Empty, "Kullanıcı adı veya şifre hatalı.");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, _settings.Username),
                new(ClaimTypes.Role, AdminUser)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));

            _logger.LogInformation("Admin girişi yapıldı: {Username}", _settings.Username);
            return RedirectToLocal(model.ReturnUrl);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        private bool IsValid(string username, string password)
        {
            // Hash tanımlı değilse giriş tamamen kapalıdır (varsayılan şifre yok)
            if (string.IsNullOrWhiteSpace(_settings.PasswordHash))
                return false;

            // Kullanıcı adı yanlış olsa bile hash doğrulaması yapılır; böylece
            // yanıt süresinden kullanıcı adının doğru olup olmadığı anlaşılamaz.
            var userOk = string.Equals(username, _settings.Username, StringComparison.Ordinal);
            var result = _hasher.VerifyHashedPassword(AdminUser, _settings.PasswordHash, password);
            return userOk && result != PasswordVerificationResult.Failed;
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            // Açık yönlendirme (open redirect) açığını önlemek için sadece site içi adresler
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);
            return RedirectToAction("FlightList", "Flights", new { area = "Admin" });
        }
    }
}
