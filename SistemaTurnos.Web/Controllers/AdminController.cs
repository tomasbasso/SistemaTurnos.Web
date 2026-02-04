using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaTurnos.Application.DTOs;
using SistemaTurnos.Web.Services;

namespace SistemaTurnos.Web.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AdminController : Controller
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IProfesionalService _profesionalService;
        private readonly IAdminService _adminService;

        public AdminController(IUsuarioService usuarioService, IProfesionalService profesionalService, IAdminService adminService)
        {
            _usuarioService = usuarioService;
            _profesionalService = profesionalService;
            _adminService = adminService;
        }

        public async Task<IActionResult> Index()
        {
            var stats = await _adminService.GetDashboardStatsAsync();
            return View(stats);
        }

        public async Task<IActionResult> Auditoria(int page = 1)
        {
            var logs = await _adminService.GetAuditLogsAsync(page, 20);
            return View(logs);
        }

        public async Task<IActionResult> Usuarios(string? busqueda, int page = 1)
        {
            var result = await _usuarioService.GetUsuariosAsync(busqueda, page, 10);
            return View(result);
        }

        [HttpPost]
        public async Task<IActionResult> Promover(int personaId, string matricula)
        {
            try
            {
                var dto = new ProfesionalCreateDto
                {
                    PersonaId = personaId,
                    Matricula = matricula
                };

                await _profesionalService.CrearAsync(dto);
                TempData["Success"] = "Usuario promovido a Profesional correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al promover usuario: " + ex.Message;
            }

            return RedirectToAction("Usuarios");
        }

        [HttpPost]
        public async Task<IActionResult> PromoverASecretario(int personaId)
        {
            try
            {
                var dto = new PersonaUpdateDto
                {
                    Rol = SistemaTurnos.Domain.Enums.Rol.Secretario
                };

                await _usuarioService.UpdateAsync(personaId, dto);
                TempData["Success"] = "Usuario promovido a Secretario correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al promover usuario: " + ex.Message;
            }

            return RedirectToAction("Usuarios");
        }

        [HttpPost]
        public async Task<IActionResult> DesactivarProfesional(int profesionalId)
        {
            try
            {
                await _profesionalService.EliminarAsync(profesionalId);
                TempData["Success"] = "Profesional desactivado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
            }
            return RedirectToAction("Usuarios");
        }

        [HttpPost]
        public async Task<IActionResult> ReactivarProfesional(int profesionalId)
        {
            try
            {
                await _profesionalService.ReactivarAsync(profesionalId);
                TempData["Success"] = "Profesional reactivado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
            }
            return RedirectToAction("Usuarios");
        }
    }
}
