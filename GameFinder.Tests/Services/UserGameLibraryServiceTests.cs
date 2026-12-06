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

        private async Task SeedGameLibraryAsync(UserGameLibrary libraryEntry)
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

            await SeedGameLibraryAsync(new UserGameLibrary
            {
                UserId = user.Id,
                GameId = gameA.Id,
                Game = gameA
            });

            await SeedGameLibraryAsync(new UserGameLibrary
            {
                UserId = user.Id,
                GameId = gameB.Id,
                Game = gameB
            });

            await SeedGameLibraryAsync(new UserGameLibrary
            {
                UserId = anotherUser.Id,
                GameId = gameA.Id,
                Game = gameA
            });

            // Act
            IEnumerable<GameDto> result = await userGameLibraryService.GetUserLibraryAsync(user.Id);

            // Assert
            Assert.That(result.Select(g => g.Name).ToList(), Is.EqualTo(new List<string> { "Baldur's Gate 3", "Witcher 3" }));

            Assert.That(result.All(g => g.GenreName == "RPG"), Is.True);
            Assert.That(result.Count(), Is.EqualTo(2));
        }

        [Test]
        public async Task GetUserLibraryAsyncShouldReturnAverageRatingAndRatingCount()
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

            IdentityUser thirdUser = new IdentityUser
            {
                Id = "user-3",
                UserName = "thirduser"
            };

            await SeedUserAsync(user);
            await SeedUserAsync(anotherUser);
            await SeedUserAsync(thirdUser);
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenreAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;
            await SeedGameAsync(game);

            await SeedGameLibraryAsync(new UserGameLibrary
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game
            });

            await dbContext.UserGameRatings.AddRangeAsync(
                new UserGameRating { UserId = "user-1", GameId = game.Id, Game = game, Rating = 5 },
                new UserGameRating { UserId = "user-2", GameId = game.Id, Game = game, Rating = 4 },
                new UserGameRating { UserId = "user-3", GameId = game.Id, Game = game, Rating = 3 });

            await dbContext.SaveChangesAsync();

            // Act
            IEnumerable<GameDto> result = await userGameLibraryService.GetUserLibraryAsync(user.Id);

            // Assert
            GameDto gameDto = result.Single();

            Assert.That(gameDto.AverageRating, Is.EqualTo(4.0m));
            Assert.That(gameDto.RatingCount, Is.EqualTo(3));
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

            await SeedUserAsync(user);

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

            await SeedUserAsync(user);

            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenreAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;
            await SeedGameAsync(game);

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
        public async Task AddGameToLibraryAsyncShouldReturnFalseWhenGameIsAlreadyInUsersLibrary()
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

            await SeedGameLibraryAsync(new UserGameLibrary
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
            await SeedGenreAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;
            await SeedGameAsync(game);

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

            await SeedUserAsync(user);

            // Act
            bool result = await userGameLibraryService.AddGameToLibraryAsync(user.Id, 999);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameLibrary.CountAsync(), Is.Zero);
        }

        [TestCase("")]
        [TestCase(" ")]
        [TestCase(null)]
        public async Task AddGameToLibraryAsyncShouldReturnFalseWhenUserIdIsInvalid(string? userId)
        {
            // Act
            bool result = await userGameLibraryService.AddGameToLibraryAsync(userId!, 1);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameLibrary.CountAsync(), Is.Zero);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public async Task AddGameToLibraryAsyncShouldReturnFalseWhenGameIdIsInvalid(int gameId)
        {
            // Act
            bool result = await userGameLibraryService.AddGameToLibraryAsync("user-1", gameId);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameLibrary.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task IsInLibraryAsyncShouldReturnTrueWhenGameIsInUsersLibrary()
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

            await SeedGameLibraryAsync(new UserGameLibrary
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
        public async Task IsInLibraryAsyncShouldReturnFalseWhenGameIsNotInUsersLibrary()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUserAsync(user);

            // Act
            bool result = await userGameLibraryService.IsInLibraryAsync(user.Id, 1);

            // Assert
            Assert.That(result, Is.False);
        }

        [TestCase("")]
        [TestCase(" ")]
        [TestCase(null)]
        public async Task IsInLibraryAsyncShouldReturnFalseWhenUserIdIsInvalid(string? userId)
        {
            // Act
            bool result = await userGameLibraryService.IsInLibraryAsync(userId!, 1);

            // Assert
            Assert.That(result, Is.False);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public async Task IsInLibraryAsyncShouldReturnFalseWhenGameIdIsInvalid(int gameId)
        {
            // Act
            bool result = await userGameLibraryService.IsInLibraryAsync("user-1", gameId);

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public async Task RemoveFromLibraryAsyncShouldRemoveGameAndAssociatedRecords()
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

            await SeedGameLibraryAsync(new UserGameLibrary
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game
            });

            await dbContext.UserPlayedGames.AddAsync(new UserPlayedGame
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game
            });

            await dbContext.UserGameToPlayNext.AddAsync(new UserGameToPlayNext
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game
            });

            await dbContext.UserGameRatings.AddAsync(new UserGameRating
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game,
                Rating = 5
            });

            await dbContext.SaveChangesAsync();

            // Act
            bool result = await userGameLibraryService.RemoveFromLibraryAsync(user.Id, game.Id);

            // Assert
            Assert.That(result, Is.True);

            Assert.That(await dbContext.UserGameLibrary.CountAsync(), Is.Zero);
            Assert.That(await dbContext.UserPlayedGames.CountAsync(), Is.Zero);
            Assert.That(await dbContext.UserGameToPlayNext.CountAsync(), Is.Zero);
            Assert.That(await dbContext.UserGameRatings.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task RemoveFromLibraryAsyncShouldReturnFalseWhenGameIsNotInUsersLibrary()
        {
            // Arrange
            IdentityUser user = new IdentityUser
            {
                Id = "user-1",
                UserName = "testuser"
            };

            await SeedUserAsync(user);

            // Act
            bool result = await userGameLibraryService.RemoveFromLibraryAsync(user.Id, 1);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameLibrary.CountAsync(), Is.Zero);
        }

        [TestCase("")]
        [TestCase(" ")]
        [TestCase(null)]
        public async Task RemoveFromLibraryAsyncShouldReturnFalseWhenUserIdIsInvalid(string? userId)
        {
            // Act
            bool result = await userGameLibraryService.RemoveFromLibraryAsync(userId!, 1);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameLibrary.CountAsync(), Is.Zero);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public async Task RemoveFromLibraryAsyncShouldReturnFalseWhenGameIdIsInvalid(int gameId)
        {
            // Act
            bool result = await userGameLibraryService.RemoveFromLibraryAsync("user-1", gameId);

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

            await SeedUserAsync(user);
            await SeedUserAsync(anotherUser);

            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenreAsync(genre);

            Game favouriteGame = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            favouriteGame.Genre = genre;

            Game regularGame = GameTestDataFactory.CreateGame(2, "Baldur's Gate 3", genre.Id);
            regularGame.Genre = genre;

            await SeedGameAsync(favouriteGame);
            await SeedGameAsync(regularGame);

            await SeedGameLibraryAsync(new UserGameLibrary
            {
                UserId = user.Id,
                GameId = favouriteGame.Id,
                Game = favouriteGame,
                IsFavourite = true
            });

            await SeedGameLibraryAsync(new UserGameLibrary
            {
                UserId = user.Id,
                GameId = regularGame.Id,
                Game = regularGame,
                IsFavourite = false
            });

            await SeedGameLibraryAsync(new UserGameLibrary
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

            await SeedUserAsync(user);

            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenreAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;

            await SeedGameAsync(game);

            await SeedGameLibraryAsync(new UserGameLibrary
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
        public async Task GetFavouriteGamesAsyncShouldReturnAverageRatingAndRatingCount()
        {
            // Arrange
            IdentityUser user = new IdentityUser 
            {
                Id = "user-1", UserName = "testuser" 
            };

            IdentityUser anotherUser = new IdentityUser
            {
                Id = "user-2",
                UserName = "anotheruser"
            };

            IdentityUser thirdUser = new IdentityUser
            {
                Id = "user-3",
                UserName = "thirduser"
            };

            await SeedUserAsync(user);
            await SeedUserAsync(anotherUser);
            await SeedUserAsync(thirdUser);


            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenreAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;
            await SeedGameAsync(game);

            await SeedGameLibraryAsync(new UserGameLibrary
            {
                UserId = user.Id,
                GameId = game.Id,
                Game = game,
                IsFavourite = true
            });

            await dbContext.UserGameRatings.AddRangeAsync(
                new UserGameRating { UserId = "user-1", GameId = game.Id, Game = game, Rating = 5 },
                new UserGameRating { UserId = "user-2", GameId = game.Id, Game = game, Rating = 4 },
                new UserGameRating { UserId = "user-3", GameId = game.Id, Game = game, Rating = 3 });

            await dbContext.SaveChangesAsync();

            // Act
            IEnumerable<GameDto> result = await userGameLibraryService.GetFavouriteGamesAsync(user.Id);

            // Assert
            GameDto gameDto = result.Single();

            Assert.That(gameDto.AverageRating, Is.EqualTo(4.0m));
            Assert.That(gameDto.RatingCount, Is.EqualTo(3));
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

            await SeedUserAsync(user);

            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenreAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;

            await SeedGameAsync(game);

            await SeedGameLibraryAsync(new UserGameLibrary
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

            await SeedUserAsync(user);

            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenreAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Witcher 3", genre.Id);
            game.Genre = genre;

            await SeedGameAsync(game);

            await SeedGameLibraryAsync(new UserGameLibrary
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

        [Test]
        public async Task ToggleFavouriteAsyncShouldReturnFalseWhenGameIsNotInLibrary()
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
            bool result = await userGameLibraryService.ToggleFavouriteAsync(user.Id, game.Id);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameLibrary
                .AnyAsync(ugl => ugl.UserId == user.Id && ugl.GameId == game.Id), Is.False);
        }

        [TestCase("")]
        [TestCase(" ")]
        [TestCase(null)]
        public async Task ToggleFavouriteAsyncShouldReturnFalseWhenUserIdIsInvalid(string? userId)
        {
            // Arrange
            int gameId = 1;

            // Act
            bool result = await userGameLibraryService.ToggleFavouriteAsync(userId!, gameId);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameLibrary.CountAsync(), Is.Zero);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public async Task ToggleFavouriteAsyncShouldReturnFalseWhenGameIdIsInvalid(int gameId)
        {
            // Arrange
            string userId = "user-1";

            // Act
            bool result = await userGameLibraryService.ToggleFavouriteAsync(userId, gameId);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.UserGameLibrary.CountAsync(), Is.Zero);
        }
    }
}
