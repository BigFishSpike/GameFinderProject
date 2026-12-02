namespace GameFinder.Services
{
    using GameFinder.Data;
    using GameFinder.Data.Models;
    using GameFinder.Services.DTOs;
    using GameFinder.Services.Interfaces;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;

    public class UserFavouriteService : IUserFavouriteService
    {
        private readonly GameFinderDbContext dbContext;
        private readonly ILogger<UserFavouriteService> logger;

        public UserFavouriteService(GameFinderDbContext dbContext, ILogger<UserFavouriteService> logger)
        {
            this.dbContext = dbContext;
            this.logger = logger;
        }

        public async Task<IEnumerable<GameDto>> GetUserFavouritesAsync(string userId)
        {
            List<GameDto> favourites = await dbContext.UserFavourites
                .Where(uf => uf.UserId == userId)
                .OrderBy(uf => uf.Game.Name)
                .Select(uf => new GameDto
                {
                    Id = uf.Game.Id,
                    Name = uf.Game.Name,
                    ImageUrl = uf.Game.ImageUrl,
                    GenreName = uf.Game.Genre.Name,
                })
                .ToListAsync();

            logger.LogDebug("Retrieved {FavouriteCount} favourite games for user {UserId}.", favourites.Count, userId);

            return favourites;
        }

        public async Task<bool> AddFavouriteAsync(string userId, int gameId)
        {
            if (string.IsNullOrWhiteSpace(userId) || gameId <= 0)
            {
                logger.LogWarning("Invalid user ID or game ID supplied when adding a favourite.");

                return false;
            }

            bool alreadyAdded = await dbContext.UserFavourites
                .AnyAsync(uf => uf.UserId == userId && uf.GameId == gameId);

            if (alreadyAdded)
            {
                logger.LogWarning("User {UserId} attempted to add game {GameId} to favourites, but it was already there.", userId, gameId);

                return false;
            }

            bool validUser = await dbContext.Users
                .AnyAsync(user => user.Id == userId);

            bool validGame = await dbContext.Games
                .AnyAsync(game => game.Id == gameId);

            if (!validUser)
            {
                logger.LogWarning("User {UserId} could not add game {GameId} to favourites because the user does not exist.", userId, gameId);

                return false;
            }

            if (!validGame)
            {
                logger.LogWarning("User {UserId} could not add game {GameId} to favourites because the game does not exist.", userId, gameId);

                return false;
            }

            UserFavourite newFavourite = new UserFavourite
            {
                UserId = userId,
                GameId = gameId
            };

            await dbContext.UserFavourites.AddAsync(newFavourite);
            await dbContext.SaveChangesAsync();

            logger.LogInformation("User {UserId} added game {GameId} to favourites.", userId, gameId);

            return true;
        }

        public async Task<bool> IsFavouriteAsync(string userId, int gameId)
        {
            bool isFavourite = await dbContext.UserFavourites
                .AnyAsync(uf => uf.UserId == userId && uf.GameId == gameId);

            logger.LogDebug("Checked whether game {GameId} is a favourite for user {UserId}. Result: {IsFavourite}.", gameId, userId, isFavourite);

            return isFavourite;
        }

        public async Task<bool> RemoveFavouriteAsync(string userId, int gameId)
        {
            if (string.IsNullOrWhiteSpace(userId) || gameId <= 0)
            {
                logger.LogWarning("Invalid user ID or game ID supplied when removing a favourite.");

                return false;
            }

            UserFavourite? favourite = await dbContext.UserFavourites
                .FirstOrDefaultAsync(uf => uf.UserId == userId && uf.GameId == gameId);
            
            if (favourite == null)
            {
                logger.LogWarning("User {UserId} attempted to remove game {GameId} from favourites, but it was not found.", userId, gameId);

                return false;
            }
            
            dbContext.UserFavourites.Remove(favourite);
            await dbContext.SaveChangesAsync();

            logger.LogInformation("User {UserId} removed game {GameId} from favourites.", userId, gameId);

            return true;
        }
    }
}
