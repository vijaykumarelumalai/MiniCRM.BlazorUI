using System;

namespace MiniCRM.Domain.Entities
{
    /// <summary>
    /// Represents a scheduled follow-up task associated with a Lead or Customer.
    /// </summary>
    public class ScheduledTask
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; }
        
        // Nullable foreign keys to allow tasks to be linked to Leads, Customers, or general tasks
        public int? LeadId { get; set; }
        public Lead? Lead { get; set; }
        
        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }
    }
}
