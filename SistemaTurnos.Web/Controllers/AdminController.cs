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

        public AdminController(IUsuarioService usuarioService, IProfesionalService profesionalService)
        {
            _usuarioService = usuarioService;
            _profesionalService = profesionalService;
        }

        public IActionResult Index()
        {
            return View();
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
    }
}
