using Microsoft.AspNetCore.Mvc;
using GameCatalog.Models;
using GameCatalog.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GameCatalog.Controllers
{
    public class GamesController : Controller
    {
        private readonly IGameService _gameService;
        private readonly IStudioService _studioService;

        public GamesController(IGameService gameService, IStudioService studioService)
        {
            _gameService = gameService;
            _studioService = studioService;
        }

        public async Task<IActionResult> Index(int? studioId)
        {
            var games = await _gameService.GetGamesByStudioIdAsync(studioId);
            var studios = await _studioService.GetAllStudiosAsync();

            ViewBag.Studios = new SelectList(studios, "Id", "Name");
            ViewBag.SelectedStudioId = studioId;

            return View(games);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var studios = await _studioService.GetAllStudiosAsync();
            ViewBag.Studios = new SelectList(studios, "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Game game)
        {
            if (ModelState.IsValid)
            {
                await _gameService.AddGameAsync(game);
                return RedirectToAction(nameof(Index));
            }
            
            var studios = await _studioService.GetAllStudiosAsync();
            ViewBag.Studios = new SelectList(studios, "Id", "Name");
            return View(game);
        }
    }
}
