using System.Threading.Tasks;
using MiniCRM.Shared.DTOs;

namespace MiniCRM.Application.Services
{
    public interface ISettingsService
    {
        Task<SettingsDto> GetSettingsAsync();
        Task<bool> UpdateSettingsAsync(SettingsDto dto);
    }
}
