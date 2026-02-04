using System.Collections.Generic;
using SistemaTurnos.Application.DTOs;

namespace SistemaTurnos.Web.Models
{
    public class TurnoSecretariaViewModel
    {
        public int ProfesionalId { get; set; }
        public string NombreProfesional { get; set; } = null!;
        public string? FotoUrl { get; set; }
        public string? Especialidad { get; set; }
        public IEnumerable<ServicioDto> Servicios { get; set; } = new List<ServicioDto>();

        // Form Fields
        public int ServicioId { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }
        
        public string PacienteDni { get; set; } = null!;
        public string? PacienteNombre { get; set; }
        public string? PacienteObraSocial { get; set; }
        public string? MotivoConsulta { get; set; }
    }
}
