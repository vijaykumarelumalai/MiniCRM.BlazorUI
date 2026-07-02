using System.Threading.Tasks;
using MiniCRM.Domain.Entities;

namespace MiniCRM.Application.Repositories
{
    public interface ILeadRepository : IGenericRepository<Lead>
    {
        Task<string> GetNextLeadNumberAsync();
        Task<int> GetCountAsync();
    }
}
