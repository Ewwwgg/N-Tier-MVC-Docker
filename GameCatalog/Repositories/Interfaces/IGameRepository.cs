using GameCatalog.Models;

namespace GameCatalog.Repositories.Interfaces
{
    public interface IGameRepository
    {
        Task<IEnumerable<Game>> GetAllGamesWithStudiosAsync();
        Task AddGameAsync(Game game);
    }
}
