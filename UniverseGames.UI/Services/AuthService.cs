using System.Text;
using System.Text.Json;
using UniverseGames.UI.Models;

namespace UniverseGames.UI.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService()
        {
            _httpClient = new HttpClient();
            // Verifique se a porta da sua API é realmente 5001
            _httpClient.BaseAddress = new Uri("https://localhost:5001/api/");
        }

        public async Task<bool> LoginAsync(LoginModel login)
        {
            var json = JsonSerializer.Serialize(login);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("auth/login", content);

            if (!response.IsSuccessStatusCode)
                return false;

            var result = await response.Content.ReadAsStringAsync();

            // Usando JsonDocument para evitar erros com 'dynamic' e nulidade
            using (JsonDocument doc = JsonDocument.Parse(result))
            {
                if (doc.RootElement.TryGetProperty("token", out JsonElement tokenElement))
                {
                    ApiService.Token = tokenElement.GetString() ?? string.Empty;
                    return true;
                }
            }

            return false;
        }
    }
}