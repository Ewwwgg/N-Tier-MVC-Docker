using GameCatalog.Models;

namespace GameCatalog.Services.Interfaces
{
    public interface IStudioService
    {
        Task<IEnumerable<Studio>> GetAllStudiosAsync();
    }
}
