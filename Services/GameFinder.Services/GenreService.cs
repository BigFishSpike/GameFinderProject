namespace GameFinder.Services
{
    using Data;
    using Data.Models;
    using Services.DTOs;
    using Services.Interfaces;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;

    public class GenreService : IGenreService
    {

        private readonly GameFinderDbContext dbContext;
        private readonly ILogger<GenreService> logger;

        public GenreService(GameFinderDbContext dbContext, ILogger<GenreService> logger)
        {
            this.dbContext = dbContext;
            this.logger = logger;
        }

        public async Task<PagedResultDto<GenreDto>> GenresGetList(int page, int pageSize)
        {
            int totalItems = await dbContext.Genres.CountAsync();

            List<GenreDto> genres = await dbContext.Genres
                .OrderBy(g => g.Id)
                .ThenBy(g => g.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(g => new GenreDto()
                {
                    Id = g.Id,
                    Name = g.Name,
                    ImageUrl = g.ImageUrl,
                })
                .ToListAsync();

            logger.LogDebug("Retrieved {GenreCount} genres on page {Page}.", genres.Count, page);

            return new PagedResultDto<GenreDto>
            {
                Items = genres,
                CurrentPage = page,
                PageSize = pageSize,
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
            };
        }

        public async Task<GenreDetailsDto?> GenreGetDetails(int id)
        {
            
            GenreDetailsDto? genre = await dbContext.Genres
                .Where(g => g.Id == id)
                .Select(g => new GenreDetailsDto
                {
                    Id = g.Id,
                    Name = g.Name,
                    ImageUrl = g.ImageUrl,
                    Description = g.Description,
                    CreatedByUserId = g.CreatedByUserId,

                    Games = g.Games
                    .OrderBy(ga => ga.Name)
                    .Select(ga => new GameDto()
                    {
                        Id = ga.Id,
                        Name = ga.Name,
                        ImageUrl = ga.ImageUrl,
                        GenreName = g.Name,

                        AverageRating = dbContext.UserGameRatings
                        .Where(r => r.GameId == ga.Id)
                        .Select(r => (decimal?)r.Rating)
                        .Average(),

                        RatingCount = dbContext.UserGameRatings
                        .Count(r => r.GameId == ga.Id)
                    })
                    .ToList()
                })
                .SingleOrDefaultAsync();

            if (genre == null)
            {
                LogGenreNotFound(id, "retrieve");
            }

            return genre;

        }

        public async Task<int> GenreAdd(GenreAddDto genreDto)
        {
            
            bool nameExists = await dbContext.Genres.AnyAsync(g => g.Name == genreDto.Name);

            if (nameExists)
            {
                logger.LogWarning("Genre creation was rejected because the name {GenreName} already exists.",genreDto.Name);

                return 0;
            }


            Genre genre = new Genre
            {
                Name = genreDto.Name,
                Description = genreDto.Description,
                ImageUrl = genreDto.ImageUrl,
                CreatedByUserId = genreDto.CreatedByUserId
            };

            dbContext.Genres.Add(genre);

            await dbContext.SaveChangesAsync();

            logger.LogInformation("Genre {GenreName} (ID: {GenreId}) was created by user {UserId}.", genre.Name, genre.Id, genre.CreatedByUserId);

            return genre.Id;
        }

        public async Task<bool> GenreEdit(GenreEditDto genreDto, string userId, bool isAdmin)
        {
            Genre? genre = await dbContext.Genres.SingleOrDefaultAsync(g => g.Id == genreDto.Id);

            if (genre == null)
            {
                LogGenreNotFound(genreDto.Id, "update");
                return false;
            }

            if (genre.CreatedByUserId != userId && !isAdmin)
            {
                LogPermissionDenied(userId, genreDto.Id, "update");
                return false;
            }

            bool nameExists = await dbContext.Genres.AnyAsync(g => g.Name == genreDto.Name && g.Id != genreDto.Id);

            if (nameExists)
            {
                logger.LogWarning("Genre update was rejected because the name {GenreName} already exists.", genreDto.Name);

                return false;
            }

            genre.Name = genreDto.Name;
            genre.Description = genreDto.Description;
            genre.ImageUrl = genreDto.ImageUrl;

            await dbContext.SaveChangesAsync();

            logger.LogInformation("Genre {GenreName} (ID: {GenreId}) was updated by user {UserId}.", genre.Name, genre.Id, userId);

            return true;
        }

        public async Task<bool> GenreDelete(int id, string userId, int replacementGenreId, bool isAdmin)
        {
            Genre? genre = await dbContext.Genres
                .Include(g => g.Games)
                .SingleOrDefaultAsync(g => g.Id == id);

            if (genre == null)
            {
                LogGenreNotFound(id, "delete");
                return false;
            }

            if (genre.CreatedByUserId != userId && !isAdmin)
            {
                LogPermissionDenied(userId, id, "delete");
                return false;
            }

            if (id == replacementGenreId)
            {
                logger.LogWarning("Genre {GenreId} could not be deleted because it was selected as its own replacement.", id);
                return false;
            }

            Genre? replacementGenre = await dbContext.Genres.SingleOrDefaultAsync(g => g.Id == replacementGenreId);

            if (replacementGenre == null)
            {
                LogGenreNotFound(replacementGenreId, "get used as a replacement");
                return false;
            }

            foreach (Game game in genre.Games)
            {
                game.GenreId = replacementGenreId;
            }

            dbContext.Genres.Remove(genre);

            await dbContext.SaveChangesAsync();

            logger.LogInformation("Genre {GenreName} (ID: {GenreId}) was deleted by user {UserId}. Games were reassigned to genre {ReplacementGenreId}.",
                genre.Name, genre.Id, userId, replacementGenreId);

            return true;
        }

        public async Task<IEnumerable<GenreDto>> GenresGetAll()
        {
           List<GenreDto> genres = await dbContext.Genres
                .OrderBy(g => g.Id)
                .ThenBy(g => g.Name)
                .Select(g => new GenreDto()
                {
                    Id = g.Id,
                    Name = g.Name,
                    ImageUrl = g.ImageUrl,
                })
                .ToListAsync();
            
            logger.LogDebug("Retrieved all {GenreCount} genres.", genres.Count);

            return genres;
        }

        private void LogGenreNotFound(int genreId, string operation)
        {
            logger.LogWarning("Genre with ID {GenreId} did not {Operation} because it was not found.", genreId, operation);
        }

        private void LogPermissionDenied(string userId, int genreId, string operation)
        {
            logger.LogWarning("User {UserId} attempted to {Operation} genre with ID {GenreId} but did not have permission.", userId, operation, genreId);
        }
    }
    
}

