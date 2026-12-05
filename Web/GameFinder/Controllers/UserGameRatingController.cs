namespace GameFinder.Controllers
{
    using GameFinder.Services.Interfaces;
    using GameFinder.ViewModels.Game;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [Authorize]
    public class UserGameRatingController : BaseController
    {
        private readonly IUserGameRatingService userGameRatingService;

        public UserGameRatingController(IUserGameRatingService userGameRatingService)
        {
            this.userGameRatingService = userGameRatingService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddOrUpdate(GameRatingViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid rating. Please select a rating between 1 and 5.";

                return RedirectToAction("Details", "Game", new { id = model.GameId });
            }

            string? userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            bool isSuccessful = await userGameRatingService.AddOrUpdateRatingAsync(userId, model.GameId, model.Rating);

            if (isSuccessful)
            {
                TempData["SuccessMessage"] = "Your rating has been saved!";
            }
            else
            {
                TempData["ErrorMessage"] = "The rating could not be saved.";
            }

            return RedirectToAction("Details", "Game", new { id = model.GameId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int gameId)
        {
            if (gameId <= 0)
            {
                TempData["ErrorMessage"] = "Invalid game ID.";

                return RedirectToAction("List", "Game");
            }

            string? userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            bool isSuccessful = await userGameRatingService.RemoveRatingAsync(userId, gameId);

            if (isSuccessful)
            {
                TempData["SuccessMessage"] = "Your rating has been removed!";
            }
            else
            {
                TempData["ErrorMessage"] = "The rating could not be removed.";
            }

            return RedirectToAction("Details", "Game", new { id = gameId });
        }
    }
}