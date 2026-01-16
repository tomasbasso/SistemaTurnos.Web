using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaTurnos.Application.DTOs;
using SistemaTurnos.Web.Services;

namespace SistemaTurnos.Web.Controllers
{
    [Authorize(Roles = "Profesional")]
    public class BloqueoController : Controller
    {
        private readonly IBloqueoTiempoService _bloqueoService;

        public BloqueoController(IBloqueoTiempoService bloqueoService)
        {
            _bloqueoService = bloqueoService;
        }

        public async Task<IActionResult> Index()
        {
            if (TryGetProfesionalId(out int profesionalId))
            {
                // Retrieve all future blocks by default, or for the current year
                // For now, let's get a broad range, e.g., until next year
                var desde = DateTime.Today;
                var hasta = DateTime.Today.AddYears(1);
                
                var bloqueos = await _bloqueoService.GetByProfesionalIdAsync(profesionalId, desde, hasta);
                
                // Sort by start date
                return View(bloqueos.OrderBy(b => b.FechaHoraInicio));
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(BloqueoTiempoCreateDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            if (TryGetProfesionalId(out int profesionalId))
            {
                // Basic validation: End > Start
                if (dto.FechaHoraFin <= dto.FechaHoraInicio)
                {
                    ModelState.AddModelError("", "La fecha de fin debe ser posterior a la fecha de inicio.");
                    return View(dto);
                }

                var (result, error) = await _bloqueoService.CreateAsync(profesionalId, dto);
                
                if (result != null)
                {
                    return RedirectToAction("Index");
                }
                
                ModelState.AddModelError("", error ?? "Error desconocido al crear el bloqueo.");
                return View(dto);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _bloqueoService.DeleteAsync(id);
            return RedirectToAction("Index");
        }

        private bool TryGetProfesionalId(out int id)
        {
            var claim = User.FindFirst("ProfesionalId");
            if (claim != null && int.TryParse(claim.Value, out int pid))
            {
                id = pid;
                return true;
            }
            id = 0;
            return false;
        }
    }
}
