using GameCatalog.Models;
using GameCatalog.Repositories.Interfaces;
using GameCatalog.Services.Interfaces;

namespace GameCatalog.Services.Implementations
{
    public class StudioService : IStudioService
    {
        private readonly IStudioRepository _studioRepository;

        public StudioService(IStudioRepository studioRepository)
        {
            _studioRepository = studioRepository;
        }

        public async Task<IEnumerable<Studio>> GetAllStudiosAsync()
        {
            return await _studioRepository.GetAllStudiosAsync();
        }
    }
}
