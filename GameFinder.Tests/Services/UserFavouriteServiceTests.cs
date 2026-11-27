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
    public class UserFavouriteServiceTests
    {
        private GameFinderDbContext dbContext = null!;
        private UserFavouriteService userFavouriteService = null!;

        [SetUp]
        public void SetUp()
        {
            dbContext = TestDbContextFactory.CreateInMemory();
            userFavouriteService = new UserFavouriteService(dbContext, NullLogger<UserFavouriteService>.Instance);
        }

        [TearDown]
        public void TearDown()
        {
            dbContext.Database.EnsureDeleted();
            dbContext.Dispose();
        }

        private async Task SeedUser(IdentityUser user)
        {
            await dbContext.Users.AddAsync(user);
            await dbContext.SaveChangesAsync();
        }

        private async Task SeedGenre(Genre genre)
        {
            await dbContext.Genres.AddAsync(genre);
            await dbContext.SaveChangesAsync();
        }

        private async Task SeedGame(Game game)
        {
            await dbContext.Games.AddAsync(game);
            await dbContext.SaveChangesAsync();
        }

        private async Task SeedFavourite(UserFavourite favourite)
        {
            await dbContext.UserFavourites.AddAsync(favourite);
            await dbContext.SaveChangesAsync();
        }

        [Test]
        public async Task GetUserFavouritesShouldReturnUsersFavouritesInAlphabeticalOrder()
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

            await SeedUser(user);
            await SeedUser(anotherUser);

            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenre(genre);

            Game gameA = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            gameA.Genre = genre;

            Game gameB = GameTestDataFactory.CreateGame(2, "Baldur's Gate 3", genre.Id);
            gameB.Genre = genre;

            await SeedGame(gameA);
            await SeedGame(gameB);

            await SeedFavourite(new UserFavourite
            {
                UserId = user.Id,
                GameId = gameA.Id,
                Game = gameA
            });

            await SeedFavourite(new UserFavourite
            {
                UserId = user.Id,
                GameId = gameB.Id,
                Game = gameB
            });

            await SeedFavourite(new UserFavourite
            {
                UserId = anotherUser.Id,
                GameId = gameA.Id,
                Game = gameA
            });

            // Act
            IEnumerable<GameDto> result = await userFavouriteService.GetUserFavouritesAsync(user.Id);

            // Assert
            Assert.That(result.Select(g => g.Name), Is.EqualTo(new List<string> { "Baldur's Gate 3", "Witcher 3" }));

            Assert.That(result.All(g => g.GenreName == "RPG"), Is.True);
            Assert.That(result.Count(), Is.EqualTo(2));
        }

        [Test]
        public async Task GetUserFavouritesShouldReturnEmptyCollectionWhenUserHasNoFavourites()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUser(user);

            // Act
            IEnumerable<GameDto> result = await userFavouriteService.GetUserFavouritesAsync(user.Id);

            // Assert
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task AddFavouriteShouldAddFavouriteWhenUserAndGameExist()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUser(user);

            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenre(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;
            await SeedGame(game);

            // Act
            bool result = await userFavouriteService.AddFavouriteAsync(user.Id, game.Id);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(dbContext.UserFavourites.Any(uf => uf.UserId == user.Id && uf.GameId == game.Id), Is.True);
        }

        [Test]
        public async Task AddFavouriteShouldReturnFalseWhenFavouriteAlreadyExists()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUser(user);

            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenre(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;
            await SeedGame(game);

            await SeedFavourite(new UserFavourite
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game
            });

            // Act
            bool result = await userFavouriteService.AddFavouriteAsync(user.Id, game.Id);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserFavourites.CountAsync(), Is.EqualTo(1));
        }

        [Test]
        public async Task AddFavouriteShouldReturnFalseWhenUserDoesNotExist()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenre(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;
            await SeedGame(game);

            // Act
            bool result = await userFavouriteService.AddFavouriteAsync("nonexistent-user", game.Id);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserFavourites.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task AddFavouriteShouldReturnFalseWhenGameDoesNotExist()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUser(user);

            // Act
            bool result = await userFavouriteService.AddFavouriteAsync(user.Id, 999);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserFavourites.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task IsFavouriteShouldReturnTrueWhenFavouriteExists()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUser(user);

            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenre(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;
            await SeedGame(game);

            await SeedFavourite(new UserFavourite
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game
            });

            // Act
            bool result = await userFavouriteService.IsFavouriteAsync(user.Id, game.Id);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public async Task IsFavouriteShouldReturnFalseWhenFavouriteDoesNotExist()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUser(user);

            // Act
            bool result = await userFavouriteService.IsFavouriteAsync(user.Id, 1);

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public async Task RemoveFavouriteShouldRemoveFavouriteWhenItExists()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUser(user);

            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenre(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;
            await SeedGame(game);

            await SeedFavourite(new UserFavourite
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game
            });

            // Act
            bool result = await userFavouriteService.RemoveFavouriteAsync(user.Id, game.Id);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(await dbContext.UserFavourites.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task RemoveFavouriteShouldReturnFalseWhenFavouriteDoesNotExist()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUser(user);

            // Act
            bool result = await userFavouriteService.RemoveFavouriteAsync(user.Id, 1);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserFavourites.CountAsync(), Is.Zero);
        }
    }
}
