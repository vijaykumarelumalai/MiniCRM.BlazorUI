using MiniCRM.Domain.Entities;
using MiniCRM.Shared.DTOs;

namespace MiniCRM.Application.Mappings
{
    public static class MappingExtensions
    {
        // --- Lead Mappings ---

        public static LeadDto ToDto(this Lead lead)
        {
            if (lead == null) return null!;
            return new LeadDto
            {
                Id = lead.Id,
                LeadNumber = lead.LeadNumber,
                Name = lead.Name,
                Company = lead.Company,
                Email = lead.Email,
                Phone = lead.Phone,
                Status = lead.Status,
                CreatedDate = lead.CreatedDate
            };
        }

        public static Lead ToEntity(this CreateLeadDto dto, string leadNumber)
        {
            if (dto == null) return null!;
            return new Lead
            {
                LeadNumber = leadNumber,
                Name = dto.Name,
                Company = dto.Company,
                Email = dto.Email,
                Phone = dto.Phone,
                Status = dto.Status
            };
        }

        public static void UpdateEntity(this UpdateLeadDto dto, Lead entity)
        {
            if (dto == null || entity == null) return;
            entity.Name = dto.Name;
            entity.Company = dto.Company;
            entity.Email = dto.Email;
            entity.Phone = dto.Phone;
            entity.Status = dto.Status;
        }

        // --- Customer Mappings ---

        public static CustomerDto ToDto(this Customer customer)
        {
            if (customer == null) return null!;
            return new CustomerDto
            {
                Id = customer.Id,
                CustomerNumber = customer.CustomerNumber,
                Name = customer.Name,
                Company = customer.Company,
                Email = customer.Email,
                Phone = customer.Phone,
                CustomerType = customer.CustomerType,
                CreatedDate = customer.CreatedDate
            };
        }

        public static Customer ToEntity(this CreateCustomerDto dto, string customerNumber)
        {
            if (dto == null) return null!;
            return new Customer
            {
                CustomerNumber = customerNumber,
                Name = dto.Name,
                Company = dto.Company,
                Email = dto.Email,
                Phone = dto.Phone,
                CustomerType = dto.CustomerType
            };
        }

        public static void UpdateEntity(this UpdateCustomerDto dto, Customer entity)
        {
            if (dto == null || entity == null) return;
            entity.Name = dto.Name;
            entity.Company = dto.Company;
            entity.Email = dto.Email;
            entity.Phone = dto.Phone;
            entity.CustomerType = dto.CustomerType;
        }

        // --- Settings Mappings ---

        public static SettingsDto ToDto(this Settings settings)
        {
            if (settings == null) return null!;
            return new SettingsDto
            {
                CompanyName = settings.CompanyName,
                Address = settings.Address,
                Phone = settings.Phone,
                Email = settings.Email,
                Theme = settings.Theme,
                DefaultStatus = settings.DefaultStatus
            };
        }

        public static void UpdateEntity(this SettingsDto dto, Settings entity)
        {
            if (dto == null || entity == null) return;
            entity.CompanyName = dto.CompanyName;
            entity.Address = dto.Address;
            entity.Phone = dto.Phone;
            entity.Email = dto.Email;
            entity.Theme = dto.Theme;
            entity.DefaultStatus = dto.DefaultStatus;
        }

        // --- ScheduledTask Mappings ---

        public static ScheduledTaskDto ToDto(this ScheduledTask task, string? leadName = null, string? customerName = null, string? leadNumber = null, string? customerNumber = null)
        {
            if (task == null) return null!;
            return new ScheduledTaskDto
            {
                Id = task.Id,
                Title = task.Title,
                DueDate = task.DueDate,
                IsCompleted = task.IsCompleted,
                LeadId = task.LeadId,
                CustomerId = task.CustomerId,
                LeadName = leadName,
                CustomerName = customerName,
                LeadNumber = leadNumber,
                CustomerNumber = customerNumber
            };
        }

        public static ScheduledTask ToEntity(this CreateScheduledTaskDto dto)
        {
            if (dto == null) return null!;
            return new ScheduledTask
            {
                Title = dto.Title,
                DueDate = dto.DueDate,
                IsCompleted = false,
                LeadId = dto.LeadId,
                CustomerId = dto.CustomerId
            };
        }

        public static void UpdateEntity(this UpdateScheduledTaskDto dto, ScheduledTask entity)
        {
            if (dto == null || entity == null) return;
            entity.Title = dto.Title;
            entity.DueDate = dto.DueDate;
            entity.IsCompleted = dto.IsCompleted;
            entity.LeadId = dto.LeadId;
            entity.CustomerId = dto.CustomerId;
        }
    }
}
