using GameCatalog.Data;
using GameCatalog.Models;
using GameCatalog.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GameCatalog.Repositories.Implementations
{
    public class StudioRepository : IStudioRepository
    {
        private readonly ApplicationDbContext _context;

        public StudioRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Studio>> GetAllStudiosAsync()
        {
            return await _context.Studios.ToListAsync();
        }
    }
}
