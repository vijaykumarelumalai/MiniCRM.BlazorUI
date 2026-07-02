using System;

namespace MiniCRM.Shared.DTOs
{
    public class ScheduledTaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; }
        public int? LeadId { get; set; }
        public int? CustomerId { get; set; }
        
        // Helper properties to display in the UI
        public string? LeadName { get; set; }
        public string? CustomerName { get; set; }
        public string? LeadNumber { get; set; }
        public string? CustomerNumber { get; set; }
    }

    public class CreateScheduledTaskDto
    {
        public string Title { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public int? LeadId { get; set; }
        public int? CustomerId { get; set; }
    }

    public class UpdateScheduledTaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; }
        public int? LeadId { get; set; }
        public int? CustomerId { get; set; }
    }
}
