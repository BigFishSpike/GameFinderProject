namespace GameFinder.Controllers
{
    using Services.DTOs;
    using Services.Interfaces;
    using ViewModels.Game;
    using ViewModels.User;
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

            IEnumerable<GameDto> userGames = await userGameLibraryService
                .GetUserLibraryAsync(userId);

            UserGameLibraryViewModel libraryViewModel = new UserGameLibraryViewModel
            { 
                Games = userGames
                .Select(game => new GameListViewModel
                {
                    Id = game.Id,
                    Name = game.Name,
                    ImageUrl = game.ImageUrl,
                    GenreName = game.GenreName,
                    AverageRating = game.AverageRating,
                    RatingCount = game.RatingCount
                })
                .ToList(),
            };

            return View(libraryViewModel);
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

            bool added = await userGameLibraryService
                .AddGameToLibraryAsync(userId, gameId);

            if (added)
            {
                TempData["SuccessMessage"] = "The game has been added to your Library!";
            }
            else
            {
                TempData["ErrorMessage"] = "The game could not be added to your Library.";
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction("List", "Game");
        }

        [HttpGet]
        public async Task<IActionResult> Favourites()
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Challenge();
            }

            IEnumerable<GameDto> favouriteGames = await userGameLibraryService
                .GetFavouriteGamesAsync(userId);

            UserGameLibraryViewModel viewModel = new UserGameLibraryViewModel
            {
                Games = favouriteGames
                    .Select(game => new GameListViewModel
                    {
                        Id = game.Id,
                        Name = game.Name,
                        ImageUrl = game.ImageUrl,
                        GenreName = game.GenreName,
                        AverageRating = game.AverageRating,
                        RatingCount = game.RatingCount
                    })
                    .ToList(),
            };

            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFavourite([FromForm] int gameId, string? returnUrl)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Challenge();
            }

            bool updated = await userGameLibraryService
                .ToggleFavouriteAsync(userId, gameId);

            if (updated)
            {
                IEnumerable<GameDto> userLibrary = await userGameLibraryService
                    .GetUserLibraryAsync(userId);

                bool isFavourite = userLibrary
                    .Any(game => game.Id == gameId && game.IsFavourite);

                if (isFavourite)
                {
                    TempData["SuccessMessage"] = "Game added to Favourites!";
                }
                else
                {
                    TempData["SuccessMessage"] = "Game removed from Favourites!";
                }
            }
            else
            {
                TempData["ErrorMessage"] = "The favourite status could not be updated. Please try again.";
            }

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(Favourites));
        }


        [HttpGet]
        public async Task<IActionResult> RandomGame()
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Challenge();
            }

            List<GameDto> userGames = (await userGameLibraryService
                .GetUserLibraryAsync(userId))
                .ToList();

            if (userGames.Count == 0)
            {
                TempData["ErrorMessage"] = "Your games list is empty! Add some games first, and we'll pick a random one for you.";
                return RedirectToAction(nameof(List));
            }

            int randomIndex = Random.Shared.Next(userGames.Count);

            GameDto selectedGame = userGames[randomIndex];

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
                TempData["SuccessMessage"] = "The game has been removed from your Library, including its associated personal records.";
            }
            else
            {
                TempData["ErrorMessage"] = "The game could not be removed from your Library. It may no longer exist in your collection.";
            }

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(List));
        }
    }
}
