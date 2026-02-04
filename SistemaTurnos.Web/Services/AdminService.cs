using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using SistemaTurnos.Application.DTOs;
using SistemaTurnos.Application.DTOs.Common;

namespace SistemaTurnos.Web.Services
{
    public class AdminService : IAdminService
    {
        private readonly HttpClient _client;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly JsonSerializerOptions _jsonOptions;

        public AdminService(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient("TurnosApi");
            _httpContextAccessor = httpContextAccessor;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() },
                ReferenceHandler = ReferenceHandler.IgnoreCycles
            };
        }

        public async Task<DashboardStatsDto?> GetDashboardStatsAsync(string? token = null)
        {
            SetToken(token);
            var response = await _client.GetAsync("api/admin/dashboard-stats");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<DashboardStatsDto>(_jsonOptions);
            }
            return null;
        }

        public async Task<PagedResultDto<AuditLogDto>> GetAuditLogsAsync(int page = 1, int pageSize = 20, string? token = null)
        {
            SetToken(token);
            var response = await _client.GetAsync($"api/admin/audit-logs?page={page}&pageSize={pageSize}");
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<PagedResultDto<AuditLogDto>>(_jsonOptions);
                return result ?? new PagedResultDto<AuditLogDto>();
            }
            return new PagedResultDto<AuditLogDto>();
        }

        private void SetToken(string? token)
        {
            if (string.IsNullOrEmpty(token))
            {
                var context = _httpContextAccessor.HttpContext;
                if (context?.User?.Identity?.IsAuthenticated == true)
                {
                    var claim = context.User.FindFirst("AccessToken");
                    if (claim != null) token = claim.Value;
                }
            }

             if(!string.IsNullOrEmpty(token))
                 _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }
}
