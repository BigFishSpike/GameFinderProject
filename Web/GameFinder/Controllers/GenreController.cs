namespace GameFinder.Controllers
{
    using Services.DTOs;
    using Services.Interfaces;
    using ViewModels.Game;
    using ViewModels.Genre;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using static Common.Constants.Roles;
    using static Common.Constants.ApplicationConstants;

    public class GenreController : BaseController
    {
        private readonly IGenreService genreService;
        private readonly IUserGameLibraryService userGameLibraryService;

        public GenreController(IGenreService genreService, IUserGameLibraryService userGameLibraryService)
        {
            this.genreService = genreService;
            this.userGameLibraryService = userGameLibraryService;
        }

        [HttpGet]
        public async Task<IActionResult> List(int page = 1)
        {
            if (page < 1)
            {
                page = 1;
            }

            PagedResultDto<GenreDto> pagedGenres = await genreService.GenresGetList(page, EntitiesPerPage);

            if (pagedGenres.TotalPages > 0 && page > pagedGenres.TotalPages)
            {
                return RedirectToAction(nameof(List), new {page = pagedGenres.TotalPages});
            }

            GenreListPageViewModel model = new GenreListPageViewModel
            {
                Genres = pagedGenres.Items
                .Select(g => new GenreListViewModel
                {
                    Id = g.Id,
                    Name = g.Name,
                    ImageUrl = g.ImageUrl
                })
                .ToList(),

                CurrentPage = pagedGenres.CurrentPage,
                TotalPages = pagedGenres.TotalPages,
                TotalItems = pagedGenres.TotalItems
            };

            return View(model);
        }

        [HttpGet]
        public async Task <IActionResult> Details([FromRoute]int? id)
        {
            if (!id.HasValue || id.Value <= 0)
            {
                TempData["ErrorMessage"] = "Invalid genre ID. Please select a genre.";
                
                return RedirectToAction(nameof(List));
            }
            
            GenreDetailsDto? genreDetailsDto = await genreService
                .GenreGetDetails(id.Value);           

            if (genreDetailsDto == null)
            {
                TempData["ErrorMessage"] = "Genre not found. Please select another genre."; 
                
                return RedirectToAction(nameof(List));

            }
            string? userId = GetUserId();

            bool isOwner = !string.IsNullOrWhiteSpace(userId) && genreDetailsDto.CreatedByUserId == userId;

            HashSet<int> favouriteGameIds = new HashSet<int>();

            if (userId != null)
            {
                IEnumerable<GameDto> favourites = await userGameLibraryService.GetUserLibraryAsync(userId);

                favouriteGameIds = favourites
                    .Select(g => g.Id)
                    .ToHashSet();
            }

            GenreDetailsViewModel? genreDetailsViewModel = new GenreDetailsViewModel
            {
                Id = genreDetailsDto.Id,
                Name = genreDetailsDto.Name,
                Description = genreDetailsDto.Description,
                ImageUrl = genreDetailsDto.ImageUrl,
                IsOwner = isOwner,

                Games = genreDetailsDto.Games
                .Select(gm => new GameListViewModel
                {
                    Id = gm.Id,
                    Name = gm.Name,
                    ImageUrl = gm.ImageUrl,
                    ShowGenre = false,
                    IsFavourite = favouriteGameIds.Contains(gm.Id),
                })
                .ToList()
            };

            return View(genreDetailsViewModel);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(GenreAddViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string? userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            GenreAddDto genreDto = new GenreAddDto
            {
                Name = model.Name.Trim(),
                Description = model.Description,
                ImageUrl = model.ImageUrl,
                CreatedByUserId = userId,
            };

            int genreId = await genreService.GenreAdd(genreDto);

            if (genreId == 0)
            {
                ModelState.AddModelError(nameof(model.Name), "A genre with this name already exists.");

                return View(model);
            }

            TempData["SuccessMessage"] = "Genre created successfully!";

            return RedirectToAction(nameof(List));

        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int? id)
        {
            if (!id.HasValue || id.Value <= 0)
            {
                TempData["ErrorMessage"] = "Invalid genre ID. Please try again.";
                return RedirectToAction(nameof(List));
            }

            GenreDetailsDto? genre = await genreService.GenreGetDetails(id.Value);

            if (genre == null)
            {
                TempData["ErrorMessage"] = "Sorry, but the requested genre could not be found.";
                return RedirectToAction(nameof(List));
            }

            string? userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            bool isAdmin = User.IsInRole(Administrator);
            bool isOwner = genre.CreatedByUserId == userId;

            if (!isOwner && !isAdmin)
            {
                TempData["ErrorMessage"] = "You don't have permission to edit this genre.";
                return RedirectToAction(nameof(List));
            }

            GenreEditViewModel model = new GenreEditViewModel()
            {
                Id = genre.Id,
                Name = genre.Name,
                Description = genre.Description,
                ImageUrl = genre.ImageUrl
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(GenreEditViewModel model)
        {
            string? userId = GetUserId();
            bool isAdmin = User.IsInRole(Administrator);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            GenreEditDto genreDto = new GenreEditDto()
            {
                Id = model.Id,
                Name = model.Name,
                Description = model.Description,
                ImageUrl = model.ImageUrl
            };

            bool edited = await genreService.GenreEdit(genreDto, userId, isAdmin);

            if (!edited)
            {
                TempData["ErrorMessage"] = "The genre could not be edited. Please check for duplicate genre.";

                return RedirectToAction(nameof(List));
            }

            TempData["SuccessMessage"] = "Genre edited successfully.";

            return RedirectToAction(nameof(Details), new { id = model.Id });

        }

        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int? id)
        {
            if (!id.HasValue || id.Value <= 0)
            {
                TempData["ErrorMessage"] = "Invalid genre ID; please enter a valid ID.";

                return RedirectToAction(nameof(List));
            }

            GenreDetailsDto? genre = await genreService
                .GenreGetDetails(id.Value);

            if (genre == null)
            {
                TempData["ErrorMessage"] = "Genre not found; please enter a valid Genre.";
                return RedirectToAction(nameof(List));
            }

            string? userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            bool isAdmin = User.IsInRole(Administrator);
            bool isOwner = genre.CreatedByUserId == userId;

            if (!isOwner && !isAdmin)
            {
                TempData["ErrorMessage"] = "Sorry, you don't have permission to delete this genre.";
                return RedirectToAction(nameof(List));
            }

            IEnumerable<GenreDto> genres = await genreService.GenresGetAll();

            GenreDeleteViewModel model = new GenreDeleteViewModel
            {
                Id = genre.Id,
                Name = genre.Name,
                ReplacementGenre = genres
                .Where(g => g.Id != genre.Id)
                .Select(g => new SelectListItem
                {
                    Value = g.Id.ToString(),
                    Text = g.Name
                })
                .ToList()

            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(GenreDeleteViewModel model)
        {
            string? userId = GetUserId();
            bool isAdmin = User.IsInRole(Administrator);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                await PopulateReplacementGenre(model);

                return View(model);
            }

            bool deleted = await genreService.GenreDelete(model.Id, userId, model.ReplacementGenreId, isAdmin);

            if (!deleted)
            {
                TempData["ErrorMessage"] = "Sorry, action denied; either the genre doesn't exist or you do not have permission to delete it.";

                return RedirectToAction(nameof(List));
            }

            TempData["SuccessMessage"] = "Genre deleted successfully!";

            return RedirectToAction(nameof(List));
        }

        private async Task PopulateReplacementGenre(GenreDeleteViewModel model)
        {
            IEnumerable<GenreDto> genres = await genreService.GenresGetAll();

            model.ReplacementGenre = genres
                .Where(g => g.Id != model.Id)
                .Select(g => new SelectListItem
                {
                    Value = g.Id.ToString(),
                    Text = g.Name
                })
                .ToList();
        }
    }
}
