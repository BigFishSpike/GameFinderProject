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
    public class UserGameToPlayNextServiceTests
    {
        private GameFinderDbContext dbContext = null!;
        private UserGameToPlayNextService userGameToPlayNextService = null!;

        [SetUp]
        public void SetUp()
        {
            dbContext = TestDbContextFactory.CreateInMemory();
            userGameToPlayNextService = new UserGameToPlayNextService(dbContext, NullLogger<UserGameToPlayNextService>.Instance);
        }

        [TearDown]
        public void TearDown()
        {
            dbContext.Database.EnsureDeleted();
            dbContext.Dispose();
        }

        private async Task SeedUserAsync(IdentityUser user)
        {
            await dbContext.Users.AddAsync(user);
            await dbContext.SaveChangesAsync();
        }

        private async Task SeedGenreAsync(Genre genre)
        {
            await dbContext.Genres.AddAsync(genre);
            await dbContext.SaveChangesAsync();
        }

        private async Task SeedGameAsync(Game game)
        {
            await dbContext.Games.AddAsync(game);
            await dbContext.SaveChangesAsync();
        }

        private async Task SeedGameToPlayNextAsync(UserGameToPlayNext entry)
        {
            await dbContext.UserGameToPlayNext.AddAsync(entry);
            await dbContext.SaveChangesAsync();
        }

        [Test]
        public async Task GetGamesToPlayNextAsyncShouldReturnUsersGamesInAlphabeticalOrder()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            IdentityUser anotherUser = new IdentityUser
            {
                Id = "user-2",
                UserName = "anotheruser"
            };

            await SeedUserAsync(user);
            await SeedUserAsync(anotherUser);

            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenreAsync(genre);

            Game gameA = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            gameA.Genre = genre;

            Game gameB = GameTestDataFactory.CreateGame(2, "Baldur's Gate 3", genre.Id);
            gameB.Genre = genre;

            await SeedGameAsync(gameA);
            await SeedGameAsync(gameB);

            await SeedGameToPlayNextAsync(new UserGameToPlayNext
            {
                UserId = user.Id,
                GameId = gameA.Id,
                Game = gameA
            });

            await SeedGameToPlayNextAsync(new UserGameToPlayNext
            {
                UserId = user.Id,
                GameId = gameB.Id,
                Game = gameB
            });

            await SeedGameToPlayNextAsync(new UserGameToPlayNext
            {
                UserId = anotherUser.Id,
                GameId = gameA.Id,
                Game = gameA
            });

            // Act
            IEnumerable<GameDto> result =await userGameToPlayNextService
                .GetGamesToPlayNextAsync(user.Id);

            // Assert
            Assert.That(result.Select(g => g.Name)
                .ToList(), Is.EqualTo(new List<string> { "Baldur's Gate 3", "Witcher 3" }));

            Assert.That(result.All(g => g.GenreName == "RPG"), Is.True);
            Assert.That(result.Count(), Is.EqualTo(2));
        }

        [Test]
        public async Task GetGamesToPlayNextAsyncShouldReturnEmptyCollectionWhenUserHasNoGames()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUserAsync(user);

            // Act
            IEnumerable<GameDto> result = await userGameToPlayNextService.GetGamesToPlayNextAsync(user.Id);

            // Assert
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task GetGamesToPlayNextAsyncShouldReturnAverageRatingAndRatingCount()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            IdentityUser anotherUser = new IdentityUser
            {
                Id = "user-2",
                UserName = "anotheruser"
            };

            await SeedUserAsync(user);
            await SeedUserAsync(anotherUser);

            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenreAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;
            await SeedGameAsync(game);

            await dbContext.UserGameLibrary.AddRangeAsync(
                GameTestDataFactory.CreateUserGameLibrary(user.Id, game.Id),
                GameTestDataFactory.CreateUserGameLibrary(anotherUser.Id, game.Id));

            await dbContext.SaveChangesAsync();

            await SeedGameToPlayNextAsync(new UserGameToPlayNext
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game
            });

            await dbContext.UserGameRatings.AddRangeAsync(
                new UserGameRating { UserId = user.Id, GameId = game.Id, Rating = 5 },
                new UserGameRating { UserId = anotherUser.Id, GameId = game.Id, Rating = 3 });

            await dbContext.SaveChangesAsync();

            // Act
            IEnumerable<GameDto> result = await userGameToPlayNextService.GetGamesToPlayNextAsync(user.Id);

            GameDto gameResult = result.Single();

            // Assert
            Assert.That(gameResult.AverageRating, Is.EqualTo(4.0m));
            Assert.That(gameResult.RatingCount, Is.EqualTo(2));
        }

        [Test]
        public async Task AddGameToPlayNextAsyncShouldAddGameWhenUserAndGameExist()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUserAsync(user);

            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenreAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;
            await SeedGameAsync(game);

            await dbContext.UserGameLibrary.AddAsync(GameTestDataFactory.CreateUserGameLibrary(user.Id, game.Id));

            await dbContext.SaveChangesAsync();

            // Act
            bool result = await userGameToPlayNextService.AddGameToPlayNextAsync(user.Id, game.Id);

            // Assert
            Assert.That(result, Is.True);

            UserGameToPlayNext? entry = await dbContext.UserGameToPlayNext
                .FirstOrDefaultAsync(ug => ug.UserId == user.Id && ug.GameId == game.Id);

            Assert.That(entry, Is.Not.Null);
        }

        [Test]
        public async Task AddGameToPlayNextAsyncShouldReturnFalseWhenGameAlreadyExists()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUserAsync(user);

            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenreAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;
            await SeedGameAsync(game);

            await dbContext.UserGameLibrary.AddAsync(GameTestDataFactory.CreateUserGameLibrary(user.Id, game.Id));

            await dbContext.SaveChangesAsync();

            await SeedGameToPlayNextAsync(new UserGameToPlayNext
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game
            });

            // Act
            bool result = await userGameToPlayNextService.AddGameToPlayNextAsync(user.Id, game.Id);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameToPlayNext.CountAsync(), Is.EqualTo(1));
        }

        [Test]
        public async Task AddGameToPlayNextAsyncShouldReturnFalseWhenUserDoesNotExist()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenreAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;
            await SeedGameAsync(game);

            // Act
            bool result =await userGameToPlayNextService.AddGameToPlayNextAsync("nonexistent-user", game.Id);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameToPlayNext.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task AddGameToPlayNextAsyncShouldReturnFalseWhenGameDoesNotExist()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUserAsync(user);

            // Act
            bool result =await userGameToPlayNextService.AddGameToPlayNextAsync(user.Id, 999);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameToPlayNext.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task AddGameToPlayNextAsyncShouldReturnFalseWhenGameIsNotInUsersLibrary()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUserAsync(user);

            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenreAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;
            await SeedGameAsync(game);

            // Act
            bool result = await userGameToPlayNextService.AddGameToPlayNextAsync(user.Id, game.Id);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameToPlayNext.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task AddGameToPlayNextAsyncShouldOnlyAddRelationshipForRequestedUser()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            IdentityUser anotherUser = new IdentityUser
            {
                Id = "user-2",
                UserName = "anotheruser"
            };

            await SeedUserAsync(user);
            await SeedUserAsync(anotherUser);

            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenreAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;
            await SeedGameAsync(game);

            await dbContext.UserGameLibrary.AddRangeAsync(
                GameTestDataFactory.CreateUserGameLibrary(user.Id, game.Id),
                GameTestDataFactory.CreateUserGameLibrary(anotherUser.Id, game.Id));

            await dbContext.SaveChangesAsync();

            // Act
            bool result = await userGameToPlayNextService.AddGameToPlayNextAsync(user.Id, game.Id);

            // Assert
            Assert.That(result, Is.True);

            Assert.That(await dbContext.UserGameToPlayNext
                .AnyAsync(entry => entry.UserId == user.Id && entry.GameId == game.Id), Is.True);

            Assert.That(await dbContext.UserGameToPlayNext
                .AnyAsync(entry => entry.UserId == anotherUser.Id && entry.GameId == game.Id), Is.False);
        }

        [Test]
        public async Task IsGameToPlayNextAsyncShouldReturnTrueWhenGameExists()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUserAsync(user);

            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenreAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;
            await SeedGameAsync(game);

            await SeedGameToPlayNextAsync(new UserGameToPlayNext
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game
            });

            // Act
            bool result = await userGameToPlayNextService.IsGameToPlayNextAsync(user.Id, game.Id);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public async Task IsGameToPlayNextAsyncShouldReturnFalseWhenGameIsNotInUsersPlayNextList()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUserAsync(user);

            // Act
            bool result = await userGameToPlayNextService
                .IsGameToPlayNextAsync(user.Id, 1);

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public async Task RemoveGameFromPlayNextAsyncShouldRemoveGameWhenItExists()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUserAsync(user);

            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenreAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;
            await SeedGameAsync(game);

            await dbContext.UserGameLibrary.AddAsync(GameTestDataFactory.CreateUserGameLibrary(user.Id, game.Id));

            await dbContext.SaveChangesAsync();

            await SeedGameToPlayNextAsync(new UserGameToPlayNext
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game
            });

            // Act
            bool result = await userGameToPlayNextService.RemoveGameFromPlayNextAsync(user.Id, game.Id);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(await dbContext.UserGameToPlayNext.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task RemoveGameFromPlayNextAsyncShouldReturnFalseWhenGameIsNotInUsersPlayNextList()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUserAsync(user);

            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");

            await SeedGenreAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);

            game.Genre = genre;

            await SeedGameAsync(game);

            await dbContext.UserGameLibrary.AddAsync(GameTestDataFactory.CreateUserGameLibrary(user.Id, game.Id));

            await dbContext.SaveChangesAsync();

            // Act
            bool result = await userGameToPlayNextService.RemoveGameFromPlayNextAsync(user.Id, game.Id);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameToPlayNext
                .AnyAsync(entry => entry.UserId == user.Id && entry.GameId == game.Id), Is.False);
        }

        [Test]
        public async Task RemoveGameFromPlayNextAsyncShouldOnlyRemovePlayNextRelationship()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUserAsync(user);

            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenreAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;
            await SeedGameAsync(game);

            await SeedGameToPlayNextAsync(new UserGameToPlayNext
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game
            });

            UserGameLibrary libraryEntry = new UserGameLibrary
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game
            };

            UserPlayedGame playedGame = new UserPlayedGame
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game
            };

            UserGameRating rating = new UserGameRating
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game,
                Rating = 5
            };

            await dbContext.UserGameLibrary.AddAsync(libraryEntry);
            await dbContext.UserPlayedGames.AddAsync(playedGame);
            await dbContext.UserGameRatings.AddAsync(rating);
            await dbContext.SaveChangesAsync();

            // Act
            bool result = await userGameToPlayNextService
                .RemoveGameFromPlayNextAsync(user.Id, game.Id);

            // Assert
            Assert.That(result, Is.True);

            Assert.That(
                await dbContext.UserGameToPlayNext
                .AnyAsync(ug => ug.UserId == user.Id && ug.GameId == game.Id), Is.False);

            Assert.That(
                await dbContext.UserGameLibrary
                .AnyAsync(ug => ug.UserId == user.Id && ug.GameId == game.Id), Is.True);

            Assert.That(
                await dbContext.UserPlayedGames
                .AnyAsync(ug => ug.UserId == user.Id && ug.GameId == game.Id), Is.True);

            Assert.That(
                await dbContext.UserGameRatings
                .AnyAsync(ug => ug.UserId == user.Id && ug.GameId == game.Id), Is.True);
        }

        [Test]
        public async Task RemoveGameFromPlayNextAsyncShouldReturnFalseWhenGameIsNotInUsersLibrary()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUserAsync(user);

            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenreAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;
            await SeedGameAsync(game);

            await SeedGameToPlayNextAsync(new UserGameToPlayNext
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game
            });

            // Act
            bool result = await userGameToPlayNextService.RemoveGameFromPlayNextAsync(user.Id, game.Id);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameToPlayNext
                .AnyAsync(entry => entry.UserId == user.Id && entry.GameId == game.Id), Is.True);
        }

        [TestCase("")]
        [TestCase(" ")]
        [TestCase(null)]
        public async Task AddGameToPlayNextAsyncShouldReturnFalseWhenUserIdIsInvalid(string? userId)
        {
            // Act
            bool result = await userGameToPlayNextService
                .AddGameToPlayNextAsync(userId!, 1);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameToPlayNext.CountAsync(), Is.Zero);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public async Task AddGameToPlayNextAsyncShouldReturnFalseWhenGameIdIsInvalid(int gameId)
        {
            // Act
            bool result = await userGameToPlayNextService
                .AddGameToPlayNextAsync("user-1", gameId);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameToPlayNext.CountAsync(), Is.Zero);
        }

        [TestCase("")]
        [TestCase(" ")]
        [TestCase(null)]
        public async Task IsGameToPlayNextAsyncShouldReturnFalseWhenUserIdIsInvalid(string? userId)
        {
            // Act
            bool result = await userGameToPlayNextService
                .IsGameToPlayNextAsync(userId!, 1);

            // Assert
            Assert.That(result, Is.False);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public async Task IsGameToPlayNextAsyncShouldReturnFalseWhenGameIdIsInvalid(int gameId)
        {
            // Act
            bool result = await userGameToPlayNextService
                .IsGameToPlayNextAsync("user-1", gameId);

            // Assert
            Assert.That(result, Is.False);
        }

        [TestCase("")]
        [TestCase(" ")]
        [TestCase(null)]
        public async Task RemoveGameFromPlayNextAsyncShouldReturnFalseWhenUserIdIsInvalid(string? userId)
        {
            // Act
            bool result = await userGameToPlayNextService
                .RemoveGameFromPlayNextAsync(userId!, 1);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameToPlayNext.CountAsync(), Is.Zero);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public async Task RemoveGameFromPlayNextAsyncShouldReturnFalseWhenGameIdIsInvalid(int gameId)
        {
            // Act
            bool result =await userGameToPlayNextService
                .RemoveGameFromPlayNextAsync("user-1", gameId);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameToPlayNext.CountAsync(), Is.Zero);
        }
    }
}
