using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniCRM.Domain.Entities;

namespace MiniCRM.Infrastructure.Configurations
{
    public class ScheduledTaskConfiguration : IEntityTypeConfiguration<ScheduledTask>
    {
        public void Configure(EntityTypeBuilder<ScheduledTask> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(t => t.DueDate)
                .IsRequired();

            builder.Property(t => t.IsCompleted)
                .IsRequired();

            // Setup optional relationships
            builder.HasOne(t => t.Lead)
                .WithMany()
                .HasForeignKey(t => t.LeadId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(t => t.Customer)
                .WithMany()
                .HasForeignKey(t => t.CustomerId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
