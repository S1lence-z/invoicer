using Application.DTOs;
using Domain.Models;

namespace Application.Mappers
{
	public class EntityFieldSettingsMapper
	{
		public static EntityFieldSettingsDto MapToDto(EntityFieldSettings settings)
		{
			return new EntityFieldSettingsDto
			{
				Id = settings.Id,
				IsClient = settings.IsClient,
				EmailRequired = settings.EmailRequired,
				PhoneRequired = settings.PhoneRequired,
				BankAccountRequired = settings.BankAccountRequired,
				DicRequired = settings.DicRequired
			};
		}
	}
}
