using Application.Interfaces;
using Domain.Models;

namespace Application.RepositoryInterfaces
{
	public interface IEntityFieldSettingsRepository : IRepository
	{
		Task<IEnumerable<EntityFieldSettings>> GetAllAsync();
		Task<EntityFieldSettings> GetByIdAsync(int id);
	}
}
