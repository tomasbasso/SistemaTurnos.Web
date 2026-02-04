using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using SistemaTurnos.Application.DTOs;
using SistemaTurnos.Domain.Enums;
using SistemaTurnos.Web.Services;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SistemaTurnos.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var result = await _authService.LoginAsync(dto);

            if (result != null && !string.IsNullOrEmpty(result.Token))
            {
                // Create Claims
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, dto.Email),
                    new Claim(ClaimTypes.NameIdentifier, result.User.Id.ToString()), // UserId
                    new Claim(ClaimTypes.Role, result.User.Rol.ToString()), 
                    new Claim("AccessToken", result.Token)
                };

                if (result.ProfesionalId.HasValue)
                {
                    claims.Add(new Claim("ProfesionalId", result.ProfesionalId.Value.ToString()));
                }

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                // Set Welcome Message
                TempData["WelcomeUser"] = result.User.Nombre;
                TempData["UserRole"] = result.User.Rol.ToString();

                if (result.User.Rol == SistemaTurnos.Domain.Enums.Rol.Profesional)
                {
                    return RedirectToAction("Index", "Profesional");
                }
                if (result.User.Rol == SistemaTurnos.Domain.Enums.Rol.Administrador)
                {
                    return RedirectToAction("Index", "Admin");
                }
                return RedirectToAction("Index", "Turnos");
            }


            ModelState.AddModelError(string.Empty, "Login inválido.");
            return View(dto);
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(PersonaCreateDto dto)
        {
            // Force role to Client (Enum)
            dto.Rol = Rol.Cliente;

            if (!ModelState.IsValid) return View(dto);

            var success = await _authService.RegisterAsync(dto);

            if (success)
            {
                return RedirectToAction("Login");
            }

            ModelState.AddModelError(string.Empty, "Error al registrar.");
            return View(dto);
        }

        [HttpGet]
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}
