using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MiniCRM.Application.Repositories;
using MiniCRM.Domain.Entities;
using MiniCRM.Infrastructure.Data;
using MiniCRM.Shared.Enums;

namespace MiniCRM.Infrastructure.Repositories
{
    public class SettingsRepository : GenericRepository<Settings>, ISettingsRepository
    {
        public SettingsRepository(MiniCrmDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<Settings> GetSettingsAsync()
        {
            var settings = await DbContext.Settings.FirstOrDefaultAsync(s => s.Id == 1);
            if (settings == null)
            {
                settings = new Settings
                {
                    Id = 1,
                    CompanyName = "Apex Enterprise Solution",
                    Address = "500 Innovation Way, Suite 100, Redmond, WA 98052",
                    Phone = "+1 (425) 555-0199",
                    Email = "contact@apexsolutions.com",
                    Theme = ThemeName.Dark,
                    DefaultStatus = LeadStatus.New
                };
                await DbContext.Settings.AddAsync(settings);
                await DbContext.SaveChangesAsync();
            }
            return settings;
        }
    }
}
