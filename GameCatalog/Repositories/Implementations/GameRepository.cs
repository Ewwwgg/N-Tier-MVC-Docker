using GameCatalog.Data;
using GameCatalog.Models;
using GameCatalog.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GameCatalog.Repositories.Implementations
{
    public class GameRepository : IGameRepository
    {
        private readonly ApplicationDbContext _context;

        public GameRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Game>> GetAllGamesWithStudiosAsync()
        {
            return await _context.Games.Include(g => g.Studio).ToListAsync();
        }

        public async Task AddGameAsync(Game game)
        {
            await _context.Games.AddAsync(game);
            await _context.SaveChangesAsync();
        }
    }
}
