namespace GameFinder.Controllers
{
    using GameFinder.Services.DTOs;
    using GameFinder.Services.Interfaces;
    using GameFinder.ViewModels.Game;
    using GameFinder.ViewModels.User;
    using Microsoft.AspNetCore.Mvc;

    public class UserGameLibraryController : BaseController
    {
        private readonly IUserGameLibraryService userGameLibraryService;
        public UserGameLibraryController(IUserGameLibraryService userGameLibraryService)
        {
            this.userGameLibraryService = userGameLibraryService;
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Challenge();
            }

            IEnumerable<GameDto> favourites = await userGameLibraryService
                .GetUserLibraryAsync(userId);

            UserGameLibraryViewModel favouritesViewModel = new UserGameLibraryViewModel
            { 
                Games = favourites
                .Select(game => new GameListViewModel
                {
                    Id = game.Id,
                    Name = game.Name,
                    ImageUrl = game.ImageUrl,
                    GenreName = game.GenreName,
                    ShowGenre = true,
                })
                .ToList(),
            };

            return View(favouritesViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add([FromForm]int gameId, string? returnUrl)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Challenge();
            }

            await userGameLibraryService.AddGameToLibraryAsync(userId, gameId);

            TempData["SuccessMessage"] = "The game has been added to your Games List!";

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction("List", "Game");
        }

        [HttpGet]
        public async Task<IActionResult> RandomGame()
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Challenge();
            }

            List<GameDto> userFavourites = (await userGameLibraryService
                .GetUserLibraryAsync(userId))
                .ToList();

            if (userFavourites.Count == 0)
            {
                TempData["ErrorMessage"] = "Your games list is empty! Add some games first, and we'll pick a random one for you.";
                return RedirectToAction(nameof(List));
            }

            int randomIndex = Random.Shared.Next(userFavourites.Count);

            GameDto selectedGame = userFavourites[randomIndex];

            return RedirectToAction("Details", "Game", new { id = selectedGame.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove([FromForm]int gameId, string? returnUrl) 
        {

            string? userId = GetUserId();

            if (userId == null)
            {
                return Challenge();
            }
            
            bool removed = await userGameLibraryService.RemoveFromLibraryAsync(userId, gameId);

            if (removed)
            {
                TempData["SuccessMessage"] = "The game has been removed from your list.";
            }
            else
            {
                TempData["ErrorMessage"] = "Game not found.";
            }

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(List));
        }
    }
}
