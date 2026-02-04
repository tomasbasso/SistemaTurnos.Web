using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaTurnos.Application.DTOs;
using SistemaTurnos.Web.Services;
using System.Threading.Tasks;

namespace SistemaTurnos.Web.Controllers
{
    [Authorize(Roles = "Profesional")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public class ProfesionalController : Controller
    {
        private readonly ITurnoService _turnoService;
        private readonly IProfesionalService _profesionalService;
        private readonly IHorarioService _horarioService;
        private readonly IServicioService _servicioService;
        private readonly IHistorialService _historialService;
        private readonly IPersonaService _personaService;

        public ProfesionalController(ITurnoService turnoService, IProfesionalService profesionalService, IHorarioService horarioService, IServicioService servicioService, IHistorialService historialService, IPersonaService personaService)
        {
            _turnoService = turnoService;
            _profesionalService = profesionalService;
            _horarioService = horarioService;
            _servicioService = servicioService;
            _historialService = historialService;
            _personaService = personaService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Agenda(DateTime? fecha)
        {
             if (TryGetProfesionalId(out int profesionalId))
             {
                 var f = fecha ?? DateTime.Today;
                 var turnos = await _turnoService.ObtenerAgendaProfesionalAsync(profesionalId, f, f.AddDays(1));
                 ViewData["Fecha"] = f;
                 return View(turnos);
             }
             return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> CancelarTurno(int id)
        {
            await _turnoService.CancelarAsync(id);
            // Get the date of the cancelled turn to redirect back to same day, 
            // but for simplicity redirecting to today or general agenda is fine.
            // Ideally we'd fetch the turn first to know its date.
            return RedirectToAction("Agenda");
        }

        public async Task<IActionResult> Horarios()
        {
             if (TryGetProfesionalId(out int profesionalId))
             {
                 var horarios = await _horarioService.GetByProfesionalIdAsync(profesionalId);
                 return View(horarios);
             }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> GuardarHorario(HorarioTrabajoCreateDto dto, DateTime? FechaInicio, DateTime? FechaFin)
        {
             if (TryGetProfesionalId(out int profesionalId))
             {
                 if (FechaInicio.HasValue && FechaFin.HasValue)
                 {
                     if (FechaInicio > FechaFin)
                     {
                         TempData["Error"] = "La fecha de inicio debe ser menor o igual a la fecha de fin.";
                         return RedirectToAction("Horarios");
                     }

                     var current = FechaInicio.Value;
                     while (current <= FechaFin.Value)
                     {
                         dto.Fecha = current;
                         // Logic implies DayOfWeek inside service will be ignored/overwritten by Fecha, but let's be safe
                         dto.DiaSemana = current.DayOfWeek; 
                         
                         var (result, error) = await _horarioService.CreateAsync(profesionalId, dto);
                         if (result == null)
                         {
                             TempData["Error"] = $"Error al guardar horario para el {current:dd/MM}: {error}";
                             return RedirectToAction("Horarios");
                         }
                         
                         current = current.AddDays(1);
                     }
                     TempData["Success"] = "Horarios guardados correctamente.";
                 }
                 else
                 {
                     // Recurring
                     dto.Fecha = null;
                     var (result, error) = await _horarioService.CreateAsync(profesionalId, dto);
                     if (result == null)
                     {
                         TempData["Error"] = error ?? "Error desconocido al guardar el horario.";
                     }
                 }
             }
             return RedirectToAction("Horarios");
        }
        
        [HttpPost]
        public async Task<IActionResult> EliminarHorario(int id)
        {
            await _horarioService.DeleteAsync(id);
            return RedirectToAction("Horarios");
        }

        public async Task<IActionResult> Servicios()
        {
             if (TryGetProfesionalId(out int profesionalId))
             {
                 var serviciosAsignados = await _profesionalService.GetServiciosAsync(profesionalId);
                 var todosServicios = await _servicioService.GetAllAsync();
                 
                 // Filter out already assigned services
                 var assignedIds = serviciosAsignados.Select(s => s.Id).ToHashSet();
                 var disponibles = todosServicios.Where(s => !assignedIds.Contains(s.Id)).ToList();
                 
                 ViewData["Disponibles"] = disponibles;
                 return View(serviciosAsignados);
             }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> AsignarServicio(int servicioId)
        {
             if (TryGetProfesionalId(out int profesionalId))
             {
                 await _profesionalService.AsignarServicioAsync(profesionalId, servicioId);
             }
             return RedirectToAction("Servicios");
        }

        [HttpPost]
        public async Task<IActionResult> RemoverServicio(int servicioId)
        {
             if (TryGetProfesionalId(out int profesionalId))
             {
                 await _profesionalService.RemoverServicioAsync(profesionalId, servicioId);
             }
             return RedirectToAction("Servicios");
        }

        [HttpGet]
        public async Task<IActionResult> FinalizarTurno(int id)
        {
            // Fetch turn details to show Patient Name and Service
            var turno = await _turnoService.GetByIdAsync(id);
            if (turno == null) return NotFound();

            // Verify ownership or existence (basic check)
            if (TryGetProfesionalId(out int profesionalId))
            {
                if (turno.ProfesionalId != profesionalId)
                {
                    return Forbid();
                }
            }

            ViewData["Turno"] = turno;
            var model = new NotaClinicaCreateDto { TurnoId = id };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> GuardarNota(NotaClinicaCreateDto dto)
        {
            if (dto.TurnoId == 0) return BadRequest("ID de turno inválido");

            // 1. Save the note
            try
            {
                await _historialService.CrearNotaAsync(dto);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al guardar la nota: " + ex.Message;
                // Redirect back to FinalizarTurno to retry? Or Agenda?
                // Let's redirect to FinalizarTurno
                return RedirectToAction("FinalizarTurno", new { id = dto.TurnoId });
            }

            // 2. Mark turn as Finished
            await _turnoService.FinalizarAsync(dto.TurnoId);

            return RedirectToAction("Agenda");
        }

        [HttpGet]
        public async Task<IActionResult> Pacientes()
        {
            if (TryGetProfesionalId(out int profesionalId))
            {
                IEnumerable<PersonaDto> pacientes;
                try
                {
                    pacientes = await _personaService.GetPacientesByProfesionalAsync(profesionalId);
                }
                catch (Exception ex)
                {
                    TempData["Error"] = ex.Message;
                    pacientes = new List<PersonaDto>();
                }
                
                return View(pacientes);
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> HistoriaClinica(int id)
        {
             // id = PersonaId
             var paciente = await _personaService.GetByIdAsync(id);
             if (paciente == null) return NotFound();

             IEnumerable<NotaClinicaDto> notas;
             try
             {
                 notas = await _historialService.GetByPersonaIdAsync(id);
             }
             catch(Exception ex)
             {
                 TempData["Error"] = ex.Message;
                 notas = new List<NotaClinicaDto>();
             }
             
             ViewData["Paciente"] = paciente;
             return View(notas);
        }

        // ... existing methods ...

        [HttpGet]
        public IActionResult Calendario()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetEventosCalendario(string start, string end)
        {
            if (!TryGetProfesionalId(out int profesionalId))
            {
                return Unauthorized();
            }

            // FullCalendar sends ISO8601 strings
            if (!DateTime.TryParse(start, out DateTime startDate)) startDate = DateTime.Today;
            if (!DateTime.TryParse(end, out DateTime endDate)) endDate = DateTime.Today.AddDays(30);

            var turnos = await _turnoService.ObtenerAgendaProfesionalAsync(profesionalId, startDate, endDate);

            var eventos = turnos.Select(t => new
            {
                id = t.TurnoId,
                title = $"{t.PersonaNombre} - {t.ServicioNombre}",
                start = t.FechaHoraInicio.ToString("yyyy-MM-ddTHH:mm:ss"), // ISO format
                end = t.FechaHoraFin.ToString("yyyy-MM-ddTHH:mm:ss"),
                color = GetColorEstado(t.Estado),
                extendedProps = new { 
                    estado = t.Estado,
                    paciente = t.PersonaNombre,
                    servicio = t.ServicioNombre
                }
            });

            return Json(eventos);
        }

        private string GetColorEstado(string estado)
        {
            return estado switch
            {
                "Activo" => "#10b981", // Green
                "Cancelado" => "#ef4444", // Red
                "Finalizado" => "#6b7280", // Gray
                _ => "#3b82f6" // Blue default
            };
        }

        // ... existing methods ...

        // ============================
        // PERFIL
        // ============================
        [HttpGet]
        public async Task<IActionResult> Perfil()
        {
            if (TryGetProfesionalId(out int profesionalId))
            {
                var profesional = await _profesionalService.GetByIdAsync(profesionalId);
                if (profesional == null) return NotFound();
                return View(profesional);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> GuardarPerfil(ProfesionalPerfilUpdateDto dto)
        {
            if (TryGetProfesionalId(out int profesionalId))
            {
                await _profesionalService.ActualizarPerfilAsync(profesionalId, dto);
                TempData["Success"] = "Perfil actualizado correctamente.";
                return RedirectToAction("Perfil");
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> SubirFoto(IFormFile archivo)
        {
            if (TryGetProfesionalId(out int profesionalId))
            {
                if (archivo != null && archivo.Length > 0)
                {
                    // Validation 1: Size (Max 5MB)
                    if (archivo.Length > 5 * 1024 * 1024)
                    {
                        TempData["Error"] = "El archivo es demasiado grande. Máximo 5MB.";
                        return RedirectToAction("Perfil");
                    }

                    // Validation 2: Extension
                    var ext = Path.GetExtension(archivo.FileName).ToLower();
                    if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                    {
                        TempData["Error"] = "Formato no válido. Solo JPG o PNG.";
                        return RedirectToAction("Perfil");
                    }

                    try
                    {
                        await _profesionalService.SubirFotoAsync(profesionalId, archivo);
                        TempData["Success"] = "Foto actualizada.";
                    }
                    catch (Exception ex)
                    {
                        TempData["Error"] = "Error al subir foto: " + ex.Message;
                    }
                }
            }
            return RedirectToAction("Perfil");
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
