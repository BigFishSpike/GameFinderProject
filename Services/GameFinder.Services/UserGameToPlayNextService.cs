namespace GameFinder.Services
{
    using GameFinder.Data;
    using GameFinder.Data.Models;
    using GameFinder.Services.DTOs;
    using GameFinder.Services.Interfaces;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;

    public class UserGameToPlayNextService : IUserGameToPlayNextService
    {
        private readonly GameFinderDbContext dbContext;
        private readonly ILogger<UserGameToPlayNextService> logger;

        public UserGameToPlayNextService(GameFinderDbContext dbContext, ILogger<UserGameToPlayNextService> logger)
        {
            this.dbContext = dbContext;
            this.logger = logger;
        }

        public async Task<IEnumerable<GameDto>> GetGamesToPlayNextAsync(string userId)
        {
            List<GameDto> games = await dbContext.UserGameToPlayNext
                .Where(ug => ug.UserId == userId)
                .OrderBy(ug => ug.Game.Name)
                .Select(ug => new GameDto
                {
                    Id = ug.Game.Id,
                    Name = ug.Game.Name,
                    ImageUrl = ug.Game.ImageUrl,
                    GenreName = ug.Game.Genre.Name,

                    AverageRating = dbContext.UserGameRatings
                    .Where(r => r.GameId == ug.Game.Id)
                    .Select(r => (decimal?)r.Rating)
                    .Average(),

                    RatingCount = dbContext.UserGameRatings
                    .Count(r => r.GameId == ug.Game.Id)
                })
                .ToListAsync();

            logger.LogInformation("Retrieved {Count} games to play next for user {UserId}.", games.Count, userId);

            return games;
        }

        public async Task<bool> AddGameToPlayNextAsync(string userId, int gameId)
        {
            if (string.IsNullOrWhiteSpace(userId) || gameId <= 0)
            {
                return false;
            }

            bool alreadyExists = await dbContext.UserGameToPlayNext.AnyAsync(ug => ug.UserId == userId && ug.GameId == gameId);

            if (alreadyExists)
            {
                logger.LogWarning("Game {GameId} is already in the play-next list of user {UserId}.", gameId, userId);

                return false;
            }

            bool userExists = await dbContext.Users.AnyAsync(u => u.Id == userId);

            if (!userExists)
            {
                return false;
            }

            bool gameExists = await dbContext.Games.AnyAsync(g => g.Id == gameId);

            if (!gameExists)
            {
                return false;
            }

            bool isInLibrary = await dbContext.UserGameLibrary
                .AnyAsync(ugl => ugl.UserId == userId && ugl.GameId == gameId);

            if (!isInLibrary)
            {
                logger.LogWarning("User {UserId} attempted to add game {GameId} to Play Next without having it in their library.", userId, gameId);

                return false;
            }


            UserGameToPlayNext entry = new UserGameToPlayNext
            {
                UserId = userId,
                GameId = gameId
            };

            await dbContext.UserGameToPlayNext.AddAsync(entry);
            await dbContext.SaveChangesAsync();

            logger.LogInformation("Added game {GameId} to the play-next list of user {UserId}.", gameId, userId);

            return true;
        }

        public async Task<bool> IsGameToPlayNextAsync(string userId, int gameId)
        {
            if (string.IsNullOrWhiteSpace(userId) || gameId <= 0)
            {
                return false;
            }

            bool isInPlayNext = await dbContext.UserGameToPlayNext.AnyAsync(ug => ug.UserId == userId && ug.GameId == gameId);

            return isInPlayNext;
        }

        public async Task<bool> RemoveGameFromPlayNextAsync(string userId, int gameId)
        {
            if (string.IsNullOrWhiteSpace(userId) || gameId <= 0)
            {
                return false;
            }

            bool isInLibrary = await dbContext.UserGameLibrary
                .AnyAsync(ugl => ugl.UserId == userId && ugl.GameId == gameId);

            if (!isInLibrary)
            {
                logger.LogWarning("User {UserId} attempted to remove game {GameId} from Play Next, but the game is not in their library.", userId, gameId);

                return false;
            }

            UserGameToPlayNext? entry = await dbContext.UserGameToPlayNext
                .FirstOrDefaultAsync(ug => ug.UserId == userId && ug.GameId == gameId);

            if (entry == null)
            {
                return false;
            }

            dbContext.UserGameToPlayNext.Remove(entry);
            await dbContext.SaveChangesAsync();

            logger.LogInformation("Removed game {GameId} from the play-next list of user {UserId}.", gameId, userId);

            return true;
        }
    }
}
