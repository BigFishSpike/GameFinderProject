namespace GameFinder.Controllers
{
    using Services.DTOs;
    using Services.Interfaces;
    using ViewModels.Game;
    using ViewModels.User;
    using Microsoft.AspNetCore.Mvc;

    public class UserGameToPlayNextController : BaseController
    {
        private readonly IUserGameToPlayNextService userGameToPlayNextService;

        public UserGameToPlayNextController(IUserGameToPlayNextService userGameToPlayNextService)
        {
            this.userGameToPlayNextService = userGameToPlayNextService;
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Challenge();
            }

            IEnumerable<GameDto> gamesToPlayNext =
                await userGameToPlayNextService.GetGamesToPlayNextAsync(userId);

            UserGameToPlayNextViewModel viewModel = new UserGameToPlayNextViewModel
            {
                Games = gamesToPlayNext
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

            bool added =
                await userGameToPlayNextService.AddGameToPlayNextAsync(userId, gameId);

            if (added)
            {
                TempData["SuccessMessage"] =
                    "The game has been added to your Games to Play Next list!";
            }
            else
            {
                TempData["ErrorMessage"] =
                    "The game could not be added. It may already be in your Games to Play Next list.";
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

            bool removed =
                await userGameToPlayNextService.RemoveGameFromPlayNextAsync(userId, gameId);

            if (removed)
            {
                TempData["SuccessMessage"] =
                    "The game has been removed from your Games to Play Next list.";
            }
            else
            {
                TempData["ErrorMessage"] =
                    "The game could not be removed from your Games to Play Next list.";
            }

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(List));
        }
    }
}
