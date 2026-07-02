using System.Collections.Generic;
using System.Threading.Tasks;
using MiniCRM.Shared.DTOs;
using MiniCRM.Shared.Enums;

namespace MiniCRM.Application.Services
{
    public interface ILeadService
    {
        Task<IEnumerable<LeadDto>> GetAllLeadsAsync();
        Task<LeadDto?> GetLeadByIdAsync(int id);
        Task<LeadDto> CreateLeadAsync(CreateLeadDto dto);
        Task<bool> UpdateLeadAsync(UpdateLeadDto dto);
        Task<bool> DeleteLeadAsync(int id);
        Task<CustomerDto> ConvertLeadToCustomerAsync(int leadId, CustomerType customerType);
    }
}
