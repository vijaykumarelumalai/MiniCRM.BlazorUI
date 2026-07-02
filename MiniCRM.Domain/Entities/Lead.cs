using System;
using MiniCRM.Shared.Enums;

namespace MiniCRM.Domain.Entities
{
    /// <summary>
    /// Represents a prospective lead.
    /// </summary>
    public class Lead
    {
        public int Id { get; set; }
        public string LeadNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public LeadStatus Status { get; set; } = LeadStatus.New;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
