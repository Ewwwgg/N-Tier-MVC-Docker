using GameCatalog.Models;

namespace GameCatalog.Services.Interfaces
{
    public interface IGameService
    {
        Task<IEnumerable<Game>> GetGamesByStudioIdAsync(int? studioId);
        Task AddGameAsync(Game game);
    }
}
