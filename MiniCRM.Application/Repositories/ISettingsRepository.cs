using System.Threading.Tasks;
using MiniCRM.Domain.Entities;

namespace MiniCRM.Application.Repositories
{
    public interface ISettingsRepository : IGenericRepository<Settings>
    {
        Task<Settings> GetSettingsAsync();
    }
}
