using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MiniCRM.Application.Repositories;
using MiniCRM.Domain.Entities;
using MiniCRM.Infrastructure.Data;

namespace MiniCRM.Infrastructure.Repositories
{
    public class ScheduledTaskRepository : GenericRepository<ScheduledTask>, IScheduledTaskRepository
    {
        public ScheduledTaskRepository(MiniCrmDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<ScheduledTask>> GetOverdueTasksAsync()
        {
            var now = DateTime.UtcNow;
            return await DbContext.ScheduledTasks
                .Include(t => t.Lead)
                .Include(t => t.Customer)
                .Where(t => !t.IsCompleted && t.DueDate < now)
                .OrderBy(t => t.DueDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<ScheduledTask>> GetUpcomingTasksAsync()
        {
            var now = DateTime.UtcNow;
            return await DbContext.ScheduledTasks
                .Include(t => t.Lead)
                .Include(t => t.Customer)
                .Where(t => !t.IsCompleted && t.DueDate >= now)
                .OrderBy(t => t.DueDate)
                .ToListAsync();
        }

        public async Task<int> GetActiveCountAsync()
        {
            return await DbContext.ScheduledTasks
                .CountAsync(t => !t.IsCompleted);
        }
    }
}
