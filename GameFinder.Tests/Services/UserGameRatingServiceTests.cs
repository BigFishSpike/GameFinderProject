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
    public class UserGameRatingServiceTests
    {
        private GameFinderDbContext dbContext = null!;
        private UserGameRatingService ratingService = null!;

        [SetUp]
        public void SetUp()
        {
            dbContext = TestDbContextFactory.CreateInMemory();

            ratingService = new UserGameRatingService(dbContext, NullLogger<UserGameRatingService>.Instance);
        }

        [TearDown]
        public async Task TearDown()
        {
            await dbContext.Database.EnsureDeletedAsync();
            await dbContext.DisposeAsync();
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

            if (dbContext.Entry(genre).State == EntityState.Detached)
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
        public async Task AddOrUpdateRatingAsyncShouldAddRatingWhenUserAndGameExist()
        {
            await SeedUserAsync("user1");
            await SeedGameAsync(1, "Game One", 1);

            dbContext.UserGameLibrary.Add(GameTestDataFactory.CreateUserGameLibrary("user1", 1));

            await dbContext.SaveChangesAsync();

            bool result = await ratingService.AddOrUpdateRatingAsync("user1", 1, 4);

            Assert.That(result, Is.True);
            Assert.That(await dbContext.UserGameRatings.AnyAsync(ugr => ugr.UserId == "user1" && ugr.GameId == 1 && ugr.Rating == 4),Is.True);
        }

        [Test]
        public async Task AddOrUpdateRatingAsyncShouldUpdateRatingWhenRatingAlreadyExists()
        {
            await SeedUserAsync("user1");
            await SeedGameAsync(1, "Game One", 1);

            dbContext.UserGameLibrary.Add(GameTestDataFactory.CreateUserGameLibrary("user1", 1));

            await dbContext.SaveChangesAsync();


            dbContext.UserGameRatings.Add(new UserGameRating
            {
                UserId = "user1",
                GameId = 1,
                Rating = 3
            });

            await dbContext.SaveChangesAsync();

            bool result = await ratingService.AddOrUpdateRatingAsync("user1", 1, 5);

            Assert.That(result, Is.True);
            Assert.That(await dbContext.UserGameRatings
                .Where(ugr => ugr.UserId == "user1" && ugr.GameId == 1)
                .Select(ugr => ugr.Rating)
                .SingleAsync(),Is
                .EqualTo(5));

            Assert.That(await dbContext.UserGameRatings.CountAsync(), Is.EqualTo(1));
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(6)]
        [TestCase(365)]
        public async Task AddOrUpdateRatingAsyncShouldReturnFalseWhenRatingIsOutsideRange(int rating)
        {
            await SeedUserAsync("user1");
            await SeedGameAsync(1, "Game One", 1);

            bool result = await ratingService.AddOrUpdateRatingAsync("user1", 1, rating);

            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameRatings.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task AddOrUpdateRatingAsyncShouldReturnFalseWhenUserDoesNotExist()
        {
            await SeedGameAsync(1, "Game One", 1);

            bool result = await ratingService.AddOrUpdateRatingAsync("missingUser", 1, 4);

            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameRatings.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task AddOrUpdateRatingAsyncShouldReturnFalseWhenGameDoesNotExist()
        {
            await SeedUserAsync("user1");

            bool result = await ratingService.AddOrUpdateRatingAsync("user1", 999, 4);

            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameRatings.CountAsync(), Is.Zero);
        }

        [TestCase("", 1, 4)]
        [TestCase(" ", 1, 4)]
        [TestCase(null, 1, 4)]
        [TestCase("user1", 0, 4)]
        [TestCase("user1", -1, 4)]
        public async Task AddOrUpdateRatingAsyncShouldReturnFalseWhenInputIsInvalid(string? userId, int gameId, int rating)
        {
            bool result = await ratingService.AddOrUpdateRatingAsync(userId!, gameId, rating);

            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameRatings.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task AddOrUpdateRatingAsyncShouldReturnFalseWhenGameIsNotInUsersLibrary()
        {
            // Arrange
            await SeedUserAsync("user1");
            await SeedGameAsync(1, "Game One", 1);

            // Act
            bool result = await ratingService.AddOrUpdateRatingAsync("user1", 1, 4);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameRatings.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task AddOrUpdateRatingAsyncShouldOnlyUpdateRequestedUsersRating()
        {
            // Arrange
            await SeedUserAsync("user1");
            await SeedUserAsync("user2");
            await SeedGameAsync(1, "Game One", 1);

            dbContext.UserGameLibrary.AddRange(GameTestDataFactory.CreateUserGameLibrary("user1", 1),
                GameTestDataFactory.CreateUserGameLibrary("user2", 1));

            dbContext.UserGameRatings.AddRange(
                new UserGameRating { UserId = "user1", GameId = 1, Rating = 3 },
                new UserGameRating { UserId = "user2", GameId = 1, Rating = 5 }
                );

            await dbContext.SaveChangesAsync();

            // Act
            bool result = await ratingService.AddOrUpdateRatingAsync("user1", 1, 4);

            // Assert
            Assert.That(result, Is.True);

            int user1Rating = await dbContext.UserGameRatings
                .Where(ugr => ugr.UserId == "user1" && ugr.GameId == 1)
                .Select(ugr => ugr.Rating)
                .SingleAsync();

            int user2Rating = await dbContext.UserGameRatings
                .Where(ugr => ugr.UserId == "user2" && ugr.GameId == 1)
                .Select(ugr => ugr.Rating)
                .SingleAsync();

            Assert.That(user1Rating, Is.EqualTo(4));
            Assert.That(user2Rating, Is.EqualTo(5));
        }

        [Test]
        public async Task RemoveRatingAsyncShouldRemoveRatingWhenRatingExists()
        {
            await SeedUserAsync("user1");
            await SeedGameAsync(1, "Game One", 1);

            dbContext.UserGameLibrary.Add(GameTestDataFactory.CreateUserGameLibrary("user1", 1));

            await dbContext.SaveChangesAsync();

            dbContext.UserGameRatings.Add(new UserGameRating
            {
                UserId = "user1",
                GameId = 1,
                Rating = 4
            });

            await dbContext.SaveChangesAsync();

            bool result = await ratingService.RemoveRatingAsync("user1", 1);

            Assert.That(result, Is.True);
            Assert.That(await dbContext.UserGameRatings.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task RemoveRatingAsyncShouldReturnFalseWhenRatingDoesNotExist()
        {
            // Arrange
            await SeedUserAsync("user1");
            await SeedGameAsync(1, "Game One", 1);
            dbContext.UserGameLibrary.Add(GameTestDataFactory.CreateUserGameLibrary("user1", 1));

            await dbContext.SaveChangesAsync();

            // Act
            bool result = await ratingService.RemoveRatingAsync("user1", 1);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameRatings.CountAsync(), Is.Zero);
        }

        [TestCase("", 1)]
        [TestCase(" ", 1)]
        [TestCase(null, 1)]
        [TestCase("user1", 0)]
        [TestCase("user1", -1)]
        public async Task RemoveRatingAsyncShouldReturnFalseWhenInputIsInvalid(string? userId, int gameId)
        {
            bool result = await ratingService.RemoveRatingAsync(userId!, gameId);

            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameRatings.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task RemoveRatingAsyncShouldReturnFalseWhenGameIsNotInUsersLibrary()
        {
            // Arrange
            await SeedUserAsync("user1");
            await SeedGameAsync(1, "Game One", 1);

            // Act
            bool result = await ratingService.RemoveRatingAsync("user1", 1);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameRatings.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task RemoveRatingAsyncShouldOnlyRemoveRequestedUsersRating()
        {
            // Arrange
            await SeedUserAsync("user1");
            await SeedUserAsync("user2");
            await SeedGameAsync(1, "Game One", 1);

            dbContext.UserGameLibrary.AddRange(
                GameTestDataFactory.CreateUserGameLibrary("user1", 1),
                GameTestDataFactory.CreateUserGameLibrary("user2", 1));

            dbContext.UserGameRatings.AddRange(
                new UserGameRating { UserId = "user1", GameId = 1, Rating = 3 },
                new UserGameRating { UserId = "user2", GameId = 1, Rating = 5 });

            await dbContext.SaveChangesAsync();

            // Act
            bool result = await ratingService.RemoveRatingAsync("user1", 1);

            // Assert
            Assert.That(result, Is.True);

            Assert.That(await dbContext.UserGameRatings
                .AnyAsync(ugr => ugr.UserId == "user1" && ugr.GameId == 1), Is.False);

            Assert.That(await dbContext.UserGameRatings
                .AnyAsync( ugr => ugr.UserId == "user2" && ugr.GameId == 1 && ugr.Rating == 5), Is.True);

            Assert.That(await dbContext.UserGameRatings.CountAsync(), Is.EqualTo(1));
        }

        [Test]
        public async Task GetUserGameRatingAsyncShouldReturnRatingWhenRatingExists()
        {
            await SeedUserAsync("user1");
            await SeedGameAsync(1, "Game One", 1);

            dbContext.UserGameRatings.Add(new UserGameRating
            {
                UserId = "user1",
                GameId = 1,
                Rating = 5
            });

            await dbContext.SaveChangesAsync();

            int? result = await ratingService.GetUserGameRatingAsync("user1", 1);

            Assert.That(result, Is.EqualTo(5));
        }

        [Test]
        public async Task GetUserGameRatingAsyncShouldReturnNullWhenRatingDoesNotExist()
        {
            int? result = await ratingService.GetUserGameRatingAsync("user1", 1);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GetUserRatingsAsyncShouldReturnOnlyRatingsForRequestedUser()
        {
            await SeedUserAsync("user1");
            await SeedUserAsync("user2");

            await SeedGameAsync(1, "Game One", 1);
            await SeedGameAsync(2, "Game Two", 1);

            dbContext.UserGameRatings.AddRange(
                new UserGameRating { UserId = "user1", GameId = 1, Rating = 5 },
                new UserGameRating { UserId = "user2", GameId = 2, Rating = 3 });

            await dbContext.SaveChangesAsync();

            IEnumerable<GameRatingDto> result = await ratingService.GetUserRatingsAsync("user1");

            List<GameRatingDto> ratings = result.ToList();

            Assert.That(ratings, Has.Count.EqualTo(1));
            Assert.That(ratings[0].Id, Is.EqualTo(1));
            Assert.That(ratings[0].Rating, Is.EqualTo(5));
        }

        [Test]
        public async Task GetUserRatingsAsyncShouldReturnRatingsInAlphabeticalOrder()
        {
            await SeedUserAsync("user1");

            await SeedGameAsync(1, "Witcher 3", 1);
            await SeedGameAsync(2, "Arc Raiders", 1);
            await SeedGameAsync(3, "Minecraft", 1);

            dbContext.UserGameRatings.AddRange(
                new UserGameRating { UserId = "user1", GameId = 1, Rating = 5 },
                new UserGameRating { UserId = "user1", GameId = 2, Rating = 4 },
                new UserGameRating { UserId = "user1", GameId = 3, Rating = 3 });

            await dbContext.SaveChangesAsync();

            IEnumerable<GameRatingDto> result = await ratingService.GetUserRatingsAsync("user1");

            List<GameRatingDto> ratings = result.ToList();

            Assert.That(ratings.Select(rating => rating.Name).ToList(), Is.EqualTo(new[] { "Arc Raiders", "Minecraft", "Witcher 3" }));
        }

        [Test]
        public async Task GetUserRatingsAsyncShouldReturnEmptyWhenUserHasNoRatings()
        {
            // Arrange
            await SeedUserAsync("user1");

            // Act
            IEnumerable<GameRatingDto> result = await ratingService.GetUserRatingsAsync("user1");

            // Assert
            Assert.That(result, Is.Empty);
        }

        [TestCase("", 1)]
        [TestCase(" ", 1)]
        [TestCase(null, 1)]
        [TestCase("user1", 0)]
        [TestCase("user1", -1)]
        public async Task GetUserGameRatingAsyncShouldReturnNullWhenInputIsInvalid(string? userId, int gameId)
        {
            int? result = await ratingService.GetUserGameRatingAsync(userId!, gameId);

            Assert.That(result, Is.Null);
        }
    }
}