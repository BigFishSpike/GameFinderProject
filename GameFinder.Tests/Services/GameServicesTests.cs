namespace GameFinder.Tests.Services
{
    using Data;
    using Data.Models;
    using Data.Models.Enums;
    using GameFinder.Services;
    using GameFinder.Services.DTOs;
    using GameFinder.Tests.Helpers;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging.Abstractions;
    using NUnit.Framework;

    [TestFixture]
    public class GameServiceTests
    {
        private GameFinderDbContext dbContext = null!;
        private GameService gameService = null!;

        [SetUp]
        public void SetUp()
        {
            dbContext = TestDbContextFactory.CreateInMemory();
            gameService = new GameService(dbContext, NullLogger<GameService>.Instance);
        }

        [TearDown]
        public void TearDown()
        {
            dbContext.Database.EnsureDeleted();
            dbContext.Dispose();
        }
        private async Task SeedGenresAsync(params Genre[] genres)
        {
            await dbContext.Genres.AddRangeAsync(genres);
            await dbContext.SaveChangesAsync();
        }

        private async Task SeedGamesAsync(IEnumerable<Game> games)
        {
            await dbContext.Games.AddRangeAsync(games);
            await dbContext.SaveChangesAsync();
        }

        private static GameUpdateDto CreateGameUpdateDto(int id = 1, string name = "Updated game", int genreId = 1)
        {
            return new GameUpdateDto
            {
                Id = id,
                Name = name,
                Description = "Updated description",
                ImageUrl = "new-image.jpg",
                ReleaseDate = new DateOnly(2024, 5, 15),
                GenreId = genreId,

                Difficulties = new List<Difficulty>
                {
                    Difficulty.Hard,
                    Difficulty.Expert
                },

                PlayerOptions = new List<PlayerOption>
                {
                    PlayerOption.OnlineCoOp,
                    PlayerOption.Multiplayer
                },

                Modes = new List<Mode>
                {
                    Mode.PvP,
                    Mode.PvPvE
                }
            };
        }

        [Test]
        public async Task FindGamesShouldReturnRequestedPageWhenNoFiltersAreApplied()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenresAsync(genre);

            List<Game> games = new List<Game>
            {
                new Game { Id = 1, Name = "Test game one", GenreId = 1 },
                new Game { Id = 2, Name = "Test game two", GenreId = 1 },
                new Game { Id = 3, Name = "Test game three", GenreId = 1 },
                new Game { Id = 4, Name = "Test game four", GenreId = 1 },
                new Game { Id = 5, Name = "Test game five", GenreId = 1 }
            };

            await SeedGamesAsync(games);

            GameFindDto criteria = new GameFindDto();

            // Act
            PagedResultDto<GameDto> result = await gameService.FindGames(criteria, 1, 2);

            // Assert
            Assert.That(result.Items.Count(), Is.EqualTo(2));
            Assert.That(result.TotalItems, Is.EqualTo(5));
            Assert.That(result.TotalPages, Is.EqualTo(3));
            Assert.That(result.CurrentPage, Is.EqualTo(1));
        }

        [Test]
        public async Task FindGamesShouldReturnOnlyMatchingGenre()
        {
            // Arrange
            Genre rpg = GameTestDataFactory.CreateGenre(1, "RPG");
            Genre fps = GameTestDataFactory.CreateGenre(2, "FPS");

            await SeedGenresAsync(rpg, fps);

            List<Game> games = new List<Game>
            {
                new Game { Id = 1, Name = "Test game one", GenreId = 1 },
                new Game { Id = 2, Name = "Test game two", GenreId = 2 },
                new Game { Id = 3, Name = "Test game three", GenreId = 1 },
                new Game { Id = 4, Name = "Test game four", GenreId = 2 },
                new Game { Id = 5, Name = "Test game five", GenreId = 1 }
            };

            await SeedGamesAsync(games);

            GameFindDto criteria = new GameFindDto
            {
                Genre = "RPG"
            };

            // Act
            PagedResultDto<GameDto> result = await gameService.FindGames(criteria, 1, 2);

            // Assert
            Assert.That(result.Items.Count(), Is.EqualTo(2));
            Assert.That(result.TotalItems, Is.EqualTo(3));
            Assert.That(result.TotalPages, Is.EqualTo(2));
            Assert.That(result.Items.All(g => g.Name != "Test game two"), Is.True);
        }

        [Test]
        public async Task FindGamesShouldReturnSecondPageWhenRequested()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenresAsync(genre);

            List<Game> games = new List<Game>
            {
                GameTestDataFactory.CreateGame(1, "Test game one"),
                GameTestDataFactory.CreateGame(2, "Test game two"),
                GameTestDataFactory.CreateGame(3, "Test game three"),
                GameTestDataFactory.CreateGame(4, "Test game four"),
                GameTestDataFactory.CreateGame(5, "Test game five")
            };

            await SeedGamesAsync(games);

            GameFindDto criteria = new GameFindDto();

            // Act
            PagedResultDto<GameDto> result = await gameService.FindGames(criteria, 2, 2);

            // Assert
            Assert.That(result.Items.Count(), Is.EqualTo(2));
            Assert.That(result.CurrentPage, Is.EqualTo(2));
            Assert.That(result.TotalItems, Is.EqualTo(5));
            Assert.That(result.TotalPages, Is.EqualTo(3));

            Assert.That(result.Items.Select(g => g.Name).ToList(), Is.EqualTo(new List<string>
            {
                "Test game one",
                "Test game three"
            }));
        }

        [Test]
        public async Task FindGamesShouldReturnOnlyMatchingDifficulty()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenresAsync(genre);

            List<Game> games = new List<Game>
            {
                new Game
                {
                    Id = 1,
                    Name = "Easy game",
                    GenreId = 1,
                    Difficulties = new List<GameDifficulty>
                    {
                        new GameDifficulty { Difficulty = Difficulty.Easy }
                    }
                },
                new Game
                {
                    Id = 2,
                    Name = "Hard game",
                    GenreId = 1,
                    Difficulties = new List<GameDifficulty>
                    {
                        new GameDifficulty { Difficulty = Difficulty.Hard }
                    }
                },
                new Game
                {
                    Id = 3,
                    Name = "Various difficulty game",
                    GenreId = 1,
                    Difficulties = new List<GameDifficulty>
                    {
                        new GameDifficulty { Difficulty = Difficulty.Easy },
                        new GameDifficulty { Difficulty = Difficulty.Hard }
                    }
                }
            };

            await SeedGamesAsync(games);

            GameFindDto criteria = new GameFindDto
            {
                Difficulty = Difficulty.Easy
            };

            // Act
            PagedResultDto<GameDto> result = await gameService.FindGames(criteria, 1, 10);

            // Assert
            Assert.That(result.TotalItems, Is.EqualTo(2));
            Assert.That(result.Items.Select(g => g.Name).ToList(),
                Is.EqualTo(new List<string>
                {
                    "Easy game",
                    "Various difficulty game"
                }));
        }

        [Test]
        public async Task FindGamesShouldReturnOnlyMatchingPlayerOption()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenresAsync(genre);

            List<Game> games = new List<Game>
            {
                new Game
                {
                    Id = 1,
                    Name = "Singleplayer Game",
                    GenreId = 1,
                    PlayerOptions = new List<GamePlayerOption>
                    {
                        new GamePlayerOption
                        {
                            PlayerOption = PlayerOption.Singleplayer
                        }
                    }
                },
                new Game
                {
                    Id = 2,
                    Name = "CoOp Game",
                    GenreId = 1,
                    PlayerOptions = new List<GamePlayerOption>
                    {
                        new GamePlayerOption
                        {
                            PlayerOption = PlayerOption.OnlineCoOp
                        }
                    }
                },
                new Game
                {
                    Id = 3,
                    Name = "Various options game",
                    GenreId = 1,
                    PlayerOptions = new List<GamePlayerOption>
                    {
                        new GamePlayerOption
                        {
                            PlayerOption = PlayerOption.Singleplayer
                        },
                        new GamePlayerOption
                        {
                            PlayerOption = PlayerOption.OnlineCoOp
                        }
                    }
                }
            };

            await SeedGamesAsync(games);

            GameFindDto criteria = new GameFindDto
            {
                PlayerOptions = PlayerOption.Singleplayer
            };

            // Act
            PagedResultDto<GameDto> result = await gameService.FindGames(criteria, 1, 10);

            // Assert
            Assert.That(result.TotalItems, Is.EqualTo(2));

            Assert.That(result.Items.Select(g => g.Name).ToList(),Is.EqualTo(new List<string>
            {
                "Singleplayer Game",
                "Various options game"
            }));
        }

        [Test]
        public async Task FindGamesShouldReturnOnlyMatchingMode()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenresAsync(genre);

            List<Game> games = new List<Game>
            {
                new Game
                {
                    Id = 1,
                    Name = "PvE Game",
                    GenreId = 1,
                    Modes = new List<GameMode>
                    {
                        new GameMode { Mode = Mode.PvE }
                    }
                },
                new Game
                {
                    Id = 2,
                    Name = "PvP Game",
                    GenreId = 1,
                    Modes = new List<GameMode>
                    {
                        new GameMode { Mode = Mode.PvP }
                    }
                },
                new Game
                {
                    Id = 3,
                    Name = "Various modes game",
                    GenreId = 1,
                    Modes = new List<GameMode>
                    {
                        new GameMode { Mode = Mode.PvE },
                        new GameMode { Mode = Mode.PvP }
                    }
                }
            };

            await SeedGamesAsync(games);

            GameFindDto criteria = new GameFindDto
            {
                Mode = Mode.PvE
            };

            // Act
            PagedResultDto<GameDto> result = await gameService.FindGames(criteria, 1, 10);

            // Assert
            Assert.That(result.TotalItems, Is.EqualTo(2));

            Assert.That(result.Items.Select(g => g.Name).ToList(),Is.EqualTo(new List<string>            
            {
                "PvE Game",
                "Various modes game"
            }));
        }

        [Test]
        public async Task FindGamesShouldApplyMultipleFiltersTogether()
        {
            // Arrange
            Genre rpg = GameTestDataFactory.CreateGenre(1, "RPG");
            Genre fps = GameTestDataFactory.CreateGenre(2, "FPS");

            await SeedGenresAsync(rpg, fps);

            List<Game> games = new List<Game>
            {
                new Game
                {
                    Id = 1,
                    Name = "Matching game",
                    GenreId = 1,
                    Difficulties = new List<GameDifficulty>
                    {
                        new GameDifficulty { Difficulty = Difficulty.Hard }
                    },
                    PlayerOptions = new List<GamePlayerOption>
                    {
                        new GamePlayerOption { PlayerOption = PlayerOption.Singleplayer }
                    },
                    Modes = new List<GameMode>
                    {
                        new GameMode { Mode = Mode.PvE }
                    }
                },
                new Game
                {
                    Id = 2,
                    Name = "Wrong genre",
                    GenreId = 2,
                    Difficulties = new List<GameDifficulty>
                    {
                        new GameDifficulty { Difficulty = Difficulty.Hard }
                    },
                    PlayerOptions = new List<GamePlayerOption>
                    {
                        new GamePlayerOption { PlayerOption = PlayerOption.Singleplayer }
                    },
                    Modes = new List<GameMode>
                    {
                        new GameMode { Mode = Mode.PvE }
                    }
                },
                new Game
                {
                    Id = 3,
                    Name = "Wrong difficulty",
                    GenreId = 1,
                    Difficulties = new List<GameDifficulty>
                    {
                        new GameDifficulty { Difficulty = Difficulty.Easy }
                    },
                    PlayerOptions = new List<GamePlayerOption>
                    {
                        new GamePlayerOption { PlayerOption = PlayerOption.Singleplayer }
                    },
                    Modes = new List<GameMode>
                    {
                        new GameMode { Mode = Mode.PvE }
                    }
                }
            };

            await SeedGamesAsync(games);

            GameFindDto criteria = new GameFindDto
            {
                Genre = "RPG",
                Difficulty = Difficulty.Hard,
                PlayerOptions = PlayerOption.Singleplayer,
                Mode = Mode.PvE
            };

            // Act
            PagedResultDto<GameDto> result = await gameService.FindGames(criteria, 1, 10);

            // Assert
            Assert.That(result.TotalItems, Is.EqualTo(1));
            Assert.That(result.Items.Single().Name, Is.EqualTo("Matching game"));
        }

        [Test]
        public async Task FindGamesShouldReturnAverageRatingAndRatingCount()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenresAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Test game", 1);
            await SeedGamesAsync(new List<Game> { game });

            List<IdentityUser> users = new List<IdentityUser>
            {
                new IdentityUser { Id = "user1", UserName = "user1@test.com" },
                new IdentityUser { Id = "user2", UserName = "user2@test.com" },
                new IdentityUser { Id = "user3", UserName = "user3@test.com" }
            };
            await dbContext.Users.AddRangeAsync(users);

            List<UserGameLibrary> libraryEntries = new List<UserGameLibrary>
            {
                GameTestDataFactory.CreateUserGameLibrary("user1", 1),
                GameTestDataFactory.CreateUserGameLibrary("user2", 1),
                GameTestDataFactory.CreateUserGameLibrary("user3", 1)
            };

            await dbContext.UserGameLibrary.AddRangeAsync(libraryEntries);

            List<UserGameRating> ratings = new List<UserGameRating>
            {
                new UserGameRating { UserId = "user1", GameId = 1, Rating = 5 },
                new UserGameRating { UserId = "user2", GameId = 1, Rating = 4 },
                new UserGameRating { UserId = "user3", GameId = 1, Rating = 3 }
            };

            await dbContext.UserGameRatings.AddRangeAsync(ratings);
            await dbContext.SaveChangesAsync();

            GameFindDto criteria = new GameFindDto();

            // Act
            PagedResultDto<GameDto> result = await gameService.FindGames(criteria, 1, 10);

            // Assert
            Assert.That(result.Items.Count(), Is.EqualTo(1));
            Assert.That(result.Items.Single().Name, Is.EqualTo("Test game"));
            Assert.That(result.Items.Single().AverageRating, Is.EqualTo(4.0m));
            Assert.That(result.Items.Single().RatingCount, Is.EqualTo(3));
        }

        [Test]
        public async Task GetGamesListShouldReturnGamesInCorrectOrder()
        {
            // Arrange
            Genre rpg = GameTestDataFactory.CreateGenre(1, "RPG");
            Genre fps = GameTestDataFactory.CreateGenre(2, "FPS");

            await SeedGenresAsync(rpg, fps);

            List<Game> games = new List<Game>
            {
                new Game { Id = 1, Name = "Game 3", GenreId = 1, ImageUrl = "image1.jpg" },
                new Game { Id = 2, Name = "Game 1", GenreId = 2, ImageUrl = "image2.jpg" },
                new Game { Id = 3, Name = "Game 2", GenreId = 1, ImageUrl = "image3.jpg" }
            };

            await SeedGamesAsync(games);

            // Act
            PagedResultDto<GameDto> result = await gameService.GetGamesList(1, 10);

            // Assert
            Assert.That(result.Items.Select(g => g.Name).ToList(), Is.EqualTo(new List<string>
            {
                "Game 3",
                "Game 2",
                "Game 1"
            }));

            Assert.That(result.Items.Select(g => g.GenreName).ToList(), Is.EqualTo(new List<string>
            {
                "RPG",
                "RPG",
                "FPS"
            }));

            Assert.That(result.Items.Select(g => g.ImageUrl).ToList(), Is.EqualTo(new List<string>
            {
                "image1.jpg",
                "image3.jpg",
                "image2.jpg"
            }));

            Assert.That(result.TotalItems, Is.EqualTo(3));
            Assert.That(result.TotalPages, Is.EqualTo(1));
            Assert.That(result.CurrentPage, Is.EqualTo(1));
            Assert.That(result.PageSize, Is.EqualTo(10));
        }

        [Test]
        public async Task GetGamesListShouldReturnEmptyResultWhenNoGamesExist()
        {
            // Act
            PagedResultDto<GameDto> result = await gameService.GetGamesList(1, 10);

            // Assert
            Assert.That(result.Items, Is.Empty);
            Assert.That(result.TotalItems, Is.Zero);
            Assert.That(result.TotalPages, Is.Zero);
            Assert.That(result.CurrentPage, Is.EqualTo(1));
        }

        [Test]
        public async Task GetGamesListShouldReturnEmptyResultWhenRequestedPageIsOutOfRange()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenresAsync(genre);

            List<Game> games = new List<Game>
            {
                GameTestDataFactory.CreateGame(1, "Game one"),
                GameTestDataFactory.CreateGame(2, "Game two"),
                GameTestDataFactory.CreateGame(3, "Game three")
            };

            await SeedGamesAsync(games);

            // Act
            PagedResultDto<GameDto> result = await gameService.GetGamesList(5, 2);

            // Assert
            Assert.That(result.Items, Is.Empty);
            Assert.That(result.TotalItems, Is.EqualTo(3));
            Assert.That(result.TotalPages, Is.EqualTo(2));
            Assert.That(result.CurrentPage, Is.EqualTo(5));
        }

        [Test]
        public async Task GetGamesListShouldReturnRequestedPage()
        {
            // Arrange

            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");

            await SeedGenresAsync(genre);

            List<Game> games = new List<Game>
            {
                new Game { Id = 1, Name = "Game one", GenreId = 1 },
                new Game { Id = 2, Name = "Game two", GenreId = 1 },
                new Game { Id = 3, Name = "Game three", GenreId = 1 },
                new Game { Id = 4, Name = "Game four", GenreId = 1 },
                new Game { Id = 5, Name = "Game five", GenreId = 1 }
            };

            await SeedGamesAsync(games);

            // Act
            PagedResultDto<GameDto> result = await gameService.GetGamesList(2, 2);

            // Assert
            Assert.That(result.Items.Select(g => g.Name).ToList(), Is.EqualTo(new List<string>
            {
                "Game three",
                "Game four"
            }));

            Assert.That(result.TotalItems, Is.EqualTo(5));
            Assert.That(result.TotalPages, Is.EqualTo(3));
            Assert.That(result.CurrentPage, Is.EqualTo(2));
            Assert.That(result.PageSize, Is.EqualTo(2));
        }

        [Test]
        public async Task GetGamesListShouldReturnAverageRatingAndRatingCount()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenresAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Test game", 1);
            await SeedGamesAsync(new List<Game> { game });

            List<IdentityUser> users = new List<IdentityUser>
            {
                new IdentityUser { Id = "user1", UserName = "user1@test.com" },
                new IdentityUser { Id = "user2", UserName = "user2@test.com" },
                new IdentityUser { Id = "user3", UserName = "user3@test.com" }
            };

            await dbContext.Users.AddRangeAsync(users);

            List<UserGameLibrary> libraryEntries = new List<UserGameLibrary>
            {
                GameTestDataFactory.CreateUserGameLibrary("user1", 1),
                GameTestDataFactory.CreateUserGameLibrary("user2", 1),
                GameTestDataFactory.CreateUserGameLibrary("user3", 1)
            };

            await dbContext.UserGameLibrary.AddRangeAsync(libraryEntries);

            List<UserGameRating> ratings = new List<UserGameRating>
            {
                new UserGameRating { UserId = "user1", GameId = 1, Rating = 5 },
                new UserGameRating { UserId = "user2", GameId = 1, Rating = 4 },
                new UserGameRating { UserId = "user3", GameId = 1, Rating = 3 }
            };

            await dbContext.UserGameRatings.AddRangeAsync(ratings);
            await dbContext.SaveChangesAsync();

            // Act
            PagedResultDto<GameDto> result = await gameService.GetGamesList(1, 10);

            // Assert
            Assert.That(result.Items.Count(), Is.EqualTo(1));
            Assert.That(result.Items.Single().AverageRating, Is.EqualTo(4.0m));
            Assert.That(result.Items.Single().RatingCount, Is.EqualTo(3));
        }

        [Test]
        public async Task GetGameDetailsShouldReturnCompleteGameDetails()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");

            await SeedGenresAsync(genre);

            Game game = new Game
            {
                Id = 1,
                Name = "Test RPG",
                Description = "An RPG test game",
                GenreId = 1,
                CreatedByUserId = "test-user-id",
                ImageUrl = "test-image.jpg",
                ReleaseDate = new DateOnly(2024, 5, 15),

                Difficulties = new List<GameDifficulty>
                {
                    new GameDifficulty { Difficulty = Difficulty.Easy },
                    new GameDifficulty { Difficulty = Difficulty.Hard }
                },

                PlayerOptions = new List<GamePlayerOption>
                {
                    new GamePlayerOption { PlayerOption = PlayerOption.Singleplayer },
                    new GamePlayerOption { PlayerOption = PlayerOption.OnlineCoOp }
                },

                Modes = new List<GameMode>
                {
                    new GameMode { Mode = Mode.PvE },
                    new GameMode { Mode = Mode.PvPvE }
                }
            };

            await dbContext.Games.AddAsync(game);
            await dbContext.SaveChangesAsync();
            List<IdentityUser> users = new List<IdentityUser>
            {
                new IdentityUser { Id = "user1", UserName = "user1@test.com" },
                new IdentityUser { Id = "user2", UserName = "user2@test.com" },
                new IdentityUser { Id = "user3", UserName = "user3@test.com" }
            };

            await dbContext.Users.AddRangeAsync(users);

            List<UserGameLibrary> libraryEntries = new List<UserGameLibrary>
            {
                GameTestDataFactory.CreateUserGameLibrary("user1", 1),
                GameTestDataFactory.CreateUserGameLibrary("user2", 1),
                GameTestDataFactory.CreateUserGameLibrary("user3", 1)
            };

            await dbContext.UserGameLibrary.AddRangeAsync(libraryEntries);

            List<UserGameRating> ratings = new List<UserGameRating>
            {
                new UserGameRating { UserId = "user1", GameId = 1, Rating = 5 },
                new UserGameRating { UserId = "user2", GameId = 1, Rating = 4 },
                new UserGameRating { UserId = "user3", GameId = 1, Rating = 3 }
            };

            await dbContext.UserGameRatings.AddRangeAsync(ratings);
            await dbContext.SaveChangesAsync();

            // Act
            GameDetailsDto? result = await gameService.GetGameDetails(1);

            // Assert
            Assert.That(result, Is.Not.Null);

            Assert.That(result!.Id, Is.EqualTo(1));
            Assert.That(result.Name, Is.EqualTo("Test RPG"));
            Assert.That(result.Description, Is.EqualTo("An RPG test game"));
            Assert.That(result.GenreId, Is.EqualTo(1));
            Assert.That(result.CreatedByUserId, Is.EqualTo("test-user-id"));
            Assert.That(result.ImageUrl, Is.EqualTo("test-image.jpg"));
            Assert.That(result.ReleaseDate, Is.EqualTo(new DateOnly(2024, 5, 15)));
            Assert.That(result.AverageRating, Is.EqualTo(4.0m));
            Assert.That(result.RatingCount, Is.EqualTo(3));

            Assert.That(result.Difficulties, Is.EquivalentTo(new List<Difficulty>
            {
                Difficulty.Easy,
                Difficulty.Hard
            }));

            Assert.That(result.PlayerOptions, Is.EquivalentTo(new List<PlayerOption>
            {
                PlayerOption.Singleplayer,
                PlayerOption.OnlineCoOp
            }));

            Assert.That(result.Modes, Is.EquivalentTo(new List<Mode>
            {
                Mode.PvE,
                Mode.PvPvE
            }));
        }

        [Test]
        public async Task GetGameDetailsShouldReturnNullAverageRatingWhenGameHasNoRatings()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenresAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Unrated game");
            await SeedGamesAsync(new[] { game });

            // Act
            GameDetailsDto? result = await gameService.GetGameDetails(1);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.AverageRating, Is.Null);
            Assert.That(result.RatingCount, Is.Zero);
        }

        [Test]
        public async Task GetGameDetailsShouldReturnNullWhenGameDoesNotExist()
        {
            // Act
            GameDetailsDto? result = await gameService.GetGameDetails(999);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task AddGameShouldCreateGameWithAllAssociatedRecords()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");

            await SeedGenresAsync(genre);

            GameAddDto gameDto = new GameAddDto
            {
                Name = "Test RPG",
                Description = "An RPG test game",
                ImageUrl = "test-image.jpg",
                ReleaseDate = new DateOnly(2024, 5, 15),
                GenreId = genre.Id,
                CreatedByUser = "test-user-id",

                Difficulties = new List<Difficulty>
                {
                    Difficulty.Easy,
                    Difficulty.Hard
                },

                PlayerOptions = new List<PlayerOption>
                {
                    PlayerOption.Singleplayer,
                    PlayerOption.OnlineCoOp
                },

                Modes = new List<Mode>
                {
                    Mode.PvE,
                    Mode.PvPvE
                }
            };

            // Act
            int result = await gameService.AddGame(gameDto);

            // Assert
            Game? addedGame = await dbContext.Games
                .Include(g => g.Difficulties)
                .Include(g => g.PlayerOptions)
                .Include(g => g.Modes)
                .SingleOrDefaultAsync(g => g.Id == result);

            Assert.That(result, Is.GreaterThan(0));
            Assert.That(addedGame, Is.Not.Null);

            Assert.That(addedGame!.Name, Is.EqualTo("Test RPG"));
            Assert.That(addedGame.Description, Is.EqualTo("An RPG test game"));
            Assert.That(addedGame.ImageUrl, Is.EqualTo("test-image.jpg"));
            Assert.That(addedGame.ReleaseDate, Is.EqualTo(new DateOnly(2024, 5, 15)));
            Assert.That(addedGame.GenreId, Is.EqualTo(1));
            Assert.That(addedGame.CreatedByUserId, Is.EqualTo("test-user-id"));

            Assert.That(addedGame.Difficulties.Select(d => d.Difficulty), Is.EquivalentTo(new List<Difficulty>
            {
                Difficulty.Easy,
                Difficulty.Hard
            }));

            Assert.That(addedGame.PlayerOptions.Select(p => p.PlayerOption), Is.EquivalentTo(new List<PlayerOption>
            {
                PlayerOption.Singleplayer,
                PlayerOption.OnlineCoOp
            }));

            Assert.That(addedGame.Modes.Select(m => m.Mode), Is.EquivalentTo(new List<Mode>
            {
                Mode.PvE,
                Mode.PvPvE
            }));
        }

        [Test]
        public async Task AddGameShouldRemoveDuplicateSelections()
        {
            // Arrange
            await dbContext.Genres.AddAsync(new Genre
            {
                Id = 1,
                Name = "RPG"
            });

            await dbContext.SaveChangesAsync();

            GameAddDto gameDto = new GameAddDto
            {
                Name = "Duplicate test game",
                GenreId = 1,

                Difficulties = new List<Difficulty>
                {
                    Difficulty.Easy,
                    Difficulty.Easy,
                    Difficulty.Hard
                },

                PlayerOptions = new List<PlayerOption>
                {
                    PlayerOption.Singleplayer,
                    PlayerOption.Singleplayer,
                    PlayerOption.OnlineCoOp
                },
                
                Modes = new List<Mode>
                {
                    Mode.PvE,
                    Mode.PvE,
                    Mode.PvP
                }
            };

            // Act
            int result = await gameService.AddGame(gameDto);

            // Assert
            Game? addedGame = await dbContext.Games
                .Include(g => g.Difficulties)
                .Include(g => g.PlayerOptions)
                .Include(g => g.Modes)
                .SingleOrDefaultAsync(g => g.Id == result);

            Assert.That(addedGame, Is.Not.Null);

            Assert.That(addedGame!.Difficulties.Count, Is.EqualTo(2));
            Assert.That(addedGame.PlayerOptions.Count, Is.EqualTo(2));
            Assert.That(addedGame.Modes.Count, Is.EqualTo(2));
        }

        [Test]
        public async Task AddGameShouldCreateGameWithoutOptionalSelections()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenresAsync(genre);

            GameAddDto gameDto = new GameAddDto
            {
                Name = "Minimal game",
                Description = "A game without optional selections",
                GenreId = 1,
                CreatedByUser = "test-user-id",
                Difficulties = new List<Difficulty>(),
                PlayerOptions = new List<PlayerOption>(),
                Modes = new List<Mode>()
            };

            // Act
            int result = await gameService.AddGame(gameDto);

            // Assert
            Assert.That(result, Is.GreaterThan(0));

            Game? addedGame = await dbContext.Games
                .Include(g => g.Difficulties)
                .Include(g => g.PlayerOptions)
                .Include(g => g.Modes)
                .SingleOrDefaultAsync(g => g.Id == result);

            Assert.That(addedGame, Is.Not.Null);
            Assert.That(addedGame!.Difficulties, Is.Empty);
            Assert.That(addedGame.PlayerOptions, Is.Empty);
            Assert.That(addedGame.Modes, Is.Empty);
        }

        [Test]
        public async Task UpdateGameShouldUpdateGameWhenUserIsOwner()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            Genre newGenre = GameTestDataFactory.CreateGenre(2, "FPS");

            await dbContext.Genres.AddRangeAsync(genre, newGenre);
            await dbContext.SaveChangesAsync();

            Game game = GameTestDataFactory.CreateGame(1, "Original game", genre.Id, "test-user-id");

            await SeedGamesAsync(new[] { game });

            GameUpdateDto gameDto = CreateGameUpdateDto(name: "Owner updated game",genreId: 2);

            // Act
            bool result = await gameService.UpdateGame(gameDto, "test-user-id", false);

            // Assert
            Assert.That(result, Is.True);

            Game? updatedGame = await dbContext.Games
                .Include(g => g.Difficulties)
                .Include(g => g.PlayerOptions)
                .Include(g => g.Modes)
                .SingleOrDefaultAsync(g => g.Id == 1);

            Assert.That(updatedGame, Is.Not.Null);

            Assert.That(updatedGame!.Name, Is.EqualTo("Owner updated game"));
            Assert.That(updatedGame.Description, Is.EqualTo("Updated description"));
            Assert.That(updatedGame.ImageUrl, Is.EqualTo("new-image.jpg"));
            Assert.That(updatedGame.ReleaseDate, Is.EqualTo(new DateOnly(2024, 5, 15)));
            Assert.That(updatedGame.GenreId, Is.EqualTo(2));

            Assert.That(updatedGame.Difficulties.Select(d => d.Difficulty), Is.EquivalentTo(new List<Difficulty>
            {
                Difficulty.Hard,
                Difficulty.Expert
            }));

            Assert.That(updatedGame.PlayerOptions.Select(p => p.PlayerOption), Is.EquivalentTo(new List<PlayerOption>
            {
                PlayerOption.OnlineCoOp,
                PlayerOption.Multiplayer
            }));

            Assert.That(updatedGame.Modes.Select(m => m.Mode), Is.EquivalentTo(new List<Mode>
            {
                Mode.PvP,
                Mode.PvPvE
            }));
        }

        [Test]
        public async Task UpdateGameShouldUpdateGameWhenUserIsAdmin()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");

            await SeedGenresAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Original game", genre.Id, "original-owner");

            await SeedGamesAsync(new[] { game });

            GameUpdateDto gameDto = new GameUpdateDto
            {
                Id = 1,
                Name = "Admin updated game",
                GenreId = 1,
                Difficulties = new List<Difficulty>(),
                PlayerOptions = new List<PlayerOption>(),
                Modes = new List<Mode>()
            };

            // Act
            bool result = await gameService.UpdateGame(gameDto, "admin-user", true);

            // Assert
            Assert.That(result, Is.True);

            Game? updatedGame = await dbContext.Games.SingleOrDefaultAsync(g => g.Id == 1);

            Assert.That(updatedGame, Is.Not.Null);
            Assert.That(updatedGame!.Name, Is.EqualTo("Admin updated game"));

            // The original creator should remain unchanged.
            Assert.That(updatedGame.CreatedByUserId, Is.EqualTo("original-owner"));
        }

        [Test]
        public async Task UpdateGameShouldReturnFalseWhenUserIsNotOwnerOrAdmin()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");

            await SeedGenresAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Original game", genre.Id, "original-owner");

            await SeedGamesAsync(new[] { game });

            GameUpdateDto gameDto = new GameUpdateDto
            {
                Id = 1,
                Name = "Unauthorized update",
                GenreId = 1,
                Difficulties = new List<Difficulty>(),
                PlayerOptions = new List<PlayerOption>(),
                Modes = new List<Mode>()
            };

            // Act
            bool result = await gameService.UpdateGame(gameDto, "another-user", false);

            // Assert
            Assert.That(result, Is.False);

            Game? unchangedGame = await dbContext.Games.SingleOrDefaultAsync(g => g.Id == 1);

            Assert.That(unchangedGame, Is.Not.Null);
            Assert.That(unchangedGame!.Name, Is.EqualTo("Original game"));
        }

        [Test]
        public async Task UpdateGameShouldReturnFalseWhenGameDoesNotExist()
        {
            // Arrange
            GameUpdateDto gameDto = CreateGameUpdateDto(id: 999, name: "Nonexistent game");

            // Act
            bool result = await gameService.UpdateGame(gameDto, "test-user-id", false);

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public async Task UpdateGameShouldRemoveDuplicateSelections()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");

            await SeedGenresAsync(genre);

            Game game = GameTestDataFactory.CreateGame(1, "Original game", genre.Id, "test-user-id");

            await SeedGamesAsync(new[] { game });

            GameUpdateDto gameDto = new GameUpdateDto
            {
                Id = 1,
                Name = "Updated game",
                GenreId = 1,

                Difficulties = new List<Difficulty>
                {
                    Difficulty.Easy,
                    Difficulty.Easy,
                    Difficulty.Hard
                },

                PlayerOptions = new List<PlayerOption>
                {
                    PlayerOption.Singleplayer,
                    PlayerOption.Singleplayer,
                    PlayerOption.OnlineCoOp
                },

                Modes = new List<Mode>
                {
                    Mode.PvE,
                    Mode.PvE,
                    Mode.PvP
                }
            };

            // Act
            bool result = await gameService.UpdateGame(gameDto, "test-user-id", false);

            // Assert
            Assert.That(result, Is.True);

            Game? updatedGame = await dbContext.Games
                .Include(g => g.Difficulties)
                .Include(g => g.PlayerOptions)
                .Include(g => g.Modes)
                .SingleOrDefaultAsync(g => g.Id == 1);

            Assert.That(updatedGame, Is.Not.Null);

            Assert.That(updatedGame!.Difficulties.Count, Is.EqualTo(2));
            Assert.That(updatedGame.PlayerOptions.Count, Is.EqualTo(2));
            Assert.That(updatedGame.Modes.Count, Is.EqualTo(2));
        }

        [Test]
        public async Task UpdateGameShouldClearExistingSelectionsWhenNoSelectionsAreProvided()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenresAsync(genre);

            Game game = new Game
            {
                Id = 1,
                Name = "Original game",
                GenreId = 1,
                CreatedByUserId = "test-user-id",

                Difficulties = new List<GameDifficulty>
                {
                    new GameDifficulty { Difficulty = Difficulty.Easy },
                    new GameDifficulty { Difficulty = Difficulty.Hard }
                },

                PlayerOptions = new List<GamePlayerOption>
                {
                    new GamePlayerOption { PlayerOption = PlayerOption.Singleplayer },
                    new GamePlayerOption { PlayerOption = PlayerOption.OnlineCoOp }
                },

                Modes = new List<GameMode>
                {
                    new GameMode { Mode = Mode.PvE },
                    new GameMode { Mode = Mode.PvP }
                }
            };

            await SeedGamesAsync(new[] { game });

            GameUpdateDto gameDto = new GameUpdateDto
            {
                Id = 1,
                Name = "Updated game",
                GenreId = 1,
                Difficulties = new List<Difficulty>(),
                PlayerOptions = new List<PlayerOption>(),
                Modes = new List<Mode>()
            };

            // Act
            bool result = await gameService.UpdateGame(gameDto, "test-user-id", false);

            // Assert
            Assert.That(result, Is.True);

            Game? updatedGame = await dbContext.Games
                .Include(g => g.Difficulties)
                .Include(g => g.PlayerOptions)
                .Include(g => g.Modes)
                .SingleOrDefaultAsync(g => g.Id == 1);

            Assert.That(updatedGame, Is.Not.Null);
            Assert.That(updatedGame!.Difficulties, Is.Empty);
            Assert.That(updatedGame.PlayerOptions, Is.Empty);
            Assert.That(updatedGame.Modes, Is.Empty);
        }

        [Test]
        public async Task DeleteGameShouldDeleteGameWhenUserIsOwner()
        {
            // Arrange
            Game game = GameTestDataFactory.CreateGame(1, "Game to delete", createdByUserId: "test-user-id");

            await SeedGamesAsync(new[] { game });

            // Act
            bool result = await gameService.DeleteGame(1, "test-user-id", false);

            // Assert
            Assert.That(result, Is.True);

            Game? deletedGame = await dbContext.Games.SingleOrDefaultAsync(g => g.Id == 1);

            Assert.That(deletedGame, Is.Null);
        }

        [Test]
        public async Task DeleteGameShouldDeleteGameWhenUserIsAdmin()
        {
            // Arrange
            Game game = GameTestDataFactory.CreateGame(1, "Game to delete", createdByUserId: "test-user-id");

            await SeedGamesAsync(new[] { game });

            // Act
            bool result = await gameService.DeleteGame(1, "admin-user", true);

            // Assert
            Assert.That(result, Is.True);

            Game? deletedGame = await dbContext.Games.SingleOrDefaultAsync(g => g.Id == 1);

            Assert.That(deletedGame, Is.Null);
        }

        [Test]
        public async Task DeleteGameShouldReturnFalseWhenUserIsNotOwnerOrAdmin()
        {
            // Arrange
            Game game = GameTestDataFactory.CreateGame(1, "Game to delete", createdByUserId: "test-user-id");

            await SeedGamesAsync(new[] { game });

            // Act
            bool result = await gameService.DeleteGame(1, "another-user", false);

            // Assert
            Assert.That(result, Is.False);

            Game? existingGame = await dbContext.Games.SingleOrDefaultAsync(g => g.Id == 1);

            Assert.That(existingGame, Is.Not.Null);
        }

        [Test]
        public async Task DeleteGameShouldReturnFalseWhenGameDoesNotExist()
        {
            // Act
            bool result = await gameService.DeleteGame(999, "test-user-id", false);

            // Assert
            Assert.That(result, Is.False);

            int gamesCount = await dbContext.Games.CountAsync();

            Assert.That(gamesCount, Is.Zero);
        }

        [Test]
        public async Task DeleteGameShouldDeleteAssociatedRecords()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            await SeedGenresAsync(genre);

            Game game = new Game
            {
                Id = 1,
                Name = "Game to delete",
                GenreId = 1,
                CreatedByUserId = "test-user-id",

                Difficulties = new List<GameDifficulty>
        {
            new GameDifficulty { Difficulty = Difficulty.Easy },
            new GameDifficulty { Difficulty = Difficulty.Hard }
        },

                PlayerOptions = new List<GamePlayerOption>
        {
            new GamePlayerOption { PlayerOption = PlayerOption.Singleplayer },
            new GamePlayerOption { PlayerOption = PlayerOption.OnlineCoOp }
        },

                Modes = new List<GameMode>
        {
            new GameMode { Mode = Mode.PvE },
            new GameMode { Mode = Mode.PvP }
        }
            };

            await SeedGamesAsync(new[] { game });

            // Act
            bool result = await gameService.DeleteGame(1, "test-user-id", false);

            // Assert
            Assert.That(result, Is.True);

            Assert.That(await dbContext.Games.CountAsync(), Is.Zero);
            Assert.That(await dbContext.Set<GameDifficulty>().CountAsync(), Is.Zero);
            Assert.That(await dbContext.Set<GamePlayerOption>().CountAsync(), Is.Zero);
            Assert.That(await dbContext.Set<GameMode>().CountAsync(), Is.Zero);
        }
    }
}

