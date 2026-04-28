using GameCatalog.Models;

namespace GameCatalog.Repositories.Interfaces
{
    public interface IStudioRepository
    {
        Task<IEnumerable<Studio>> GetAllStudiosAsync();
    }
}
