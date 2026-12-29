using Application.DTOs;
using Application.DTOs.Api;
using Application.ServiceInterfaces;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class EntityFieldSettingsController(IEntityFieldSettingsService settingsService) : ControllerBase
	{
		[HttpGet(Name = "GetAllEntityFieldSettings")]
		[ProducesResponseType(typeof(IList<EntityFieldSettingsDto>), 200)]
		[ProducesResponseType(typeof(ApiErrorResponse), 500)]
		public async Task<IActionResult> GetAll()
		{
			try
			{
				return Ok(await settingsService.GetAllAsync());
			}
			catch (Exception e)
			{
				return StatusCode(500, ApiErrorResponse.Create(e.Message, e.Message, 500));
			}
		}

		[HttpPut("{id:int}", Name = "PutEntityFieldSettings")]
		[ProducesResponseType(typeof(EntityFieldSettingsDto), 200)]
		[ProducesResponseType(typeof(ApiErrorResponse), 404)]
		[ProducesResponseType(typeof(ApiErrorResponse), 500)]
		public async Task<IActionResult> Put(int id, [FromBody] EntityFieldSettingsDto settings)
		{
			try
			{
				return Ok(await settingsService.UpdateAsync(id, settings));
			}
			catch (KeyNotFoundException e)
			{
				return NotFound(ApiErrorResponse.Create("Contact field settings not found", e.Message, 404));
			}
			catch (Exception e)
			{
				return StatusCode(500, ApiErrorResponse.Create(e.Message, e.Message, 500));
			}
		}
	}
}
