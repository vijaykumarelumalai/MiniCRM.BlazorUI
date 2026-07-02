using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniCRM.Domain.Entities;
using MiniCRM.Shared.Enums;

namespace MiniCRM.Infrastructure.Configurations
{
    public class LeadConfiguration : IEntityTypeConfiguration<Lead>
    {
        private static readonly DateTime BaseDate = new DateTime(2026, 6, 10, 12, 0, 0, DateTimeKind.Utc);

        public void Configure(EntityTypeBuilder<Lead> builder)
        {
            builder.HasKey(l => l.Id);

            builder.Property(l => l.LeadNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.HasIndex(l => l.LeadNumber)
                .IsUnique();

            builder.Property(l => l.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(l => l.Company)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(l => l.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(l => l.Phone)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(l => l.Status)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(l => l.CreatedDate)
                .IsRequired();

            // Seed 20 Leads using a static, deterministic BaseDate
            builder.HasData(
                new Lead { Id = 1, LeadNumber = "LEA-00001", Name = "Alice Johnson", Company = "Acme Corp", Email = "alice@acmecorp.com", Phone = "+1 (555) 0101", Status = LeadStatus.New, CreatedDate = BaseDate.AddDays(-20) },
                new Lead { Id = 2, LeadNumber = "LEA-00002", Name = "Bob Smith", Company = "Delta LLC", Email = "bob@deltallc.com", Phone = "+1 (555) 0102", Status = LeadStatus.Contacted, CreatedDate = BaseDate.AddDays(-19) },
                new Lead { Id = 3, LeadNumber = "LEA-00003", Name = "Charlie Brown", Company = "Beta Industries", Email = "charlie@betaind.com", Phone = "+1 (555) 0103", Status = LeadStatus.Qualified, CreatedDate = BaseDate.AddDays(-18) },
                new Lead { Id = 4, LeadNumber = "LEA-00004", Name = "Diana Prince", Company = "Themyscira Ent", Email = "diana@themyscira.com", Phone = "+1 (555) 0104", Status = LeadStatus.New, CreatedDate = BaseDate.AddDays(-17) },
                new Lead { Id = 5, LeadNumber = "LEA-00005", Name = "Evan Wright", Company = "Omega Tech", Email = "evan@omegatech.com", Phone = "+1 (555) 0105", Status = LeadStatus.Lost, CreatedDate = BaseDate.AddDays(-16) },
                new Lead { Id = 6, LeadNumber = "LEA-00006", Name = "Fiona Gallagher", Company = "Southside Retail", Email = "fiona@southside.com", Phone = "+1 (555) 0106", Status = LeadStatus.Converted, CreatedDate = BaseDate.AddDays(-15) },
                new Lead { Id = 7, LeadNumber = "LEA-00007", Name = "George Costanza", Company = "Vandelay Industries", Email = "george@vandelay.com", Phone = "+1 (555) 0107", Status = LeadStatus.New, CreatedDate = BaseDate.AddDays(-14) },
                new Lead { Id = 8, LeadNumber = "LEA-00008", Name = "Hannah Baker", Company = "Liberty High School", Email = "hannah@liberty.edu", Phone = "+1 (555) 0108", Status = LeadStatus.Contacted, CreatedDate = BaseDate.AddDays(-13) },
                new Lead { Id = 9, LeadNumber = "LEA-00009", Name = "Ian Malcolm", Company = "Jurassic Research", Email = "ian@jurassic.com", Phone = "+1 (555) 0109", Status = LeadStatus.Qualified, CreatedDate = BaseDate.AddDays(-12) },
                new Lead { Id = 10, LeadNumber = "LEA-00010", Name = "Julia Roberts", Company = "Pretty Woman Ltd", Email = "julia@prettywoman.com", Phone = "+1 (555) 0110", Status = LeadStatus.New, CreatedDate = BaseDate.AddDays(-11) },
                new Lead { Id = 11, LeadNumber = "LEA-00011", Name = "Kevin Bacon", Company = "SixDegrees LLC", Email = "kevin@sixdegrees.com", Phone = "+1 (555) 0111", Status = LeadStatus.Converted, CreatedDate = BaseDate.AddDays(-10) },
                new Lead { Id = 12, LeadNumber = "LEA-00012", Name = "Laura Croft", Company = "Tomb Explorer Ltd", Email = "laura@croftmanor.com", Phone = "+1 (555) 0112", Status = LeadStatus.Contacted, CreatedDate = BaseDate.AddDays(-9) },
                new Lead { Id = 13, LeadNumber = "LEA-00013", Name = "Michael Scott", Company = "Dunder Mifflin", Email = "mscott@dundermifflin.com", Phone = "+1 (555) 0113", Status = LeadStatus.Qualified, CreatedDate = BaseDate.AddDays(-8) },
                new Lead { Id = 14, LeadNumber = "LEA-00014", Name = "Nancy Drew", Company = "Drew Investigations", Email = "nancy@drewinvestigations.com", Phone = "+1 (555) 0114", Status = LeadStatus.New, CreatedDate = BaseDate.AddDays(-7) },
                new Lead { Id = 15, LeadNumber = "LEA-00015", Name = "Oscar Martinez", Company = "Dunder Mifflin", Email = "oscar@dundermifflin.com", Phone = "+1 (555) 0115", Status = LeadStatus.Lost, CreatedDate = BaseDate.AddDays(-6) },
                new Lead { Id = 16, LeadNumber = "LEA-00016", Name = "Pam Beesly", Company = "Dunder Mifflin", Email = "pam@dundermifflin.com", Phone = "+1 (555) 0116", Status = LeadStatus.Converted, CreatedDate = BaseDate.AddDays(-5) },
                new Lead { Id = 17, LeadNumber = "LEA-00017", Name = "Quentin Tarantino", Company = "Pulp Films", Email = "quentin@pulpfilms.com", Phone = "+1 (555) 0117", Status = LeadStatus.New, CreatedDate = BaseDate.AddDays(-4) },
                new Lead { Id = 18, LeadNumber = "LEA-00018", Name = "Rachel Green", Company = "Ralph Lauren", Email = "rachel@ralphlauren.com", Phone = "+1 (555) 0118", Status = LeadStatus.Contacted, CreatedDate = BaseDate.AddDays(-3) },
                new Lead { Id = 19, LeadNumber = "LEA-00019", Name = "Sam Winchester", Company = "Hunter Bros", Email = "sam@hunterbros.com", Phone = "+1 (555) 0119", Status = LeadStatus.Qualified, CreatedDate = BaseDate.AddDays(-2) },
                new Lead { Id = 20, LeadNumber = "LEA-00020", Name = "Tony Stark", Company = "Stark Industries", Email = "tony@starkindustries.com", Phone = "+1 (555) 0120", Status = LeadStatus.New, CreatedDate = BaseDate.AddDays(-1) }
            );
        }
    }
}
