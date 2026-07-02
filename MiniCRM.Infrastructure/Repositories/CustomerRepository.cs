using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MiniCRM.Application.Repositories;
using MiniCRM.Domain.Entities;
using MiniCRM.Infrastructure.Data;

namespace MiniCRM.Infrastructure.Repositories
{
    public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
    {
        public CustomerRepository(MiniCrmDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<string> GetNextCustomerNumberAsync()
        {
            var maxId = await DbContext.Customers.MaxAsync(c => (int?)c.Id) ?? 0;
            var nextId = maxId + 1;
            return $"CUS-{nextId:D5}";
        }

        public async Task<int> GetCountAsync()
        {
            return await DbContext.Customers.CountAsync();
        }
    }
}
