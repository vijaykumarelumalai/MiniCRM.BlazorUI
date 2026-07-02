using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using MiniCRM.Shared.DTOs;
using MiniCRM.Shared.Enums;

namespace MiniCRM.BlazorUI.Services
{
    public class LeadClientService : ILeadClientService
    {
        private readonly HttpClient _httpClient;

        public LeadClientService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<LeadDto>> GetAllLeadsAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<IEnumerable<LeadDto>>("api/leads", JsonOptions.Default);
            return response ?? [];
        }

        public async Task<LeadDto?> GetLeadByIdAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<LeadDto>($"api/leads/{id}", JsonOptions.Default);
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        public async Task<LeadDto> CreateLeadAsync(CreateLeadDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/leads", dto, JsonOptions.Default);
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadFromJsonAsync<LeadDto>(JsonOptions.Default);
            return content!;
        }

        public async Task<bool> UpdateLeadAsync(UpdateLeadDto dto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/leads/{dto.Id}", dto, JsonOptions.Default);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteLeadAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/leads/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<CustomerDto> ConvertLeadToCustomerAsync(int leadId, CustomerType customerType)
        {
            var response = await _httpClient.PostAsync($"api/leads/{leadId}/convert?customerType={customerType}", null);
            response.EnsureSuccessStatusCode();
            var customer = await response.Content.ReadFromJsonAsync<CustomerDto>(JsonOptions.Default);
            return customer!;
        }
    }
}
