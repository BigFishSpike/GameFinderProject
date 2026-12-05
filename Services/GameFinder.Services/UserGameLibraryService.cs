namespace GameFinder.Services
{
    using GameFinder.Data;
    using GameFinder.Data.Models;
    using GameFinder.Services.DTOs;
    using GameFinder.Services.Interfaces;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;

    public class UserGameLibraryService : IUserGameLibraryService
    {
        private readonly GameFinderDbContext dbContext;
        private readonly ILogger<UserGameLibraryService> logger;

        public UserGameLibraryService(GameFinderDbContext dbContext, ILogger<UserGameLibraryService> logger)
        {
            this.dbContext = dbContext;
            this.logger = logger;
        }

        public async Task<IEnumerable<GameDto>> GetUserLibraryAsync(string userId)
        {
            List<GameDto> libraryGames = await dbContext.UserGameLibrary
                .Where(ugl => ugl.UserId == userId)
                .OrderBy(ugl => ugl.Game.Name)
                .Select(ugl => new GameDto
                {
                    Id = ugl.Game.Id,
                    Name = ugl.Game.Name,
                    ImageUrl = ugl.Game.ImageUrl,
                    GenreName = ugl.Game.Genre.Name,
                    IsFavourite = ugl.IsFavourite,

                    AverageRating = dbContext.UserGameRatings
                    .Where(r => r.GameId == ugl.Game.Id)
                    .Select(r => (decimal?)r.Rating)
                    .Average(),

                    RatingCount = dbContext.UserGameRatings
                    .Count(r => r.GameId == ugl.Game.Id)
                })
                .ToListAsync();

            logger.LogDebug("Retrieved {GameCount} games in the library of user {UserId}.", libraryGames.Count, userId);

            return libraryGames;
        }

        public async Task<bool> AddGameToLibraryAsync(string userId, int gameId)
        {
            if (string.IsNullOrWhiteSpace(userId) || gameId <= 0)
            {
                logger.LogWarning("Invalid user ID or game ID supplied when adding a game to the library.");

                return false;
            }

            bool alreadyAdded = await dbContext.UserGameLibrary
                .AnyAsync(ugl => ugl.UserId == userId && ugl.GameId == gameId);

            if (alreadyAdded)
            {
                logger.LogWarning("User {UserId} attempted to add game {GameId} to library, but it was already there.", userId, gameId);

                return false;
            }

            bool validUser = await dbContext.Users
                .AnyAsync(user => user.Id == userId);

            bool validGame = await dbContext.Games
                .AnyAsync(game => game.Id == gameId);

            if (!validUser)
            {
                logger.LogWarning("User {UserId} could not add game {GameId} to library because the user does not exist.", userId, gameId);

                return false;
            }

            if (!validGame)
            {
                logger.LogWarning("User {UserId} could not add game {GameId} to library because the game does not exist.", userId, gameId);

                return false;
            }

            UserGameLibrary newGame = new UserGameLibrary
            {
                UserId = userId,
                GameId = gameId,
                IsFavourite = false
            };

            await dbContext.UserGameLibrary.AddAsync(newGame);
            await dbContext.SaveChangesAsync();

            logger.LogInformation("User {UserId} added game {GameId} to library.", userId, gameId);

            return true;
        }

        public async Task<bool> IsInLibraryAsync(string userId, int gameId)
        {
            if (string.IsNullOrWhiteSpace(userId) || gameId <= 0)
            {
                return false;
            }

            bool isInLibrary = await dbContext.UserGameLibrary
                .AnyAsync(ugl => ugl.UserId == userId && ugl.GameId == gameId);

            logger.LogDebug("Checked whether game {GameId} is in library for user {UserId}. Result: {IsInLibrary}.", gameId, userId, isInLibrary);

            return isInLibrary;
        }

        public async Task<bool> RemoveFromLibraryAsync(string userId, int gameId)
        {
            if (string.IsNullOrWhiteSpace(userId) || gameId <= 0)
            {
                logger.LogWarning("Invalid user ID or game ID supplied when attempting to remove a game from the library.");

                return false;
            }

            UserGameLibrary? game = await dbContext.UserGameLibrary
                .FirstOrDefaultAsync(uf => uf.UserId == userId && uf.GameId == gameId);

            if (game == null)
            {
                logger.LogWarning("User {UserId} attempted to remove game {GameId} from library, but it was not found.", userId, gameId);

                return false;
            }

            List<UserPlayedGame> playedGames = await dbContext.UserPlayedGames
                .Where(pg => pg.UserId == userId && pg.GameId == gameId)
                .ToListAsync();

            List<UserGameToPlayNext> gamesToPlayNext = await dbContext.UserGameToPlayNext
                .Where(g => g.UserId == userId && g.GameId == gameId)
                .ToListAsync();

            List<UserGameRating> ratings = await dbContext.UserGameRatings
                .Where(r => r.UserId == userId && r.GameId == gameId)
                .ToListAsync();

            dbContext.UserPlayedGames.RemoveRange(playedGames);
            dbContext.UserGameToPlayNext.RemoveRange(gamesToPlayNext);
            dbContext.UserGameRatings.RemoveRange(ratings);
            dbContext.UserGameLibrary.Remove(game);

            await dbContext.SaveChangesAsync();

            logger.LogInformation("User {UserId} removed game {GameId} from library, including its associated personal records.", userId, gameId);

            return true;
        }

        public async Task<IEnumerable<GameDto>> GetFavouriteGamesAsync(string userId)
        {
            List<GameDto> favouriteGames = await dbContext.UserGameLibrary
                .Where(uf => uf.UserId == userId && uf.IsFavourite)
                .OrderBy(uf => uf.Game.Name)
                .Select(uf => new GameDto
                {
                    Id = uf.Game.Id,
                    Name = uf.Game.Name,
                    ImageUrl = uf.Game.ImageUrl,
                    GenreName = uf.Game.Genre.Name,

                    AverageRating = dbContext.UserGameRatings
                    .Where(r => r.GameId == uf.Game.Id)
                    .Select(r => (decimal?)r.Rating)
                    .Average(),

                    RatingCount = dbContext.UserGameRatings
                    .Count(r => r.GameId == uf.Game.Id)
                })
                .ToListAsync();

            logger.LogDebug("Retrieved {FavouriteCount} favourite games for user {UserId}.", favouriteGames.Count, userId);

            return favouriteGames;
        }

        public async Task<bool> ToggleFavouriteAsync(string userId, int gameId)
        {
            if (string.IsNullOrWhiteSpace(userId) || gameId <= 0)
            {
                logger.LogWarning("Invalid user ID or game ID supplied when toggling favourite status.");

                return false;
            }

            UserGameLibrary? libraryEntry = await dbContext.UserGameLibrary
                .FirstOrDefaultAsync(uf => uf.UserId == userId && uf.GameId == gameId);

            if (libraryEntry == null)
            {
                logger.LogWarning("User {UserId} attempted to change favourite status for game {GameId}, but the game is not in their library.",userId, gameId);

                return false;
            }

            libraryEntry.IsFavourite = !libraryEntry.IsFavourite;

            await dbContext.SaveChangesAsync();

            logger.LogInformation("User {UserId} changed favourite status for game {GameId} to {IsFavourite}.", userId, gameId, libraryEntry.IsFavourite);

            return true;
        }
    }
}

