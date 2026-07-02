using System.Collections.Generic;
using System.Threading.Tasks;
using MiniCRM.Shared.DTOs;

namespace MiniCRM.BlazorUI.Services
{
    public interface IScheduledTaskClientService
    {
        Task<IEnumerable<ScheduledTaskDto>> GetOverdueTasksAsync();
        Task<IEnumerable<ScheduledTaskDto>> GetUpcomingTasksAsync();
        Task<int> GetActiveCountAsync();
        Task<ScheduledTaskDto> CreateTaskAsync(CreateScheduledTaskDto dto);
        Task<bool> CompleteTaskAsync(int id);
        Task<bool> DeleteTaskAsync(int id);
    }
}
