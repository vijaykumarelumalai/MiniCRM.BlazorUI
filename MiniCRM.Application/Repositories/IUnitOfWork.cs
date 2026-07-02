using System;
using System.Threading.Tasks;

namespace MiniCRM.Application.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        ILeadRepository Leads { get; }
        ICustomerRepository Customers { get; }
        ISettingsRepository Settings { get; }
        IScheduledTaskRepository Tasks { get; }
        Task<int> CompleteAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
