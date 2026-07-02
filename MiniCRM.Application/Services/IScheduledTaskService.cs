using System.Collections.Generic;
using System.Threading.Tasks;
using MiniCRM.Shared.DTOs;

namespace MiniCRM.Application.Services
{
    public interface IScheduledTaskService
    {
        Task<IEnumerable<ScheduledTaskDto>> GetOverdueTasksAsync();
        Task<IEnumerable<ScheduledTaskDto>> GetUpcomingTasksAsync();
        Task<int> GetActiveCountAsync();
        Task<ScheduledTaskDto> CreateTaskAsync(CreateScheduledTaskDto dto);
        Task<bool> CompleteTaskAsync(int id);
        Task<bool> DeleteTaskAsync(int id);
    }
}
