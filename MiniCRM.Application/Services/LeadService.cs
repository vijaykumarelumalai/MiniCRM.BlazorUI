using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MiniCRM.Application.Mappings;
using MiniCRM.Application.Repositories;
using MiniCRM.Domain.Entities;
using MiniCRM.Shared.DTOs;
using MiniCRM.Shared.Enums;

namespace MiniCRM.Application.Services
{
    public class LeadService : ILeadService
    {
        private readonly IUnitOfWork _unitOfWork;

        public LeadService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<LeadDto>> GetAllLeadsAsync()
        {
            var leads = await _unitOfWork.Leads.GetAllAsync();
            return leads.Select(l => l.ToDto());
        }

        public async Task<LeadDto?> GetLeadByIdAsync(int id)
        {
            var lead = await _unitOfWork.Leads.GetByIdAsync(id);
            return lead?.ToDto();
        }

        public async Task<LeadDto> CreateLeadAsync(CreateLeadDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var leadNumber = await _unitOfWork.Leads.GetNextLeadNumberAsync();
            var lead = dto.ToEntity(leadNumber);
            
            await _unitOfWork.Leads.AddAsync(lead);
            await _unitOfWork.CompleteAsync();

            return lead.ToDto();
        }

        public async Task<bool> UpdateLeadAsync(UpdateLeadDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var lead = await _unitOfWork.Leads.GetByIdAsync(dto.Id);
            if (lead == null) return false;

            dto.UpdateEntity(lead);
            _unitOfWork.Leads.Update(lead);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> DeleteLeadAsync(int id)
        {
            var lead = await _unitOfWork.Leads.GetByIdAsync(id);
            if (lead == null) return false;

            _unitOfWork.Leads.Delete(lead);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<CustomerDto> ConvertLeadToCustomerAsync(int leadId, CustomerType customerType)
        {
            // Begin Transaction
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // 1. Read Lead
                var lead = await _unitOfWork.Leads.GetByIdAsync(leadId);
                if (lead == null)
                {
                    throw new KeyNotFoundException($"Lead with ID {leadId} was not found.");
                }

                if (lead.Status == LeadStatus.Converted)
                {
                    throw new InvalidOperationException($"Lead {lead.LeadNumber} is already converted.");
                }

                // 2. Generate Customer Number
                var customerNumber = await _unitOfWork.Customers.GetNextCustomerNumberAsync();

                // 3. Create Customer and copy lead info
                var customer = new Customer
                {
                    CustomerNumber = customerNumber,
                    Name = lead.Name,
                    Company = lead.Company,
                    Email = lead.Email,
                    Phone = lead.Phone,
                    CustomerType = customerType,
                    CreatedDate = DateTime.UtcNow
                };

                // 4. Save Customer
                await _unitOfWork.Customers.AddAsync(customer);

                // 5. Update Lead Status to Converted
                lead.Status = LeadStatus.Converted;
                _unitOfWork.Leads.Update(lead);

                // Save changes
                await _unitOfWork.CompleteAsync();

                // Commit Transaction
                await _unitOfWork.CommitTransactionAsync();

                return customer.ToDto();
            }
            catch (Exception)
            {
                // Rollback Transaction in case of errors
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }
    }
}
