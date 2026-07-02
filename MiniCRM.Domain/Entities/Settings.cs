using MiniCRM.Shared.Enums;

namespace MiniCRM.Domain.Entities
{
    /// <summary>
    /// Represents the global CRM system settings.
    /// </summary>
    public class Settings
    {
        public int Id { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public ThemeName Theme { get; set; } = ThemeName.Default;
        public LeadStatus DefaultStatus { get; set; } = LeadStatus.New;
    }
}
