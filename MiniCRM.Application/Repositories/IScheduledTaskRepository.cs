using System.Collections.Generic;
using System.Threading.Tasks;
using MiniCRM.Domain.Entities;

namespace MiniCRM.Application.Repositories
{
    public interface IScheduledTaskRepository : IGenericRepository<ScheduledTask>
    {
        Task<IEnumerable<ScheduledTask>> GetOverdueTasksAsync();
        Task<IEnumerable<ScheduledTask>> GetUpcomingTasksAsync();
        Task<int> GetActiveCountAsync();
    }
}
