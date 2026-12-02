namespace GameFinder.Controllers
{
    using GameFinder.Services.DTOs;
    using GameFinder.Services.Interfaces;
    using GameFinder.ViewModels.Error;
    using GameFinder.ViewModels.Game;
    using GameFinder.ViewModels.Genre;
    using GameFinder.ViewModels.Home;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    public class HomeController : BaseController
    {
        private readonly IGameService gameService;
        private readonly IGenreService genreService;
        private readonly IUserFavouriteService userFavouriteService;


        public HomeController(IGameService gameService, IGenreService genreService, IUserFavouriteService userFavouriteService)
        {
            this.gameService = gameService;
            this.genreService = genreService;
            this.userFavouriteService = userFavouriteService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            PagedResultDto<GameDto> games = await gameService.GetGamesList(1, 6);

            HomeViewModel model = new HomeViewModel
            {
                FeaturedGames = games.Items
                    .Select(g => new GameListViewModel
                    {
                        Id = g.Id,
                        Name = g.Name,
                        ImageUrl = g.ImageUrl,
                        GenreName = g.GenreName
                    })
                    .ToList()
            }; 
            
            IEnumerable<GenreDto> genres = await genreService.GenresGetAll();

            model.FeaturedGenres = genres
                .Select(g => new GenreListViewModel
                {
                    Id = g.Id,
                    Name = g.Name,
                    ImageUrl = g.ImageUrl
                })
                .Take(5)
                .ToList();

            string? userId = GetUserId();

            if (userId != null)
            {
                IEnumerable<GameDto> favourites = await userFavouriteService.GetUserFavouritesAsync(userId);

                model.UserFavouriteGames = favourites
                    .Select(g => new GameListViewModel
                    {
                        Id = g.Id,
                        Name = g.Name,
                        ImageUrl = g.ImageUrl,
                        GenreName = g.GenreName
                    })
                    .ToList();
            }

            return View(model);
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            ServerErrorViewModel model = new ServerErrorViewModel
            {
                RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier
            };

            return View("Error", model);
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult NotFoundPage(int statusCode)
        {
            if (statusCode != 404)
            {
                return StatusCode(statusCode);
            }

            return View("NotFound");
        }
        [AllowAnonymous]
        public IActionResult TestServerError()
        {
            throw new Exception("This is a test exception.");
        }
    }
}

