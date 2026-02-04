using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaTurnos.Web.Services;
using SistemaTurnos.Application.DTOs;
using System.Threading.Tasks;

namespace SistemaTurnos.Web.Controllers
{
    [Authorize]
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
            // Admin or Profesional or Secretario
                 turnos = await _turnoService.GetAllAsync();
            }
            
            return View(turnos);
        }

        [HttpGet]
        [Authorize(Roles = "Secretario,Administrador")]
        public async Task<IActionResult> Agenda(string view = "week", DateTime? date = null)
        {
            var fecha = date ?? DateTime.Today;
            DateTime inicio, fin;

            switch (view.ToLower())
            {
                case "day":
                    inicio = fecha.Date;
                    fin = fecha.Date.AddDays(1).AddTicks(-1);
                    break;
                case "month":
                    inicio = new DateTime(fecha.Year, fecha.Month, 1);
                    fin = inicio.AddMonths(1).AddTicks(-1);
                    break;
                case "week":
                default:
                    var diff = fecha.DayOfWeek - DayOfWeek.Monday;
                    if (diff < 0) diff += 7;
                    inicio = fecha.AddDays(-1 * diff).Date;
                    fin = inicio.AddDays(7).AddTicks(-1);
                    break;
            }

            var turnos = await _turnoService.GetAgendaGlobalAsync(inicio, fin);
            
            ViewData["CurrentDate"] = fecha;
            ViewData["CurrentView"] = view;
            ViewData["StartDate"] = inicio;
            ViewData["EndDate"] = fin;

            return View(turnos);
        }

        [HttpGet]
        [Authorize(Roles = "Cliente,Secretario,Administrador")] 
        public async Task<IActionResult> SeleccionarProfesional(string? busqueda, int page = 1)
        {
            var result = await _profesionalService.GetPagedAsync(busqueda, page, 10);
            return View(result);
        }

        [HttpGet]
        [Authorize(Roles = "Cliente,Secretario,Administrador")]
        public async Task<IActionResult> Nuevo(int profesionalId)
        {
            var servicios = await _profesionalService.GetServiciosAsync(profesionalId);
            var profesional = await _profesionalService.GetByIdAsync(profesionalId);

            var vm = new Models.TurnoNuevoViewModel
            {
                ProfesionalId = profesionalId,
                Servicios = servicios,
                NombreProfesional = profesional?.Nombre ?? "Profesional",
                FotoUrl = profesional?.FotoUrl,
                Descripcion = profesional?.Descripcion
            };
            return View(vm);
        }

        [HttpPost]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> Reservar(TurnoCreateDto dto)
        {
             await _turnoService.CrearAsync(dto);
             return RedirectToAction(nameof(Listado)); // Redirect to My Appointments
        }

        // SECRETARY ACTIONS
        [HttpGet]
        [Authorize(Roles = "Secretario,Administrador")]
        public async Task<IActionResult> ReservarSecretaria()
        {
            // Similar to SeleccionarProfesional but maybe starting the flow or just the view
            // Actually, we need to Select Professional -> Select Service -> Select Date -> Fill Patient Data.
            // Or we can reuse 'SeleccionarProfesional' view but adding a param to direct to 'NuevoSecretaria' instead of 'Nuevo'.
            // For now, let's create a specific flow.
            // Step 1: Select Professional. 
            // Reuse SeleccionarProfesional but with a flag? or just redirect logic?
            // Let's make ReservarSecretaria render the Professional List first.
            
            // To keep it simple: "ReservarSecretaria" is the form where you ALREADY have a professional selected?
            // No, the user needs to select everything.
            // Let's redirect to SeleccionarProfesional with a query param mode=secretary?
            // Or just use the same view and in the view check role?
            // If Role is Secretary, the link on the card goes to 'NuevoSecretaria'.
            
            // Let's implement 'NuevoSecretaria' which mimics 'Nuevo' but with extra fields.
            return RedirectToAction(nameof(SeleccionarProfesional));
        }

        [HttpGet]
        [Authorize(Roles = "Secretario,Administrador")]
        public async Task<IActionResult> NuevoSecretaria(int profesionalId)
        {
            var servicios = await _profesionalService.GetServiciosAsync(profesionalId);
            var profesional = await _profesionalService.GetByIdAsync(profesionalId);

            // Need a ViewModel that supports the DTO fields or just use the DTO + extra info
            // Let's create a ViewModel on the fly or reuse.
            var vm = new Models.TurnoSecretariaViewModel // Need to create this
            {
                ProfesionalId = profesionalId,
                Servicios = servicios,
                NombreProfesional = profesional?.Nombre ?? "Profesional",
                 // ... other props
            };
            return View(vm);
        }

        [HttpPost]
        [Authorize(Roles = "Secretario,Administrador")]
        public async Task<IActionResult> ConfirmarSecretaria(TurnoCreateBySecretariaDto dto)
        {
             await _turnoService.CrearSecretariaAsync(dto);
             return RedirectToAction(nameof(Agenda));
        }

        [HttpGet]
        public async Task<IActionResult> GetSlots(int profesionalId, int servicioId, DateTime fecha)
        {
            var slots = await _turnoService.GetSlotsDisponiblesAsync(profesionalId, servicioId, fecha);
            return Json(slots);
        }

        [HttpPost]
        public async Task<IActionResult> Cancelar(int id)
        {
            await _turnoService.CancelarAsync(id);
            TempData["SuccessMessage"] = "Turno cancelado correctamente.";
            return RedirectToAction(nameof(Listado));
        }
    }
}
