using Application.DTOs;
using Application.Mappers;
using Application.RepositoryInterfaces;
using Application.ServiceInterfaces;
using Domain.Models;

namespace Backend.Services
{
	public class EntityFieldSettingsService(IEntityFieldSettingsRepository settingsRepository) : IEntityFieldSettingsService
	{
		public async Task<IList<EntityFieldSettingsDto>> GetAllAsync()
		{
			IEnumerable<EntityFieldSettings> allSettings = await settingsRepository.GetAllAsync();
			return allSettings.Select(EntityFieldSettingsMapper.MapToDto).ToList();
		}

		public async Task<EntityFieldSettingsDto> UpdateAsync(int id, EntityFieldSettingsDto updatedSettings)
		{
			EntityFieldSettings existingSettings = await settingsRepository.GetByIdAsync(id);
			existingSettings.EmailRequired = updatedSettings.EmailRequired;
			existingSettings.PhoneRequired = updatedSettings.PhoneRequired;
			existingSettings.BankAccountRequired = updatedSettings.BankAccountRequired;
			existingSettings.DicRequired = updatedSettings.DicRequired;

			await settingsRepository.SaveChangesAsync();
			return EntityFieldSettingsMapper.MapToDto(existingSettings);
		}
	}
}
