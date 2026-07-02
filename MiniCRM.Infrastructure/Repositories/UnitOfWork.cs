using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage;
using MiniCRM.Application.Repositories;
using MiniCRM.Infrastructure.Data;

namespace MiniCRM.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MiniCrmDbContext _dbContext;
        private IDbContextTransaction? _transaction;

        public ILeadRepository Leads { get; }
        public ICustomerRepository Customers { get; }
        public ISettingsRepository Settings { get; }
        public IScheduledTaskRepository Tasks { get; }

        public UnitOfWork(
            MiniCrmDbContext dbContext,
            ILeadRepository leadRepository,
            ICustomerRepository customerRepository,
            ISettingsRepository settingsRepository,
            IScheduledTaskRepository scheduledTaskRepository)
        {
            _dbContext = dbContext;
            Leads = leadRepository;
            Customers = customerRepository;
            Settings = settingsRepository;
            Tasks = scheduledTaskRepository;
        }

        public async Task<int> CompleteAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _dbContext.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _dbContext.Dispose();
        }
    }
}
