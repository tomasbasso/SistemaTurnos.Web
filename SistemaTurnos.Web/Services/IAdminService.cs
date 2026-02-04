using System.Threading.Tasks;
using SistemaTurnos.Application.DTOs;
using SistemaTurnos.Application.DTOs.Common;

namespace SistemaTurnos.Web.Services
{
    public interface IAdminService
    {
        Task<DashboardStatsDto?> GetDashboardStatsAsync(string? token = null);
        Task<PagedResultDto<AuditLogDto>> GetAuditLogsAsync(int page = 1, int pageSize = 20, string? token = null);
    }

    public class DashboardStatsDto
    {
        public int TurnosHoy { get; set; }
        public int ProfesionalesActivos { get; set; }
        public int TotalPacientes { get; set; }
        public decimal IngresosHoy { get; set; }
    }

    public class AuditLogDto
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int? UsuarioId { get; set; }
        public string Accion { get; set; }
        public string Entidad { get; set; }
        public string? Detalle { get; set; }
        public string? IpAddress { get; set; }
    }
}
