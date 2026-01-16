using System.Text.Json;
using System.Text.Json.Serialization;
using System.Net.Http.Headers;
using SistemaTurnos.Application.DTOs;

namespace SistemaTurnos.Web.Services
{
    public class BloqueoTiempoService : IBloqueoTiempoService
    {
        private readonly HttpClient _client;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly JsonSerializerOptions _jsonOptions;

        public BloqueoTiempoService(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient("TurnosApi");
            _httpContextAccessor = httpContextAccessor;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };
        }

        public async Task<IEnumerable<BloqueoTiempoDto>> GetByProfesionalIdAsync(int profesionalId, DateTime? desde = null, DateTime? hasta = null, string? token = null)
        {
            SetToken(token);
            
            var query = $"api/profesionales/{profesionalId}/bloqueos";
            var parameters = new List<string>();

            if (desde.HasValue) parameters.Add($"desde={desde.Value:yyyy-MM-dd}");
            if (hasta.HasValue) parameters.Add($"hasta={hasta.Value:yyyy-MM-dd}");

            if (parameters.Any())
            {
                query += "?" + string.Join("&", parameters);
            }

            var response = await _client.GetAsync(query);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<IEnumerable<BloqueoTiempoDto>>(_jsonOptions);
                return result ?? new List<BloqueoTiempoDto>();
            }
            return new List<BloqueoTiempoDto>();
        }

        public async Task<(BloqueoTiempoDto? Result, string? Error)> CreateAsync(int profesionalId, BloqueoTiempoCreateDto dto, string? token = null)
        {
            SetToken(token);
            var response = await _client.PostAsJsonAsync($"api/profesionales/{profesionalId}/bloqueos", dto, _jsonOptions);
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<BloqueoTiempoDto>(_jsonOptions);
                return (result, null);
            }
            else
            {
                var content = await response.Content.ReadAsStringAsync();
                return (null, $"Error {response.StatusCode}: {content}");
            }
        }

        public async Task DeleteAsync(int id, string? token = null)
        {
             SetToken(token);
             await _client.DeleteAsync($"api/bloqueos/{id}");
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
