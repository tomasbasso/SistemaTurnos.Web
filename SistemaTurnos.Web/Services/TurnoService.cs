using System.Text.Json;
using System.Text.Json.Serialization;
using System.Net.Http.Headers;
using SistemaTurnos.Application.DTOs;
using SistemaTurnos.Web.DTOs;

namespace SistemaTurnos.Web.Services
{
    public class TurnoService : ITurnoService
    {
        private readonly HttpClient _client;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly JsonSerializerOptions _jsonOptions;

        public TurnoService(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient("TurnosApi");
            _httpContextAccessor = httpContextAccessor;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };
        }

        public async Task<IEnumerable<TurnoDto>> GetAllAsync(string? token = null)
        {
            SetToken(token);
            var response = await _client.GetAsync("api/turnos/todos");
            
            if (response.IsSuccessStatusCode)
            {
                 var result = await response.Content.ReadFromJsonAsync<IEnumerable<TurnoDto>>(_jsonOptions);
                 return result ?? new List<TurnoDto>();
            }
            return new List<TurnoDto>();
        }

        public async Task<IEnumerable<TurnoDto>> GetAgendaGlobalAsync(DateTime? desde, DateTime? hasta, string? token = null)
        {
            SetToken(token);
            var query = "api/turnos/agenda-global";
            var queryParams = new List<string>();
            if (desde.HasValue) queryParams.Add($"desde={desde.Value:yyyy-MM-dd}");
            if (hasta.HasValue) queryParams.Add($"hasta={hasta.Value:yyyy-MM-dd}");
            if (queryParams.Any()) query += "?" + string.Join("&", queryParams);

            var response = await _client.GetAsync(query);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<IEnumerable<TurnoDto>>(_jsonOptions);
                return result ?? new List<TurnoDto>();
            }
            return new List<TurnoDto>();
        }

        public async Task<IEnumerable<TurnoDto>> GetMisTurnosAsync(string? token = null)
        {
            SetToken(token);
            var response = await _client.GetAsync("api/turnos/mis-turnos");

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<IEnumerable<TurnoDto>>(_jsonOptions);
                return result ?? new List<TurnoDto>();
            }
            return new List<TurnoDto>();
        }

        public async Task<TurnoDto?> GetByIdAsync(int id, string? token = null)
        {
            SetToken(token);
            var response = await _client.GetAsync($"api/turnos/{id}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<TurnoDto>(_jsonOptions);
            }
            return null;
        }

        public async Task<TurnoDto?> CrearAsync(TurnoCreateDto dto, string? token = null)
        {
            SetToken(token);
            var response = await _client.PostAsJsonAsync("api/turnos", dto);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<TurnoDto>(_jsonOptions);
            }
            // Handle error?
            return null;
        }

        public async Task<TurnoDto?> CrearSecretariaAsync(TurnoCreateBySecretariaDto dto, string? token = null)
        {
            SetToken(token);
            var response = await _client.PostAsJsonAsync("api/turnos/secretaria", dto);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<TurnoDto>(_jsonOptions);
            }
            return null;
        }

        public async Task<IEnumerable<SlotDto>> GetSlotsDisponiblesAsync(int profesionalId, int servicioId, DateTime fecha, string? token = null)
        {
            SetToken(token);
            var response = await _client.GetAsync($"api/turnos/slots-disponibles?profesionalId={profesionalId}&servicioId={servicioId}&fecha={fecha:yyyy-MM-dd}");
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<IEnumerable<SlotDto>>(_jsonOptions);
                return result ?? new List<SlotDto>();
            }
            return new List<SlotDto>();
        }

        public async Task CancelarAsync(int id, string? token = null)
        {
            SetToken(token);
            await _client.PutAsync($"api/turnos/{id}/cancelar", null);
        }

        public async Task FinalizarAsync(int id, string? token = null)
        {
            SetToken(token);
            await _client.PutAsync($"api/turnos/{id}/finalizar", null);
        }

        public async Task<IEnumerable<SistemaTurnos.Web.DTOs.AgendaTurnoDto>> ObtenerAgendaProfesionalAsync(int profesionalId, DateTime? desde, DateTime? hasta, string? token = null)
        {
            SetToken(token);
            var query = $"api/turnos/profesionales/{profesionalId}/agenda";
            var queryParams = new List<string>();
            if (desde.HasValue) queryParams.Add($"desde={desde.Value:yyyy-MM-dd}");
            if (hasta.HasValue) queryParams.Add($"hasta={hasta.Value:yyyy-MM-dd}");
            
            if (queryParams.Any()) query += "?" + string.Join("&", queryParams);

            var response = await _client.GetAsync(query);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<IEnumerable<SistemaTurnos.Web.DTOs.AgendaTurnoDto>>(_jsonOptions);
                return result ?? new List<SistemaTurnos.Web.DTOs.AgendaTurnoDto>();
            }
            return new List<SistemaTurnos.Web.DTOs.AgendaTurnoDto>();
        }

        private void SetToken(string? token)
        {
            if (string.IsNullOrEmpty(token))
            {
                // Try to get from Context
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
