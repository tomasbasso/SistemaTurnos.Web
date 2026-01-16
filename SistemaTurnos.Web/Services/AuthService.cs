using System.Text.Json;
using System.Text.Json.Serialization;
using SistemaTurnos.Application.DTOs;

namespace SistemaTurnos.Web.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _client;
        private readonly JsonSerializerOptions _jsonOptions;

        public AuthService(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("TurnosApi");
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            var response = await _client.PostAsJsonAsync("api/auth/login", dto);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<AuthResponseDto>(_jsonOptions);
            }
            return null;
        }

        public async Task<bool> RegisterAsync(PersonaCreateDto dto)
        {
            // Registering a client
            var response = await _client.PostAsJsonAsync("api/personas", dto);
            return response.IsSuccessStatusCode;
        }
    }
}
