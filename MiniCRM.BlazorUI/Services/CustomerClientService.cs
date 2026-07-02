using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using MiniCRM.Shared.DTOs;

namespace MiniCRM.BlazorUI.Services
{
    public class CustomerClientService : ICustomerClientService
    {
        private readonly HttpClient _httpClient;

        public CustomerClientService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<CustomerDto>> GetAllCustomersAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<IEnumerable<CustomerDto>>("api/customers", JsonOptions.Default);
            return response ?? [];
        }

        public async Task<CustomerDto?> GetCustomerByIdAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<CustomerDto>($"api/customers/{id}", JsonOptions.Default);
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        public async Task<CustomerDto> CreateCustomerAsync(CreateCustomerDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/customers", dto, JsonOptions.Default);
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadFromJsonAsync<CustomerDto>(JsonOptions.Default);
            return content!;
        }

        public async Task<bool> UpdateCustomerAsync(UpdateCustomerDto dto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/customers/{dto.Id}", dto, JsonOptions.Default);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteCustomerAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/customers/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
