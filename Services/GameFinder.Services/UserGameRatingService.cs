namespace GameFinder.Services
{
    using GameFinder.Data;
    using GameFinder.Data.Models;
    using GameFinder.Services.DTOs;
    using GameFinder.Services.Interfaces;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;

    public class UserGameRatingService : IUserGameRatingService
    {
        private readonly GameFinderDbContext dbContext;
        private readonly ILogger<UserGameRatingService> logger;

        public UserGameRatingService(GameFinderDbContext dbContext, ILogger<UserGameRatingService> logger)
        {
            this.dbContext = dbContext;
            this.logger = logger;
        }

        public async Task<bool> AddOrUpdateRatingAsync(string userId, int gameId, int rating)
        {
            if (string.IsNullOrWhiteSpace(userId) || gameId <= 0 || rating < 1 || rating > 5)
            {
                logger.LogWarning("Invalid rating request for user {UserId}, game {GameId}, rating {Rating}.", userId, gameId, rating);

                return false;
            }

            bool validUser = await dbContext.Users.AnyAsync(user => user.Id == userId);
            bool validGame = await dbContext.Games.AnyAsync(game => game.Id == gameId);

            if (!validUser || !validGame)
            {
                logger.LogWarning("Cannot save rating: user {UserId} or game {GameId} does not exist.", userId, gameId);

                return false;
            }

            bool isInLibrary = await dbContext.UserGameLibrary
                .AnyAsync(ugl => ugl.UserId == userId && ugl.GameId == gameId);

            if (!isInLibrary)
            {
                logger.LogWarning("User {UserId} attempted to rate game {GameId}, but the game is not in their library.", userId, gameId);

                return false;
            }

            UserGameRating? existingRating = await dbContext.UserGameRatings.FirstOrDefaultAsync(ugr => ugr.UserId == userId && ugr.GameId == gameId);

            if (existingRating == null)
            {
                UserGameRating newRating = new UserGameRating
                {
                    UserId = userId,
                    GameId = gameId,
                    Rating = rating
                };

                await dbContext.UserGameRatings.AddAsync(newRating);
            }
            else
            {
                existingRating.Rating = rating;
            }

            await dbContext.SaveChangesAsync();

            logger.LogInformation("User {UserId} saved rating {Rating} for game {GameId}.", userId, rating, gameId);

            return true;
        }

        public async Task<bool> RemoveRatingAsync(string userId, int gameId)
        {
            if (string.IsNullOrWhiteSpace(userId) || gameId <= 0)
            {
                logger.LogWarning("Invalid rating removal request for user {UserId}, game {GameId}.", userId, gameId);

                return false;
            }
            bool isInLibrary = await dbContext.UserGameLibrary
                .AnyAsync(ugl => ugl.UserId == userId && ugl.GameId == gameId);

            if (!isInLibrary)
            {
                logger.LogWarning("User {UserId} attempted to remove rating for game {GameId}, but the game is not in their library.", userId, gameId);

                return false;
            }

            UserGameRating? rating = await dbContext.UserGameRatings.FirstOrDefaultAsync(ugr => ugr.UserId == userId && ugr.GameId == gameId);

            if (rating == null)
            {
                logger.LogWarning("Rating not found for user {UserId} and game {GameId}.", userId, gameId);

                return false;
            }

            dbContext.UserGameRatings.Remove(rating);
            await dbContext.SaveChangesAsync();

            logger.LogInformation("User {UserId} removed rating for game {GameId}.", userId, gameId);

            return true;
        }

        public async Task<int?> GetUserGameRatingAsync(string userId, int gameId)
        {
            if (string.IsNullOrWhiteSpace(userId) || gameId <= 0)
            {
                return null;
            }

            int? rating = await dbContext.UserGameRatings
                .Where(ugr => ugr.UserId == userId && ugr.GameId == gameId)
                .Select(ugr => (int?)ugr.Rating)
                .FirstOrDefaultAsync();

            logger.LogDebug("Retrieved rating for user {UserId} and game {GameId}: {Rating}.", userId, gameId, rating);

            return rating;
        }

        public async Task<IEnumerable<GameRatingDto>> GetUserRatingsAsync(string userId)
        {
            List<GameRatingDto> ratings = await dbContext.UserGameRatings
                .Where(ugr => ugr.UserId == userId)
                .OrderBy(ugr => ugr.Game.Name)
                .Select(ugr => new GameRatingDto
                {
                    Id = ugr.Game.Id,
                    Name = ugr.Game.Name,
                    ImageUrl = ugr.Game.ImageUrl,
                    GenreName = ugr.Game.Genre.Name,
                    Rating = ugr.Rating
                })
                .ToListAsync();

            logger.LogDebug("Retrieved {RatingCount} ratings for user {UserId}.", ratings.Count, userId);

            return ratings;
        }
    }
}