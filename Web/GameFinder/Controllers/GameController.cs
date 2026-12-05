namespace GameFinder.Controllers
{
    using static Common.Constants.ApplicationConstants;
    using Data.Models.Enums;
    using Services.DTOs;
    using Services.Interfaces;
    using ViewModels.Game;
    using ViewModels.Genre;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using static Common.Constants.Roles;

    public class GameController : BaseController
    {
        private readonly IGameService gameService;
        private readonly IGenreService genreService;
        private readonly IUserGameLibraryService userGameLibraryService;
        private readonly IUserGameToPlayNextService userGameToPlayNextService;
        private readonly IUserPlayedGameService userPlayedGameService;
        private readonly IUserGameRatingService userGameRatingService;

        public GameController(IGameService gameService, 
            IGenreService genreService,
            IUserGameLibraryService userGameLibraryService, 
            IUserGameToPlayNextService userGameToPlayNextService, 
            IUserPlayedGameService userPlayedGameService,
            IUserGameRatingService userGameRatingService)
        {
            this.gameService = gameService;
            this.genreService = genreService;
            this.userGameLibraryService = userGameLibraryService;
            this.userGameToPlayNextService = userGameToPlayNextService;
            this.userPlayedGameService = userPlayedGameService;
            this.userGameRatingService = userGameRatingService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> List(int page = 1)
        {
            if (page < 1)
            {
                page = 1;
            }

            PagedResultDto<GameDto> pagedGames = await gameService.GetGamesList(page, EntitiesPerPage);

            GameListPageViewModel model = new GameListPageViewModel
            {
                Games = pagedGames.Items
                .Select(g => new GameListViewModel
                {
                    Id = g.Id,
                    Name = g.Name,
                    ImageUrl = g.ImageUrl,
                    GenreName = g.GenreName,
                    AverageRating = g.AverageRating,
                    RatingCount = g.RatingCount
                })
                .ToList(),

                CurrentPage = pagedGames.CurrentPage,
                TotalPages = pagedGames.TotalPages,
                TotalItems = pagedGames.TotalItems
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details([FromRoute]int? id)
        {
            if (!id.HasValue || id.Value <= 0)
            {
                TempData["ErrorMessage"] = "Invalid game ID. Please select a game.";

                return RedirectToAction(nameof(List));
            }

            GameDetailsDto? gameDetailsDto = await gameService
                .GetGameDetails(id.Value);

            if (gameDetailsDto == null)
            {
                TempData["ErrorMessage"] = "Game not found. Please select another game.";
                
                return RedirectToAction(nameof(List));
            }

            string? userId = GetUserId();
            int? userRating = null;

            bool isInLibrary = false;
            bool isInPlayNext = false;
            bool isPlayed = false;
            bool isFavourite = false;

            if (!string.IsNullOrWhiteSpace(userId))
            {
                isInLibrary = await userGameLibraryService
                    .IsInLibraryAsync(userId, gameDetailsDto.Id);

                if (isInLibrary)
                {
                    isInPlayNext = await userGameToPlayNextService
                        .IsGameToPlayNextAsync(userId, gameDetailsDto.Id);

                    isPlayed = await userPlayedGameService
                        .IsPlayedAsync(userId, gameDetailsDto.Id);

                    userRating = await userGameRatingService
                        .GetUserGameRatingAsync(userId, gameDetailsDto.Id);

                    IEnumerable<GameDto> userLibrary = await userGameLibraryService
                        .GetUserLibraryAsync(userId);

                    isFavourite = userLibrary
                        .Any(game => game.Id == gameDetailsDto.Id && game.IsFavourite);
                }
            }

            bool isOwner = !string.IsNullOrWhiteSpace(userId)
                && gameDetailsDto.CreatedByUserId == userId;

            GameDetailsViewModel gameDetailsViewModel = new GameDetailsViewModel()
            {
                Id = gameDetailsDto.Id,
                Name = gameDetailsDto.Name,
                Description = gameDetailsDto.Description,
                Difficulties = gameDetailsDto.Difficulties,
                PlayerOptions = gameDetailsDto.PlayerOptions,
                GenreName = gameDetailsDto.GenreName,
                Modes = gameDetailsDto.Modes,
                ImageUrl = gameDetailsDto.ImageUrl,
                ReleaseDate = gameDetailsDto.ReleaseDate,
                IsOwner = isOwner,
                IsInLibrary = isInLibrary,
                IsInPlayNext = isInPlayNext,
                IsPlayed = isPlayed,
                UserRating = userRating,
                AverageRating = gameDetailsDto.AverageRating,
                RatingCount = gameDetailsDto.RatingCount,
                IsFavourite = isFavourite
            };


            return View(gameDetailsViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Search()
        {
            GameSearchViewModel gameModel = new GameSearchViewModel();

            gameModel.Genres = await GetGenres();

            return View(gameModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Search(GameSearchViewModel gameModel, int page = 1)
        {
            if (!ModelState.IsValid)
            {
                gameModel.Genres = await GetGenres();

                return View(gameModel);
            }

            if (page < 1)
            {
                page = 1;
            }

            gameModel.Searched = true;

            GameFindDto userRequests = new GameFindDto
            {
                Genre = gameModel.Genre,
                Mode = gameModel.Mode,
                PlayerOptions = gameModel.PlayerOption,
                Difficulty = gameModel.Difficulty,
            };

            PagedResultDto<GameDto> pagedGames = await gameService
                .FindGames(userRequests, page,EntitiesPerPage);

            if (pagedGames.TotalPages > 0 && page > pagedGames.TotalPages)
            {
                page = pagedGames.TotalPages;

                pagedGames = await gameService.FindGames(userRequests, page, EntitiesPerPage);
            }

            gameModel.Games = pagedGames.Items
                .Select(g => new GameListViewModel
                {
                    Id = g.Id,
                    Name = g.Name,
                    ImageUrl = g.ImageUrl,
                    GenreName = g.GenreName,
                    AverageRating = g.AverageRating,
                    RatingCount = g.RatingCount
                })
                .ToList();

            gameModel.CurrentPage = pagedGames.CurrentPage;
            gameModel.TotalPages = pagedGames.TotalPages;
            gameModel.TotalItems = pagedGames.TotalItems;

            gameModel.Genres = await GetGenres();

            return View(gameModel);
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {
            GameAddViewModel model = new GameAddViewModel();

            model.Genres = await GetGenres();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(GameAddViewModel model)
        {
            model.Genres = await GetGenres();

            if (!model.Genres.Any(g => g.Id == model.GenreId))
            {
                ModelState.AddModelError(nameof(model.GenreId), "Please select a valid genre.");
            }

            if (model.Difficulties.Any(d => !Enum.IsDefined(typeof(Difficulty), d)))
            {
                ModelState.AddModelError(nameof(model.Difficulties), "One or more selected difficulties are invalid.");
            }

            if (model.PlayerOptions.Any(po => !Enum.IsDefined(typeof(PlayerOption), po)))
            {
                ModelState.AddModelError(nameof(model.PlayerOptions), "One or more selected player options are invalid.");
            }

            if (model.Modes.Any(m => !Enum.IsDefined(typeof(Mode), m)))
            {
                ModelState.AddModelError(nameof(model.Modes), "One or more selected game modes are invalid.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string? userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            GameAddDto gameDto = new GameAddDto
            {
                Name = model.Name,
                Description = model.Description,
                ImageUrl = model.ImageUrl,
                ReleaseDate = model.ReleaseDate,
                GenreId = model.GenreId,
                CreatedByUser = userId,

                Difficulties = model.Difficulties
                .Select(d => (Difficulty)d)
                .Distinct()
                .ToList(),

                PlayerOptions = model.PlayerOptions
                .Select(p => (PlayerOption)p)
                .Distinct()
                .ToList(),

                Modes = model.Modes
                .Select(m => (Mode)m)
                .Distinct()
                .ToList()
            };

            int gameId = await gameService.AddGame(gameDto);

            return RedirectToAction(nameof(Details), new { id = gameId });
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int? id)
        {
            if (!id.HasValue || id.Value <= 0)
            {
                TempData["ErrorMessage"] = "Invalid game ID. Please select a game.";

                return RedirectToAction(nameof(List));
            }

            GameDetailsDto? game = await gameService.GetGameDetails(id.Value);

            if (game == null)
            {
                TempData["ErrorMessage"] = "No game was found with this ID. Please select another game.";

                return RedirectToAction(nameof(List));
            }

            string? userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            bool isAdmin = User.IsInRole(Administrator);
            bool isOwner = game.CreatedByUserId == userId;

            if (!isOwner && !isAdmin)
            {
                TempData["ErrorMessage"] = "Sorry, you don't have permission to edit this game.";

                return RedirectToAction(nameof(List));
            }

            GameEditViewModel model = new GameEditViewModel
            {
                Id = game.Id,
                Name = game.Name,
                Description = game.Description,
                ImageUrl = game.ImageUrl,
                ReleaseDate = game.ReleaseDate,
                GenreId = game.GenreId,

                Difficulties = game.Difficulties
                .Select(difficulty => (int)difficulty)
                .ToList(),

                PlayerOptions = game.PlayerOptions
                .Select(playerOption => (int)playerOption)
                .ToList(),

                Modes = game.Modes
                .Select(mode => (int)mode)
                .ToList(),

                Genres = await GetGenres()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int? id, GameEditViewModel model)
        {
            if (!id.HasValue || id.Value <= 0 || id.Value != model.Id)
            {
                ModelState.AddModelError(string.Empty, "The game ID is invalid.");

                model.Genres = await GetGenres();

                return View(model);
            }

            model.Genres = await GetGenres();

            bool genreExists = model.Genres.Any(g => g.Id == model.GenreId);

            if (!genreExists)
            {
                ModelState.AddModelError(nameof(model.GenreId), "Please select a valid genre.");
            }

            foreach (int difficulty in model.Difficulties)
            {
                if (!Enum.IsDefined(typeof(Difficulty), difficulty))
                {
                    ModelState.AddModelError(nameof(model.Difficulties), "Invalid difficulty selected.");
                    break;
                }
            }

            foreach (int mode in model.Modes)
            {
                if (!Enum.IsDefined(typeof(Mode), mode))
                {
                    ModelState.AddModelError(nameof(model.Modes), "Invalid game mode selected.");
                    break;
                }
            }

            foreach (int playerOption in model.PlayerOptions)
            {
                if (!Enum.IsDefined(typeof(PlayerOption), playerOption))
                {
                    ModelState.AddModelError(nameof(model.PlayerOptions), "Invalid player option selected.");
                    break;
                }
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            GameUpdateDto updateGameDto = new GameUpdateDto
            {
                Id = model.Id,
                Name = model.Name,
                Description = model.Description,
                ImageUrl = model.ImageUrl,
                ReleaseDate = model.ReleaseDate,
                GenreId = model.GenreId,

                Difficulties = model.Difficulties
                .Select(difficulty => (Difficulty)difficulty)
                .ToList(),

                Modes = model.Modes
                .Select(mode => (Mode)mode)
                .ToList(),

                PlayerOptions = model.PlayerOptions
                .Select(playerOption => (PlayerOption)playerOption)
                .ToList()
            };

            string? userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            bool isAdmin = User.IsInRole(Administrator);

            bool updated = await gameService.UpdateGame(updateGameDto, userId, isAdmin);

            if (!updated)
            {
                TempData["ErrorMessage"] ="The game could not be found, or you don't have permission to edit it.";

                return RedirectToAction(nameof(List));
            }

            return RedirectToAction(nameof(Details), new { id = model.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int? id)
        {
            if (!id.HasValue || id.Value <= 0)
            {
                TempData["ErrorMessage"] = "Invalid ID entered. Please try again.";
                return RedirectToAction(nameof(List));
            }

            GameDetailsDto? game = await gameService.GetGameDetails(id.Value);

            if (game == null)
            {
                TempData["ErrorMessage"] = "The game could not be found. Please try again.";
                return RedirectToAction(nameof(List));
            }

            string? userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            bool isAdmin = User.IsInRole(Administrator);
            bool isOwner = game.CreatedByUserId == userId;

            if (!isOwner && !isAdmin)
            {
                TempData["ErrorMessage"] = "Sorry, you don't have permission to delete this game.";
                return RedirectToAction(nameof(List));
            }

            GameDeleteViewModel model = new GameDeleteViewModel
            {
                Id = game.Id,
                Name = game.Name,
                ImageUrl = game.ImageUrl,
            };

            return View(model);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed([FromForm] int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid game ID.";
                return RedirectToAction(nameof(List));
            }

            string? userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            bool isAdmin = User.IsInRole(Administrator);

            bool deleted = await gameService.DeleteGame(id, userId, isAdmin);

            if (!deleted)
            {
                TempData["ErrorMessage"] = "Action unsuccessful; game may not exist, or you may not have permission to delete it.";
                return RedirectToAction(nameof(List));
            }

            TempData["SuccessMessage"] = "Game deleted successfully!";
            return RedirectToAction(nameof(List));
        }


        private async Task<List<GenreListViewModel>> GetGenres()
        {
            IEnumerable<GenreDto> genres = await genreService.GenresGetAll();

            return genres.Select(g => new GenreListViewModel
            {
                Id = g.Id,
                Name = g.Name,
            })
                .ToList();
        }

    }
}
