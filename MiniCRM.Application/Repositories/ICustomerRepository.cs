using System.Threading.Tasks;
using MiniCRM.Domain.Entities;

namespace MiniCRM.Application.Repositories
{
    public interface ICustomerRepository : IGenericRepository<Customer>
    {
        Task<string> GetNextCustomerNumberAsync();
        Task<int> GetCountAsync();
    }
}
