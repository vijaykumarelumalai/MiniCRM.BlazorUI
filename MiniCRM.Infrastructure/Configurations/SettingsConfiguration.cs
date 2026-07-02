using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniCRM.Domain.Entities;
using MiniCRM.Shared.Enums;

namespace MiniCRM.Infrastructure.Configurations
{
    public class SettingsConfiguration : IEntityTypeConfiguration<Settings>
    {
        public void Configure(EntityTypeBuilder<Settings> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.CompanyName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(s => s.Address)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(s => s.Phone)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(s => s.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(s => s.Theme)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(s => s.DefaultStatus)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(20);

            // Seed default settings
            builder.HasData(new Settings
            {
                Id = 1,
                CompanyName = "Apex Enterprise Solution",
                Address = "500 Innovation Way, Suite 100, Redmond, WA 98052",
                Phone = "+1 (425) 555-0199",
                Email = "contact@apexsolutions.com",
                Theme = ThemeName.Dark,
                DefaultStatus = LeadStatus.New
            });
        }
    }
}
