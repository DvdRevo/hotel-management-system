using Microsoft.AspNetCore.Mvc;
using HotelMVC.Models;
using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

namespace HotelMVC.Controllers
{
    [AllowAnonymous]
    public class LoginController : Controller
    {
        private readonly HttpClient _httpClient;

        public LoginController(IHttpClientFactory httpClientFactory)
        {
            // Base address comes from appsettings.json -> ApiSettings:BaseUrl
            _httpClient = httpClientFactory.CreateClient("HotelApi");
        }

        // =========================================
        // FORMULARIO LOGIN
        // =========================================

        public IActionResult Index()
        {
            return View();
        }

        // =========================================
        // VALIDAR LOGIN
        // =========================================

        [HttpPost]
        public async Task<IActionResult> Index
        (
            Login login
        )
        {
            var response =
                await _httpClient.PostAsJsonAsync
                (
                    "api/Login",
                    login
                );

            if (response.IsSuccessStatusCode)
            {
                // Sign the user in with an authentication cookie
                var identity = new ClaimsIdentity(
                    new[] { new Claim(ClaimTypes.Name, login.Usuario) },
                    CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(identity));

                return RedirectToAction
                (
                    "Index",
                    "Home"
                );
            }

            ViewBag.Error =
                "Usuario o contraseña incorrectos";

            return View(login);
        }

        // =========================================
        // CERRAR SESION
        // =========================================

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Index");
        }
    }
}