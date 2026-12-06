namespace GameFinder.Tests.Services
{
    using GameFinder.Data;
    using GameFinder.Data.Models;
    using GameFinder.Services;
    using GameFinder.Services.DTOs;
    using GameFinder.Tests.Helpers;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging.Abstractions;
    using NUnit.Framework;

    [TestFixture]
    public class UserPlayedGameServiceTests
    {
        private GameFinderDbContext dbContext = null!;
        private UserPlayedGameService playedGameService = null!;

        [SetUp]
        public void SetUp()
        {
            dbContext = TestDbContextFactory.CreateInMemory();

            playedGameService = new UserPlayedGameService(dbContext, NullLogger<UserPlayedGameService>.Instance);
        }

        [TearDown]
        public void TearDown()
        {
            dbContext.Database.EnsureDeleted();
            dbContext.Dispose();
        }

        private async Task SeedUserAsync(string userId)
        {
            IdentityUser user = new IdentityUser
            {
                Id = userId,
                UserName = $"{userId}@test.com",
                Email = $"{userId}@test.com"
            };

            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync();
        }

        private async Task SeedGameAsync(int gameId, string gameName, int genreId)
        {
            Genre genre = await dbContext.Genres.FindAsync(genreId) ?? GameTestDataFactory.CreateGenre(genreId, $"Genre {genreId}");

            if (dbContext.Entry(genre).State == Microsoft.EntityFrameworkCore.EntityState.Detached)
            {
                dbContext.Genres.Add(genre);
                await dbContext.SaveChangesAsync();
            }

            Game game = GameTestDataFactory.CreateGame(gameId, gameName, genreId);

            game.Genre = genre;

            dbContext.Games.Add(game);
            await dbContext.SaveChangesAsync();
        }

        [Test]
        public async Task AddPlayedGameAsyncShouldAddPlayedGameWhenUserAndGameExist()
        {
            await SeedUserAsync("user1");
            await SeedGameAsync(1, "Game One", 1);

            dbContext.UserGameLibrary.Add(GameTestDataFactory.CreateUserGameLibrary("user1", 1));

            await dbContext.SaveChangesAsync();
            bool result = await playedGameService.AddPlayedGameAsync("user1", 1);

            Assert.That(result, Is.True);
            Assert.That(await dbContext.UserPlayedGames.AnyAsync(upg => upg.UserId == "user1" && upg.GameId == 1), Is.True);
        }

        [Test]
        public async Task AddPlayedGameAsyncShouldReturnFalseWhenGameIsAlreadyPlayed()
        {
            await SeedUserAsync("user1");
            await SeedGameAsync(1, "Game One", 1);

            dbContext.UserPlayedGames.Add(new UserPlayedGame
            {
                UserId = "user1",
                GameId = 1
            });

            dbContext.UserGameLibrary.Add(GameTestDataFactory.CreateUserGameLibrary("user1", 1));

            await dbContext.SaveChangesAsync();
            bool result = await playedGameService.AddPlayedGameAsync("user1", 1);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task AddPlayedGameAsyncShouldReturnFalseWhenUserDoesNotExist()
        {
            await SeedGameAsync(1, "Game One", 1);

            bool result = await playedGameService.AddPlayedGameAsync("missingUser", 1);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task AddPlayedGameAsyncShouldReturnFalseWhenGameDoesNotExist()
        {
            await SeedUserAsync("user1");

            bool result = await playedGameService.AddPlayedGameAsync("user1", 999);

            Assert.That(result, Is.False);
        }

        [TestCase("", 1)]
        [TestCase("user1", 0)]
        [TestCase("user1", -1)]
        public async Task AddPlayedGameAsyncShouldReturnFalseWhenInputIsInvalid(string userId, int gameId)
        {
            bool result = await playedGameService.AddPlayedGameAsync(userId, gameId);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task RemovePlayedGameAsyncShouldRemovePlayedGameWhenRecordExists()
        {
            await SeedUserAsync("user1");
            await SeedGameAsync(1, "Game One", 1);

            dbContext.UserPlayedGames.Add(new UserPlayedGame
            {
                UserId = "user1",
                GameId = 1
            });

            dbContext.UserGameLibrary.Add(GameTestDataFactory.CreateUserGameLibrary("user1", 1));

            await dbContext.SaveChangesAsync();

            bool result = await playedGameService.RemovePlayedGameAsync("user1", 1);

            Assert.That(result, Is.True);
            Assert.That(await dbContext.UserPlayedGames.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task RemovePlayedGameAsyncShouldReturnFalseWhenRecordDoesNotExist()
        {
            bool result = await playedGameService.RemovePlayedGameAsync("user1", 1);

            Assert.That(result, Is.False);
        }

        [TestCase("", 1)]
        [TestCase("user1", 0)]
        [TestCase("user1", -1)]
        public async Task RemovePlayedGameAsyncShouldReturnFalseWhenInputIsInvalid(string userId, int gameId)
        {
            bool result = await playedGameService.RemovePlayedGameAsync(userId, gameId);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task RemovePlayedGameAsyncShouldReturnFalseWhenGameIsNotInUsersLibrary()
        {
            await SeedUserAsync("user1");
            await SeedGameAsync(1, "Game One", 1);

            dbContext.UserPlayedGames.Add(new UserPlayedGame
            {
                UserId = "user1",
                GameId = 1
            });

            await dbContext.SaveChangesAsync();

            bool result = await playedGameService.RemovePlayedGameAsync("user1", 1);

            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserPlayedGames.CountAsync(), Is.EqualTo(1));
        }

        [Test]
        public async Task IsPlayedAsyncShouldReturnTrueWhenGameIsPlayed()
        {
            await SeedUserAsync("user1");
            await SeedGameAsync(1, "Game One", 1);

            dbContext.UserPlayedGames.Add(new UserPlayedGame
            {
                UserId = "user1",
                GameId = 1
            });

            dbContext.UserGameLibrary.Add(GameTestDataFactory.CreateUserGameLibrary("user1", 1));

            await dbContext.SaveChangesAsync();

            bool result = await playedGameService.IsPlayedAsync("user1", 1);

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task IsPlayedAsyncShouldReturnFalseWhenGameIsNotPlayed()
        {
            bool result = await playedGameService.IsPlayedAsync("user1", 1);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task GetUserPlayedGamesAsyncShouldReturnOnlyGamesPlayedByRequestedUser()
        {
            await SeedUserAsync("user1");
            await SeedUserAsync("user2");

            await SeedGameAsync(1, "Game One", 1);
            await SeedGameAsync(2, "Game Two", 2);

            dbContext.UserPlayedGames.AddRange(
                new UserPlayedGame { UserId = "user1", GameId = 1 },
                new UserPlayedGame { UserId = "user2", GameId = 2 });

            dbContext.UserGameLibrary.AddRange(
                GameTestDataFactory.CreateUserGameLibrary("user1", 1),
                GameTestDataFactory.CreateUserGameLibrary("user2", 2));


            await dbContext.SaveChangesAsync();

            List<GameDto> result = (await playedGameService.GetUserPlayedGamesAsync("user1")).ToList();

            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result[0].Id, Is.EqualTo(1));
            Assert.That(result[0].Name, Is.EqualTo("Game One"));
        }

        [Test]
        public async Task GetUserPlayedGamesAsyncShouldReturnGamesInAlphabeticalOrder()
        {
            await SeedUserAsync("user1");

            await SeedGameAsync(1, "Zelda", 1);
            await SeedGameAsync(2, "Assassins Creed", 2);

            dbContext.UserPlayedGames.AddRange(
                new UserPlayedGame { UserId = "user1", GameId = 1 }, 
                new UserPlayedGame { UserId = "user1", GameId = 2 });

            dbContext.UserGameLibrary.AddRange(
                GameTestDataFactory.CreateUserGameLibrary("user1", 1),
                GameTestDataFactory.CreateUserGameLibrary("user1", 2));

            await dbContext.SaveChangesAsync();

            List<GameDto> result = (await playedGameService.GetUserPlayedGamesAsync("user1")).ToList();

            Assert.That(result[0].Name, Is.EqualTo("Assassins Creed"));
            Assert.That(result[1].Name, Is.EqualTo("Zelda"));
        }

        [Test]
        public async Task GetUserPlayedGamesAsyncShouldReturnAverageRatingAndRatingCount()
        {
            await SeedUserAsync("user1");
            await SeedUserAsync("user2");

            await SeedGameAsync(1, "Game One", 1);

            dbContext.UserGameLibrary.AddRange(
                GameTestDataFactory.CreateUserGameLibrary("user1", 1),
                GameTestDataFactory.CreateUserGameLibrary("user2", 1));

            dbContext.UserPlayedGames.Add(new UserPlayedGame
            {
                UserId = "user1",
                GameId = 1
            });

            dbContext.UserGameRatings.AddRange(
                new UserGameRating { UserId = "user1", GameId = 1, Rating = 5 },
                new UserGameRating { UserId = "user2", GameId = 1, Rating = 3 });

            await dbContext.SaveChangesAsync();

            List<GameDto> result = (await playedGameService.GetUserPlayedGamesAsync("user1")).ToList();

            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result[0].AverageRating, Is.EqualTo(4.0m));
            Assert.That(result[0].RatingCount, Is.EqualTo(2));
        }

        [Test]
        public async Task GetUserPlayedGamesAsyncShouldReturnEmptyCollectionWhenUserHasNoPlayedGames()
        {
            await SeedUserAsync("user1");

            IEnumerable<GameDto> result = await playedGameService.GetUserPlayedGamesAsync("user1");

            Assert.That(result, Is.Empty);
        }
    }
}
