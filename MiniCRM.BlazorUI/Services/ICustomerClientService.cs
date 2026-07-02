using System.Collections.Generic;
using System.Threading.Tasks;
using MiniCRM.Shared.DTOs;

namespace MiniCRM.BlazorUI.Services
{
    public interface ICustomerClientService
    {
        Task<IEnumerable<CustomerDto>> GetAllCustomersAsync();
        Task<CustomerDto?> GetCustomerByIdAsync(int id);
        Task<CustomerDto> CreateCustomerAsync(CreateCustomerDto dto);
        Task<bool> UpdateCustomerAsync(UpdateCustomerDto dto);
        Task<bool> DeleteCustomerAsync(int id);
    }
}
