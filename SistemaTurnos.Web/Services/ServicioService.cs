using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using SistemaTurnos.Application.DTOs;
using SistemaTurnos.Application.DTOs.Common;

namespace SistemaTurnos.Web.Services
{
    public class ServicioService : IServicioService
    {
        private readonly HttpClient _client;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly JsonSerializerOptions _jsonOptions;

        public ServicioService(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient("TurnosApi");
            _httpContextAccessor = httpContextAccessor;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };
        }

        public async Task<IEnumerable<ServicioDto>> GetAllAsync(string? token = null)
        {
            SetToken(token);
            var response = await _client.GetAsync("api/servicios?pageSize=100"); // Fetch all (up to 100)
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<PagedResultDto<ServicioDto>>(_jsonOptions);
                return result?.Items ?? new List<ServicioDto>();
            }
            return new List<ServicioDto>();
        }

        public async Task<ServicioDto> CrearAsync(ServicioCreateDto dto, string? token = null)
        {
            SetToken(token);
            var response = await _client.PostAsJsonAsync("api/servicios", dto, _jsonOptions);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ServicioDto>(_jsonOptions) 
                   ?? throw new ApplicationException("Error al deserializar respuesta.");
        }

        public async Task ActualizarAsync(int id, ServicioUpdateDto dto, string? token = null)
        {
            SetToken(token);
            var response = await _client.PutAsJsonAsync($"api/servicios/{id}", dto, _jsonOptions);
            response.EnsureSuccessStatusCode();
        }

        public async Task EliminarAsync(int id, string? token = null)
        {
             SetToken(token);
             var response = await _client.DeleteAsync($"api/servicios/{id}");
             response.EnsureSuccessStatusCode();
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
