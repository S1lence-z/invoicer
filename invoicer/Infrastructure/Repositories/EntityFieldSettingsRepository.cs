using Application.RepositoryInterfaces;
using Domain.Models;
using Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
	public class EntityFieldSettingsRepository(ApplicationDbContext context) : IEntityFieldSettingsRepository
	{
		public async Task<IEnumerable<EntityFieldSettings>> GetAllAsync()
		{
			return await context.EntityFieldSettings.AsNoTracking().OrderBy(s => s.Id).ToListAsync();
		}

		public async Task<EntityFieldSettings> GetByIdAsync(int id)
		{
			return await context.EntityFieldSettings.FirstOrDefaultAsync(s => s.Id == id) ?? throw new KeyNotFoundException($"Contact field settings with id {id} not found");
		}

		public async Task SaveChangesAsync()
		{
			await context.SaveChangesAsync();
		}
	}
}
