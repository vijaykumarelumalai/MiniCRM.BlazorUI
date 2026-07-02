using System;
using MiniCRM.Shared.Enums;

namespace MiniCRM.Domain.Entities
{
    /// <summary>
    /// Represents a customer in the system.
    /// </summary>
    public class Customer
    {
        public int Id { get; set; }
        public string CustomerNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public CustomerType CustomerType { get; set; } = CustomerType.Individual;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
