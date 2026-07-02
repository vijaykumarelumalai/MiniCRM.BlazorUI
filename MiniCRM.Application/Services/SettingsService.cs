using System;
using System.Threading.Tasks;
using MiniCRM.Application.Mappings;
using MiniCRM.Application.Repositories;
using MiniCRM.Shared.DTOs;

namespace MiniCRM.Application.Services
{
    public class SettingsService : ISettingsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SettingsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SettingsDto> GetSettingsAsync()
        {
            var settings = await _unitOfWork.Settings.GetSettingsAsync();
            return settings.ToDto();
        }

        public async Task<bool> UpdateSettingsAsync(SettingsDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var settings = await _unitOfWork.Settings.GetSettingsAsync();
            if (settings == null) return false;

            dto.UpdateEntity(settings);
            _unitOfWork.Settings.Update(settings);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
