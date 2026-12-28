using System.Net.Http.Json;
using Application.DTOs;
using Application.DTOs.Api;
using Application.ServiceInterfaces;
using Frontend.Utils;

namespace Frontend.Api
{
	public class EntityFieldSettingsService(HttpClient httpClient) : IEntityFieldSettingsService
	{
		private readonly string _urlPath = "api/EntityFieldSettings";

		public async Task<IList<EntityFieldSettingsDto>> GetAllAsync()
		{
			var response = await httpClient.GetAsync(_urlPath);
			if (response.IsSuccessStatusCode)
				return await response.Content.ReadFromJsonAsync<IList<EntityFieldSettingsDto>>() ?? [];
			else
			{
				var errorResponse = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
				if (errorResponse is not null)
					throw new ApiException(errorResponse);
				else
					throw new Exception($"Failed to get contact field settings: {response.ReasonPhrase}");
			}
		}

		public async Task<EntityFieldSettingsDto> UpdateAsync(int id, EntityFieldSettingsDto updatedSettings)
		{
			var response = await httpClient.PutAsJsonAsync($"{_urlPath}/{id}", updatedSettings);
			if (response.IsSuccessStatusCode)
				return await response.Content.ReadFromJsonAsync<EntityFieldSettingsDto>() ?? throw new Exception("Failed to deserialize EntityFieldSettingsDto");
			else
			{
				var errorResponse = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
				if (errorResponse is not null)
					throw new ApiException(errorResponse);
				else
					throw new Exception($"Failed to update contact field settings with id {id}: {response.ReasonPhrase}");
			}
		}
	}
}
