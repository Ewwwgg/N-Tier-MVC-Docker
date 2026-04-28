using GameCatalog.Models;
using GameCatalog.Repositories.Interfaces;
using GameCatalog.Services.Interfaces;

namespace GameCatalog.Services.Implementations
{
    public class GameService : IGameService
    {
        private readonly IGameRepository _gameRepository;

        public GameService(IGameRepository gameRepository)
        {
            _gameRepository = gameRepository;
        }

        public async Task<IEnumerable<Game>> GetGamesByStudioIdAsync(int? studioId)
        {
            var games = await _gameRepository.GetAllGamesWithStudiosAsync();

            if (studioId.HasValue && studioId.Value > 0)
            {
                games = games.Where(g => g.StudioId == studioId.Value).ToList();
            }

            return games;
        }

        public async Task AddGameAsync(Game game)
        {
            await _gameRepository.AddGameAsync(game);
        }
    }
}
