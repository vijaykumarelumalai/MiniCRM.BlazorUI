using Microsoft.EntityFrameworkCore;
using MiniCRM.Domain.Entities;

namespace MiniCRM.Infrastructure.Data
{
    public class MiniCrmDbContext : DbContext
    {
        public MiniCrmDbContext(DbContextOptions<MiniCrmDbContext> options) : base(options)
        {
        }

        public DbSet<Lead> Leads => Set<Lead>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Settings> Settings => Set<Settings>();
        public DbSet<ScheduledTask> ScheduledTasks => Set<ScheduledTask>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply configurations from assembly
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MiniCrmDbContext).Assembly);
        }
    }
}
