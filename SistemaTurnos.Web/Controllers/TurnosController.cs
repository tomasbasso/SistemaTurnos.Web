using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaTurnos.Web.Services;
using SistemaTurnos.Application.DTOs;
using System.Threading.Tasks;

namespace SistemaTurnos.Web.Controllers
{
    [Authorize(Roles = "Cliente")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public class TurnosController : Controller
    {
        private readonly ITurnoService _turnoService;
        private readonly IProfesionalService _profesionalService;

        public TurnosController(ITurnoService turnoService, IProfesionalService profesionalService)
        {
            _turnoService = turnoService;
            _profesionalService = profesionalService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Listado()
        {
            IEnumerable<TurnoDto> turnos;

            if (User.IsInRole("Cliente"))
            {
                 turnos = await _turnoService.GetMisTurnosAsync();
            }
            else
            {
                 // Admin or Profesional
                 turnos = await _turnoService.GetAllAsync();
            }
            
            return View(turnos);
        }

        [HttpGet]
        public async Task<IActionResult> SeleccionarProfesional(string? busqueda, int page = 1)
        {
            var result = await _profesionalService.GetPagedAsync(busqueda, page, 10);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Nuevo(int profesionalId)
        {
            var servicios = await _profesionalService.GetServiciosAsync(profesionalId);
            var profesional = await _profesionalService.GetByIdAsync(profesionalId);

            var vm = new Models.TurnoNuevoViewModel
            {
                ProfesionalId = profesionalId,
                Servicios = servicios,
                NombreProfesional = "Profesional " + profesionalId // Placeholder
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Reservar(TurnoCreateDto dto)
        {
             await _turnoService.CrearAsync(dto);
             return RedirectToAction(nameof(Listado)); // Redirect to My Appointments
        }

        [HttpGet]
        public async Task<IActionResult> GetSlots(int profesionalId, int servicioId, DateTime fecha)
        {
            var slots = await _turnoService.GetSlotsDisponiblesAsync(profesionalId, servicioId, fecha);
            return Json(slots);
        }
    }
}
