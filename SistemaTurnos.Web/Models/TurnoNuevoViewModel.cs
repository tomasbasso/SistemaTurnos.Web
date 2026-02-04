using SistemaTurnos.Application.DTOs;

namespace SistemaTurnos.Web.Models
{
    public class TurnoNuevoViewModel
    {
        public int ProfesionalId { get; set; }
        public string NombreProfesional { get; set; } = string.Empty;
        public string? FotoUrl { get; set; }
        public string? Descripcion { get; set; }
        public IEnumerable<ServicioDto> Servicios { get; set; } = new List<ServicioDto>();
    }
}
