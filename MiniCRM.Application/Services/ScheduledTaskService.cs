using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MiniCRM.Application.Mappings;
using MiniCRM.Application.Repositories;
using MiniCRM.Domain.Entities;
using MiniCRM.Shared.DTOs;

namespace MiniCRM.Application.Services
{
    public class ScheduledTaskService : IScheduledTaskService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ScheduledTaskService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ScheduledTaskDto>> GetOverdueTasksAsync()
        {
            var tasks = await _unitOfWork.Tasks.GetOverdueTasksAsync();
            return tasks.Select(t => t.ToDto(
                leadName: t.Lead?.Name,
                customerName: t.Customer?.Name,
                leadNumber: t.Lead?.LeadNumber,
                customerNumber: t.Customer?.CustomerNumber
            ));
        }

        public async Task<IEnumerable<ScheduledTaskDto>> GetUpcomingTasksAsync()
        {
            var tasks = await _unitOfWork.Tasks.GetUpcomingTasksAsync();
            return tasks.Select(t => t.ToDto(
                leadName: t.Lead?.Name,
                customerName: t.Customer?.Name,
                leadNumber: t.Lead?.LeadNumber,
                customerNumber: t.Customer?.CustomerNumber
            ));
        }

        public async Task<int> GetActiveCountAsync()
        {
            return await _unitOfWork.Tasks.GetActiveCountAsync();
        }

        public async Task<ScheduledTaskDto> CreateTaskAsync(CreateScheduledTaskDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var task = dto.ToEntity();
            await _unitOfWork.Tasks.AddAsync(task);
            await _unitOfWork.CompleteAsync();

            // Load relation info for returning DTO
            string? leadName = null;
            string? leadNumber = null;
            if (task.LeadId.HasValue)
            {
                var lead = await _unitOfWork.Leads.GetByIdAsync(task.LeadId.Value);
                leadName = lead?.Name;
                leadNumber = lead?.LeadNumber;
            }

            string? customerName = null;
            string? customerNumber = null;
            if (task.CustomerId.HasValue)
            {
                var customer = await _unitOfWork.Customers.GetByIdAsync(task.CustomerId.Value);
                customerName = customer?.Name;
                customerNumber = customer?.CustomerNumber;
            }

            return task.ToDto(leadName, customerName, leadNumber, customerNumber);
        }

        public async Task<bool> CompleteTaskAsync(int id)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(id);
            if (task == null) return false;

            task.IsCompleted = true;
            _unitOfWork.Tasks.Update(task);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(id);
            if (task == null) return false;

            _unitOfWork.Tasks.Delete(task);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
