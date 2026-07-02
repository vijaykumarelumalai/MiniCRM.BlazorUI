using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using MiniCRM.Shared.DTOs;

namespace MiniCRM.BlazorUI.Services
{
    public class ScheduledTaskClientService : IScheduledTaskClientService
    {
        private readonly HttpClient _httpClient;

        public ScheduledTaskClientService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<ScheduledTaskDto>> GetOverdueTasksAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<IEnumerable<ScheduledTaskDto>>("api/scheduledtasks/overdue", JsonOptions.Default);
            return response ?? [];
        }

        public async Task<IEnumerable<ScheduledTaskDto>> GetUpcomingTasksAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<IEnumerable<ScheduledTaskDto>>("api/scheduledtasks/upcoming", JsonOptions.Default);
            return response ?? [];
        }

        public async Task<int> GetActiveCountAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<int>("api/scheduledtasks/active-count", JsonOptions.Default);
            return response;
        }

        public async Task<ScheduledTaskDto> CreateTaskAsync(CreateScheduledTaskDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/scheduledtasks", dto, JsonOptions.Default);
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadFromJsonAsync<ScheduledTaskDto>(JsonOptions.Default);
            return content!;
        }

        public async Task<bool> CompleteTaskAsync(int id)
        {
            var response = await _httpClient.PutAsync($"api/scheduledtasks/{id}/complete", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/scheduledtasks/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
