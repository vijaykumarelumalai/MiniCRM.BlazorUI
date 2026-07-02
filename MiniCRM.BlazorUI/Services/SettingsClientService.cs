using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using MiniCRM.Shared.DTOs;

namespace MiniCRM.BlazorUI.Services
{
    public class SettingsClientService : ISettingsClientService
    {
        private readonly HttpClient _httpClient;

        public SettingsClientService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<SettingsDto> GetSettingsAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<SettingsDto>("api/settings", JsonOptions.Default);
            return response!;
        }

        public async Task<bool> UpdateSettingsAsync(SettingsDto dto)
        {
            var response = await _httpClient.PutAsJsonAsync("api/settings", dto, JsonOptions.Default);
            return response.IsSuccessStatusCode;
        }
    }
}
