using System;
using System.Collections.Generic;
using System.Text;

namespace GameFinder.Services
{
    using GameFinder.Data;
    using GameFinder.Data.Models;
    using GameFinder.Services.DTOs;
    using GameFinder.Services.Interfaces;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;

    public class UserPlayedGameService : IUserPlayedGameService
    {
        private readonly GameFinderDbContext dbContext;
        private readonly ILogger<UserPlayedGameService> logger;

        public UserPlayedGameService(GameFinderDbContext dbContext, ILogger<UserPlayedGameService> logger)
        {
            this.dbContext = dbContext;
            this.logger = logger;
        }

        public async Task<IEnumerable<GameDto>> GetUserPlayedGamesAsync(string userId)
        {
            List<GameDto> playedGames = await dbContext.UserPlayedGames
                .Where(upg => upg.UserId == userId)
                .OrderBy(upg => upg.Game.Name)
                .Select(upg => new GameDto
                {
                    Id = upg.Game.Id,
                    Name = upg.Game.Name,
                    ImageUrl = upg.Game.ImageUrl,
                    GenreName = upg.Game.Genre.Name
                })
                .ToListAsync();

            logger.LogDebug("Retrieved {PlayedGameCount} played games for user {UserId}.", playedGames.Count, userId);

            return playedGames;
        }

        public async Task<bool> AddPlayedGameAsync(string userId, int gameId)
        {
            if (string.IsNullOrWhiteSpace(userId) || gameId <= 0)
            {
                logger.LogWarning("Invalid user ID or game ID supplied when adding a played game.");

                return false;
            }

            bool alreadyPlayed = await dbContext.UserPlayedGames.AnyAsync(upg => upg.UserId == userId && upg.GameId == gameId);

            if (alreadyPlayed)
            {
                logger.LogWarning("User {UserId} attempted to mark game {GameId} as played, but it was already recorded.", userId, gameId);

                return false;
            }

            bool validUser = await dbContext.Users.AnyAsync(user => user.Id == userId);

            bool validGame = await dbContext.Games.AnyAsync(game => game.Id == gameId);

            if (!validUser)
            {
                logger.LogWarning("User {UserId} couldn't mark game {GameId} as played because the user does not exist.", userId, gameId);

                return false;
            }

            if (!validGame)
            {
                logger.LogWarning("User {UserId} couldn't mark game {GameId} as played because the game does not exist.", userId, gameId);

                return false;
            }

            UserPlayedGame newPlayedGame = new UserPlayedGame
            {
                UserId = userId,
                GameId = gameId
            };

            await dbContext.UserPlayedGames.AddAsync(newPlayedGame);
            await dbContext.SaveChangesAsync();

            logger.LogInformation("User {UserId} marked game {GameId} as played.", userId, gameId);

            return true;
        }

        public async Task<bool> IsPlayedAsync(string userId, int gameId)
        {
            bool isPlayed = await dbContext.UserPlayedGames.AnyAsync(upg => upg.UserId == userId && upg.GameId == gameId);

            logger.LogDebug("Checked whether game {GameId} is played by user {UserId}. Result: {IsPlayed}.", gameId, userId, isPlayed);

            return isPlayed;
        }

        public async Task<bool> RemovePlayedGameAsync(string userId, int gameId)
        {
            if (string.IsNullOrWhiteSpace(userId) || gameId <= 0)
            {
                logger.LogWarning("Invalid user ID or game ID supplied when removing a played game.");

                return false;
            }

            UserPlayedGame? playedGame = await dbContext.UserPlayedGames.FirstOrDefaultAsync(upg => upg.UserId == userId && upg.GameId == gameId);

            if (playedGame == null)
            {
                logger.LogWarning("User {UserId} attempted to remove game {GameId} from their Played Games, but it was not found.", userId, gameId);

                return false;
            }

            dbContext.UserPlayedGames.Remove(playedGame);

            await dbContext.SaveChangesAsync();

            logger.LogInformation("User {UserId} removed game {GameId} from their Played Games.", userId, gameId);

            return true;
        }
    }
}
