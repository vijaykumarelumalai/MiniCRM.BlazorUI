using System.Threading.Tasks;
using MiniCRM.Shared.DTOs;

namespace MiniCRM.BlazorUI.Services
{
    public interface ISettingsClientService
    {
        Task<SettingsDto> GetSettingsAsync();
        Task<bool> UpdateSettingsAsync(SettingsDto dto);
    }
}
