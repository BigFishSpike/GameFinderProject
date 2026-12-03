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
    public class UserGameLibraryServiceTests
    {
        private GameFinderDbContext dbContext = null!;
        private UserGameLibraryService userGameLibraryService = null!;

        [SetUp]
        public void SetUp()
        {
            dbContext = TestDbContextFactory.CreateInMemory();
            userGameLibraryService = new UserGameLibraryService(dbContext, NullLogger<UserGameLibraryService>.Instance);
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

        private async Task SeedGameLibrary(UserGameLibrary libraryEntry)
        {
            await dbContext.UserGameLibrary.AddAsync(libraryEntry);
            await dbContext.SaveChangesAsync();
        }

        [Test]
        public async Task GetUserLibraryAsyncShouldReturnUsersGamesInAlphabeticalOrder()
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

            await SeedGameLibrary(new UserGameLibrary
            {
                UserId = user.Id,
                GameId = gameA.Id,
                Game = gameA
            });

            await SeedGameLibrary(new UserGameLibrary
            {
                UserId = user.Id,
                GameId = gameB.Id,
                Game = gameB
            });

            await SeedGameLibrary(new UserGameLibrary
            {
                UserId = anotherUser.Id,
                GameId = gameA.Id,
                Game = gameA
            });

            // Act
            IEnumerable<GameDto> result = await userGameLibraryService.GetUserLibraryAsync(user.Id);

            // Assert
            Assert.That(result.Select(g => g.Name), Is.EqualTo(new List<string> { "Baldur's Gate 3", "Witcher 3" }));

            Assert.That(result.All(g => g.GenreName == "RPG"), Is.True);
            Assert.That(result.Count(), Is.EqualTo(2));
        }

        [Test]
        public async Task GetUserLibraryAsyncShouldReturnEmptyCollectionWhenUserHasNoGames()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUser(user);

            // Act
            IEnumerable<GameDto> result = await userGameLibraryService.GetUserLibraryAsync(user.Id);

            // Assert
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task AddGameToLibraryAsyncShouldAddGameWhenUserAndGameExist()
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
            bool result = await userGameLibraryService.AddGameToLibraryAsync(user.Id, game.Id);

            // Assert
            Assert.That(result, Is.True);

            UserGameLibrary? libraryEntry = await dbContext.UserGameLibrary
                .FirstOrDefaultAsync(ugl => ugl.UserId == user.Id && ugl.GameId == game.Id);

            Assert.That(libraryEntry, Is.Not.Null);
            Assert.That(libraryEntry!.IsFavourite, Is.False);
        }

        [Test]
        public async Task AddGameToLibraryAsyncShouldReturnFalseWhenGameAlreadyExists()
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

            await SeedGameLibrary(new UserGameLibrary
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game
            });

            // Act
            bool result = await userGameLibraryService.AddGameToLibraryAsync(user.Id, game.Id);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameLibrary.CountAsync(), Is.EqualTo(1));
        }

        [Test]
        public async Task AddGameToLibraryAsyncShouldReturnFalseWhenUserDoesNotExist()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenre(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;
            await SeedGame(game);

            // Act
            bool result = await userGameLibraryService.AddGameToLibraryAsync("nonexistent-user", game.Id);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameLibrary.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task AddGameToLibraryAsyncShouldReturnFalseWhenGameDoesNotExist()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUser(user);

            // Act
            bool result = await userGameLibraryService.AddGameToLibraryAsync(user.Id, 999);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameLibrary.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task IsInLibraryAsyncShouldReturnTrueWhenGameExists()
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

            await SeedGameLibrary(new UserGameLibrary
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game
            });

            // Act
            bool result = await userGameLibraryService.IsInLibraryAsync(user.Id, game.Id);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public async Task IsInLibraryAsyncShouldReturnFalseWhenGameDoesNotExist()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUser(user);

            // Act
            bool result = await userGameLibraryService.IsInLibraryAsync(user.Id, 1);

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public async Task RemoveFromLibraryAsyncShouldRemoveGameWhenItExists()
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

            await SeedGameLibrary(new UserGameLibrary
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game
            });

            // Act
            bool result = await userGameLibraryService.RemoveFromLibraryAsync(user.Id, game.Id);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(await dbContext.UserGameLibrary.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task RemoveFromLibraryAsyncShouldReturnFalseWhenGameDoesNotExist()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUser(user);

            // Act
            bool result = await userGameLibraryService.RemoveFromLibraryAsync(user.Id, 1);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameLibrary.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task GetFavouriteGamesAsyncShouldReturnOnlyFavouriteGamesForUser()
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

            Game favouriteGame = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            favouriteGame.Genre = genre;

            Game regularGame = GameTestDataFactory.CreateGame(2, "Baldur's Gate 3", genre.Id);
            regularGame.Genre = genre;

            await SeedGame(favouriteGame);
            await SeedGame(regularGame);

            await SeedGameLibrary(new UserGameLibrary
            {
                UserId = user.Id,
                GameId = favouriteGame.Id,
                Game = favouriteGame,
                IsFavourite = true
            });

            await SeedGameLibrary(new UserGameLibrary
            {
                UserId = user.Id,
                GameId = regularGame.Id,
                Game = regularGame,
                IsFavourite = false
            });

            await SeedGameLibrary(new UserGameLibrary
            {
                UserId = anotherUser.Id,
                GameId = favouriteGame.Id,
                Game = favouriteGame,
                IsFavourite = true
            });

            // Act
            IEnumerable<GameDto> result = await userGameLibraryService.GetFavouriteGamesAsync(user.Id);

            // Assert
            Assert.That(result.Count(), Is.EqualTo(1));
            Assert.That(result.Single().Name, Is.EqualTo("Witcher 3"));
        }

        [Test]
        public async Task GetFavouriteGamesAsyncShouldReturnEmptyCollectionWhenUserHasNoFavourites()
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

            await SeedGameLibrary(new UserGameLibrary
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game,
                IsFavourite = false
            });

            // Act
            IEnumerable<GameDto> result = await userGameLibraryService.GetFavouriteGamesAsync(user.Id);

            // Assert
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task ToggleFavouriteAsyncShouldSetFavouriteToTrue()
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

            await SeedGameLibrary(new UserGameLibrary
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game,
                IsFavourite = false
            });

            // Act
            bool result = await userGameLibraryService.ToggleFavouriteAsync(user.Id, game.Id);

            // Assert
            UserGameLibrary? libraryEntry = await dbContext.UserGameLibrary
                .FirstOrDefaultAsync(ugl => ugl.UserId == user.Id && ugl.GameId == game.Id);

            Assert.That(result, Is.True);
            Assert.That(libraryEntry, Is.Not.Null);
            Assert.That(libraryEntry!.IsFavourite, Is.True);
        }

        [Test]
        public async Task ToggleFavouriteAsyncShouldSetFavouriteToFalse()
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

            await SeedGameLibrary(new UserGameLibrary
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game,
                IsFavourite = true
            });

            // Act
            bool result = await userGameLibraryService.ToggleFavouriteAsync(user.Id, game.Id);

            // Assert
            UserGameLibrary? libraryEntry = await dbContext.UserGameLibrary
                .FirstOrDefaultAsync(ugl => ugl.UserId == user.Id && ugl.GameId == game.Id);

            Assert.That(result, Is.True);
            Assert.That(libraryEntry, Is.Not.Null);
            Assert.That(libraryEntry!.IsFavourite, Is.False);
        }
    }
}
