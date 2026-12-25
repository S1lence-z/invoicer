using Application.DTOs;

namespace Application.ServiceInterfaces
{
	public interface IEntityFieldSettingsService
	{
		Task<IList<EntityFieldSettingsDto>> GetAllAsync();
		Task<EntityFieldSettingsDto> UpdateAsync(int id, EntityFieldSettingsDto updatedSettings);
	}
}
