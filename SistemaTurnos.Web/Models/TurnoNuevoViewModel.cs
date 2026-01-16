using SistemaTurnos.Application.DTOs;

namespace SistemaTurnos.Web.Models
{
    public class TurnoNuevoViewModel
    {
        public int ProfesionalId { get; set; }
        public string NombreProfesional { get; set; } = string.Empty;
        public IEnumerable<ServicioDto> Servicios { get; set; } = new List<ServicioDto>();
    }
}
