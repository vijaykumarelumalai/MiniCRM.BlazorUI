using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MiniCRM.Application.Repositories;
using MiniCRM.Domain.Entities;
using MiniCRM.Infrastructure.Data;

namespace MiniCRM.Infrastructure.Repositories
{
    public class LeadRepository : GenericRepository<Lead>, ILeadRepository
    {
        public LeadRepository(MiniCrmDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<string> GetNextLeadNumberAsync()
        {
            var maxId = await DbContext.Leads.MaxAsync(l => (int?)l.Id) ?? 0;
            var nextId = maxId + 1;
            return $"LEA-{nextId:D5}";
        }

        public async Task<int> GetCountAsync()
        {
            return await DbContext.Leads.CountAsync();
        }
    }
}
