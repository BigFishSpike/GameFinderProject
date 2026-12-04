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
        private readonly IUserGameToPlayNextService userGameToPlayNextService;
        private readonly IUserPlayedGameService userPlayedGameService;
        public UserGameLibraryController(IUserGameLibraryService userGameLibraryService, IUserGameToPlayNextService userGameToPlayNextService, IUserPlayedGameService userPlayedGameService)
        {
            this.userGameLibraryService = userGameLibraryService;
            this.userGameToPlayNextService = userGameToPlayNextService;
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

            IEnumerable<GameDto> userGames = await userGameLibraryService
                .GetUserLibraryAsync(userId);

            IEnumerable<GameDto> gamesToPlayNext = await userGameToPlayNextService
                .GetGamesToPlayNextAsync(userId);

            HashSet<int> playNextGameIds = gamesToPlayNext
                .Select(game => game.Id)
                .ToHashSet();

            IEnumerable<GameDto> playedGames = await userPlayedGameService
                .GetUserPlayedGamesAsync(userId);

            HashSet<int> playedGameIds = playedGames
                .Select(game => game.Id)
                .ToHashSet();

            UserGameLibraryViewModel libraryViewModel = new UserGameLibraryViewModel
            { 
                Games = userGames
                .Select(game => new GameListViewModel
                {
                    Id = game.Id,
                    Name = game.Name,
                    ImageUrl = game.ImageUrl,
                    GenreName = game.GenreName,
                    ShowGenre = true,
                    IsFavourite = game.IsFavourite,
                    IsInPlayNext = playNextGameIds.Contains(game.Id),
                    IsPlayed = playedGameIds.Contains(game.Id)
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

            await userGameLibraryService.AddGameToLibraryAsync(userId, gameId);

            TempData["SuccessMessage"] = "The game has been added to your Library!";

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
                        ShowGenre = true,
                        IsFavourite = game.IsFavourite,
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
                bool isFavourite = (await userGameLibraryService
                    .GetFavouriteGamesAsync(userId))
                    .Any(game => game.Id == gameId);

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
                TempData["ErrorMessage"] = "The game could not be added to Favourites. Please try again.";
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
                TempData["SuccessMessage"] = "The game has been removed from your Library.";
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
