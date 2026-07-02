using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniCRM.Domain.Entities;
using MiniCRM.Shared.Enums;

namespace MiniCRM.Infrastructure.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        private static readonly DateTime BaseDate = new DateTime(2026, 6, 10, 12, 0, 0, DateTimeKind.Utc);

        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.CustomerNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.HasIndex(c => c.CustomerNumber)
                .IsUnique();

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Company)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Phone)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(c => c.CustomerType)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(c => c.CreatedDate)
                .IsRequired();

            // Seed 10 Customers using static, deterministic BaseDate
            builder.HasData(
                new Customer { Id = 1, CustomerNumber = "CUS-00001", Name = "Clark Kent", Company = "Daily Planet", Email = "clark@dailyplanet.com", Phone = "+1 (555) 0201", CustomerType = CustomerType.Individual, CreatedDate = BaseDate.AddDays(-10) },
                new Customer { Id = 2, CustomerNumber = "CUS-00002", Name = "Bruce Wayne", Company = "Wayne Enterprises", Email = "bruce@waynecorp.com", Phone = "+1 (555) 0202", CustomerType = CustomerType.Corporate, CreatedDate = BaseDate.AddDays(-9) },
                new Customer { Id = 3, CustomerNumber = "CUS-00003", Name = "Peter Parker", Company = "Daily Bugle", Email = "peter@dailybugle.com", Phone = "+1 (555) 0203", CustomerType = CustomerType.Individual, CreatedDate = BaseDate.AddDays(-8) },
                new Customer { Id = 4, CustomerNumber = "CUS-00004", Name = "Steve Rogers", Company = "Shield Logistics", Email = "steve@shield.gov", Phone = "+1 (555) 0204", CustomerType = CustomerType.Corporate, CreatedDate = BaseDate.AddDays(-7) },
                new Customer { Id = 5, CustomerNumber = "CUS-00005", Name = "Barry Allen", Company = "Central City Police", Email = "barry@ccpd.gov", Phone = "+1 (555) 0205", CustomerType = CustomerType.Individual, CreatedDate = BaseDate.AddDays(-6) },
                new Customer { Id = 6, CustomerNumber = "CUS-00006", Name = "Hal Jordan", Company = "Ferris Aircraft", Email = "hal@ferrisair.com", Phone = "+1 (555) 0206", CustomerType = CustomerType.Corporate, CreatedDate = BaseDate.AddDays(-5) },
                new Customer { Id = 7, CustomerNumber = "CUS-00007", Name = "Arthur Curry", Company = "Atlantis Shipping", Email = "arthur@atlantisshipping.com", Phone = "+1 (555) 0207", CustomerType = CustomerType.Individual, CreatedDate = BaseDate.AddDays(-4) },
                new Customer { Id = 8, CustomerNumber = "CUS-00008", Name = "Victor Stone", Company = "S.T.A.R. Labs", Email = "victor@starlabs.com", Phone = "+1 (555) 0208", CustomerType = CustomerType.Corporate, CreatedDate = BaseDate.AddDays(-3) },
                new Customer { Id = 9, CustomerNumber = "CUS-00009", Name = "Wanda Maximoff", Company = "Westview Imports", Email = "wanda@westview.com", Phone = "+1 (555) 0209", CustomerType = CustomerType.Individual, CreatedDate = BaseDate.AddDays(-2) },
                new Customer { Id = 10, CustomerNumber = "CUS-00010", Name = "Vision", Company = "Synthezoid Tech", Email = "vision@synthezoid.com", Phone = "+1 (555) 0210", CustomerType = CustomerType.Corporate, CreatedDate = BaseDate.AddDays(-1) }
            );
        }
    }
}
