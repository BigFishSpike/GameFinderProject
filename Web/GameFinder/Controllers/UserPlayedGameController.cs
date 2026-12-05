namespace GameFinder.Controllers
{
    using Services.DTOs;
    using Services.Interfaces;
    using ViewModels.Game;
    using ViewModels.User;  
    using Microsoft.AspNetCore.Mvc;

    public class UserPlayedGameController : BaseController
    {
        private readonly IUserPlayedGameService userPlayedGameService;

        public UserPlayedGameController(IUserPlayedGameService userPlayedGameService)
        {
            this.userPlayedGameService = userPlayedGameService;
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Challenge();
            }

            IEnumerable<GameDto> playedGames = await userPlayedGameService.GetUserPlayedGamesAsync(userId);

            UserPlayedGameViewModel viewModel = new UserPlayedGameViewModel
            {
                Games = playedGames
                .Select(game => new GameListViewModel
                {
                    Id = game.Id,
                    Name = game.Name,
                    ImageUrl = game.ImageUrl,
                    GenreName = game.GenreName,
                    AverageRating = game.AverageRating,
                    RatingCount = game.RatingCount
                })
                .ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add([FromForm] int gameId, string? returnUrl)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Challenge();
            }

            bool added = await userPlayedGameService.AddPlayedGameAsync(userId, gameId);

            if (added)
            {
                TempData["SuccessMessage"] = "The game has been added to your Played Games list!";
            }
            else
            {
                TempData["ErrorMessage"] = "The game could not be added. It may already be in your Played Games list.";
            }

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction("List", "Game");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove([FromForm] int gameId, string? returnUrl)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Challenge();
            }

            bool removed = await userPlayedGameService.RemovePlayedGameAsync(userId, gameId);

            if (removed)
            {
                TempData["SuccessMessage"] = "The game has been removed from your Played Games list.";
            }
            else
            {
                TempData["ErrorMessage"] = "The game could not be removed from your Played Games list.";
            }

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(List));
        }
    }
}
