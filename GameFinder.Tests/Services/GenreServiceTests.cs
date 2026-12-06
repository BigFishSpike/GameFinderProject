namespace GameFinder.Tests.Services
{
    using GameFinder.Data;
    using GameFinder.Data.Models;
    using GameFinder.Services;
    using GameFinder.Services.DTOs;
    using GameFinder.Tests.Helpers;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging.Abstractions;
    using NUnit.Framework;

    [TestFixture]
    public class GenreServiceTests
    {
        private GameFinderDbContext dbContext = null!;
        private GenreService genreService = null!;

        [SetUp]
        public void SetUp()
        {
            dbContext = TestDbContextFactory.CreateInMemory();
            genreService = new GenreService(dbContext, NullLogger<GenreService>.Instance);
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

        [Test]
        public async Task GenresGetListShouldReturnGenresInCorrectOrder()
        {
            // Arrange
            List<Genre> genres = new List<Genre>
            {
                GameTestDataFactory.CreateGenre(3, "Survival"),
                GameTestDataFactory.CreateGenre(1, "RPG"),
                GameTestDataFactory.CreateGenre(5, "Cleaning"),
                GameTestDataFactory.CreateGenre(2, "FPS")
            };

            await SeedGenresAsync(genres.ToArray());

            // Act
            PagedResultDto<GenreDto> result = await genreService.GenresGetList(1, 10);

            // Assert
            Assert.That(result.Items.Select(g => g.Name).ToList(), Is.EqualTo(new List<string> { "RPG", "FPS", "Survival", "Cleaning" }));
        }

        [Test]
        public async Task GenresGetListShouldReturnRequestedPage()
        {
            // Arrange
            List<Genre> genres = new List<Genre>
            {
                GameTestDataFactory.CreateGenre(1, "RPG"),
                GameTestDataFactory.CreateGenre(2, "FPS"),
                GameTestDataFactory.CreateGenre(3, "Survival"),
                GameTestDataFactory.CreateGenre(4, "Cleaning"),
                GameTestDataFactory.CreateGenre(5, "Roguelike")
            };

            await SeedGenresAsync(genres.ToArray());

            // Act
            PagedResultDto<GenreDto> result = await genreService.GenresGetList(2, 2);

            // Assert
            Assert.That(result.Items.Select(g => g.Name).ToList(), Is.EqualTo(new List<string> { "Survival", "Cleaning" }));

            Assert.That(result.CurrentPage, Is.EqualTo(2));
            Assert.That(result.PageSize, Is.EqualTo(2));
        }

        [Test]
        public async Task GenresGetListShouldReturnCorrectPaginationMetaData()
        {
            // Arrange
            List<Genre> genres = new List<Genre>
            {
                GameTestDataFactory.CreateGenre(1, "RPG"),
                GameTestDataFactory.CreateGenre(2, "FPS"),
                GameTestDataFactory.CreateGenre(3, "Survival"),
                GameTestDataFactory.CreateGenre(4, "Cleaning"),
                GameTestDataFactory.CreateGenre(5, "Roguelike")
            };

            await SeedGenresAsync(genres.ToArray());

            // Act
            PagedResultDto<GenreDto> result = await genreService.GenresGetList(1, 2);

            // Assert
            Assert.That(result.TotalItems, Is.EqualTo(5));
            Assert.That(result.TotalPages, Is.EqualTo(3));
            Assert.That(result.CurrentPage, Is.EqualTo(1));
            Assert.That(result.PageSize, Is.EqualTo(2));
        }

        [Test]
        public async Task GenresGetListShouldReturnEmptyResultWhenNoGenresExist()
        {
            // Act
            PagedResultDto<GenreDto> result = await genreService.GenresGetList(1, 10);

            // Assert
            Assert.That(result.Items, Is.Empty);
            Assert.That(result.TotalItems, Is.Zero);
            Assert.That(result.TotalPages, Is.Zero);
            Assert.That(result.CurrentPage, Is.EqualTo(1));
            Assert.That(result.PageSize, Is.EqualTo(10));
        }

        [Test]
        public async Task GenresGetListShouldReturnEmptyResultWhenRequestedPageIsOutOfRange()
        {
            // Arrange
            List<Genre> genres = new List<Genre>
            {
                GameTestDataFactory.CreateGenre(1, "RPG"),
                GameTestDataFactory.CreateGenre(2, "FPS"),
                GameTestDataFactory.CreateGenre(3, "Survival")
            };

            await SeedGenresAsync(genres.ToArray());

            // Act
            PagedResultDto<GenreDto> result = await genreService.GenresGetList(5, 2);

            // Assert
            Assert.That(result.Items, Is.Empty);
            Assert.That(result.TotalItems, Is.EqualTo(3));
            Assert.That(result.TotalPages, Is.EqualTo(2));
            Assert.That(result.CurrentPage, Is.EqualTo(5));
            Assert.That(result.PageSize, Is.EqualTo(2));
        }

        [Test]
        public async Task GenreGetDetailsShouldReturnCompleteGenreDetails()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            genre.Description = "Role-playing games";
            genre.ImageUrl = "rpg.jpg";
            genre.CreatedByUserId = "test-user-id";

            Game game = GameTestDataFactory.CreateGame(1, "The Witcher 3", 1);

            game.Genre = genre;

            genre.Games.Add(game);

            await SeedGenresAsync(genre);

            // Act
            GenreDetailsDto? result = await genreService.GenreGetDetails(1);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Id, Is.EqualTo(1));
            Assert.That(result.Name, Is.EqualTo("RPG"));
            Assert.That(result.Description, Is.EqualTo("Role-playing games"));
            Assert.That(result.ImageUrl, Is.EqualTo("rpg.jpg"));
            Assert.That(result.CreatedByUserId, Is.EqualTo("test-user-id"));

            Assert.That(result.Games, Has.Count.EqualTo(1));
            Assert.That(result.Games[0].Name, Is.EqualTo("The Witcher 3"));
        }

        [Test]
        public async Task GenreGetDetailsShouldReturnGamesInAlphabeticalOrder()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");

            Game game1 = GameTestDataFactory.CreateGame(1, "The Witcher 3", 1);
            Game game2 = GameTestDataFactory.CreateGame(2, "Baldur's Gate 3", 1);
            Game game3 = GameTestDataFactory.CreateGame(3, "Generic RPG", 1);

            genre.Games.Add(game1);
            genre.Games.Add(game2);
            genre.Games.Add(game3);

            await SeedGenresAsync(genre);

            // Act
            GenreDetailsDto? result = await genreService.GenreGetDetails(1);

            // Assert
            Assert.That(result, Is.Not.Null);

            Assert.That(result!.Games.Select(g => g.Name).ToList(), Is.EqualTo(new[]
            {      
                "Baldur's Gate 3",
                "Generic RPG",
                "The Witcher 3"
            }));
        }

        [Test]
        public async Task GenreGetDetailsShouldReturnNullWhenGenreDoesNotExist()
        {
            // Act
            GenreDetailsDto? result = await genreService.GenreGetDetails(999);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GenreGetDetailsShouldReturnAverageRatingAndRatingCount()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            Game game = GameTestDataFactory.CreateGame(1, "The Witcher 3", 1);

            genre.Games.Add(game);

            await SeedGenresAsync(genre);

            await dbContext.UserGameRatings.AddRangeAsync(
                new UserGameRating { UserId = "user-1", GameId = 1, Rating = 5 },
                new UserGameRating { UserId = "user-2", GameId = 1, Rating = 4 },
                new UserGameRating { UserId = "user-3", GameId = 1, Rating = 3 }
            );

            await dbContext.SaveChangesAsync();

            // Act
            GenreDetailsDto? result = await genreService.GenreGetDetails(1);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Games, Has.Count.EqualTo(1));
            Assert.That(result.Games[0].AverageRating, Is.EqualTo(4.0m));
            Assert.That(result.Games[0].RatingCount, Is.EqualTo(3));
        }

        [Test]
        public async Task GenreAddShouldCreateGenreSuccessfully()
        {
            // Arrange
            GenreAddDto genreDto = new GenreAddDto
            {
                Name = "Metroidvania",
                Description = "Like the original Metroid series - lots of running and jumping!",
                ImageUrl = "metroidvania.jpg",
                CreatedByUserId = "test-user-id"
            };

            // Act
            int result = await genreService.GenreAdd(genreDto);

            // Assert
            Assert.That(result, Is.GreaterThan(0));

            Genre? addedGenre = await dbContext.Genres.SingleOrDefaultAsync(g => g.Id == result);

            Assert.That(addedGenre, Is.Not.Null);
            Assert.That(addedGenre!.Name, Is.EqualTo("Metroidvania"));
            Assert.That(addedGenre.Description, Is.EqualTo("Like the original Metroid series - lots of running and jumping!"));
            Assert.That(addedGenre.ImageUrl, Is.EqualTo("metroidvania.jpg"));
            Assert.That(addedGenre.CreatedByUserId, Is.EqualTo("test-user-id"));
        }

        [Test]
        public async Task GenreAddShouldReturnZeroWhenNameAlreadyExists()
        {
            // Arrange
            Genre existingGenre = GameTestDataFactory.CreateGenre(1, "RPG");

            await SeedGenresAsync(existingGenre);

            GenreAddDto genreDto = new GenreAddDto
            {
                Name = "RPG",
                Description = "Another RPG description",
                ImageUrl = "another-rpg.jpg",
                CreatedByUserId = "another-user"
            };

            // Act
            int result = await genreService.GenreAdd(genreDto);

            // Assert
            Assert.That(result, Is.Zero);

            List<Genre> genres = await dbContext.Genres.ToListAsync();

            Assert.That(genres, Has.Count.EqualTo(1));
            Assert.That(genres[0].Name, Is.EqualTo("RPG"));
        }

        [Test]
        public async Task GenreEditShouldUpdateGenreWhenUserIsOwner()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            genre.Description = "Old description";
            genre.ImageUrl = "old-image.jpg";
            genre.CreatedByUserId = "test-user-id";

            await SeedGenresAsync(genre);

            GenreEditDto genreDto = new GenreEditDto
            {
                Id = 1,
                Name = "Role-playing",
                Description = "Updated description",
                ImageUrl = "updated-image.jpg"
            };

            // Act
            bool result = await genreService.GenreEdit(genreDto, "test-user-id", false);

            // Assert
            Assert.That(result, Is.True);

            Genre? updatedGenre = await dbContext.Genres.SingleOrDefaultAsync(g => g.Id == 1);

            Assert.That(updatedGenre, Is.Not.Null);
            Assert.That(updatedGenre!.Name, Is.EqualTo("Role-playing"));
            Assert.That(updatedGenre.Description, Is.EqualTo("Updated description"));
            Assert.That(updatedGenre.ImageUrl, Is.EqualTo("updated-image.jpg"));
            Assert.That(updatedGenre.CreatedByUserId, Is.EqualTo("test-user-id"));
        }

        [Test]
        public async Task GenreEditShouldUpdateGenreWhenUserIsAdmin()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            genre.Description = "Old description";
            genre.CreatedByUserId = "original-owner";

            await SeedGenresAsync(genre);

            GenreEditDto genreDto = new GenreEditDto
            {
                Id = 1,
                Name = "Role-playing",
                Description = "Updated description",
                ImageUrl = "updated-image.jpg"
            };

            // Act
            bool result = await genreService.GenreEdit(genreDto, "admin-user", true);

            // Assert
            Assert.That(result, Is.True);

            Genre? updatedGenre = await dbContext.Genres.SingleOrDefaultAsync(g => g.Id == 1);

            Assert.That(updatedGenre, Is.Not.Null);
            Assert.That(updatedGenre!.Name, Is.EqualTo("Role-playing"));
            Assert.That(updatedGenre.Description, Is.EqualTo("Updated description"));
            Assert.That(updatedGenre.CreatedByUserId, Is.EqualTo("original-owner"));
        }

        [Test]
        public async Task GenreEditShouldReturnFalseWhenUserIsNotOwnerOrAdmin()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            genre.Description = "Original description";
            genre.CreatedByUserId = "original-owner";

            await SeedGenresAsync(genre);

            GenreEditDto genreDto = new GenreEditDto
            {
                Id = 1,
                Name = "Updated RPG",
                Description = "Updated description",
                ImageUrl = "updated-image.jpg"
            };

            // Act
            bool result = await genreService.GenreEdit(genreDto, "another-user", false);

            // Assert
            Assert.That(result, Is.False);

            Genre? unchangedGenre = await dbContext.Genres.SingleOrDefaultAsync(g => g.Id == 1);

            Assert.That(unchangedGenre, Is.Not.Null);
            Assert.That(unchangedGenre!.Name, Is.EqualTo("RPG"));
            Assert.That(unchangedGenre.Description, Is.EqualTo("Original description"));
        }

        [Test]
        public async Task GenreEditShouldReturnFalseWhenGenreDoesNotExist()
        {
            // Arrange
            GenreEditDto genreDto = new GenreEditDto
            {
                Id = 999,
                Name = "Updated RPG",
                Description = "Updated description",
                ImageUrl = "updated-image.jpg"
            };

            // Act
            bool result = await genreService.GenreEdit(genreDto, "test-user-id", false);

            // Assert
            Assert.That(result, Is.False);

            int genresCount = await dbContext.Genres.CountAsync();

            Assert.That(genresCount, Is.Zero);
        }

        [Test]
        public async Task GenreEditShouldReturnFalseWhenNameAlreadyExists()
        {
            // Arrange
            Genre genre1 = GameTestDataFactory.CreateGenre(1, "RPG");
            genre1.CreatedByUserId = "test-user-id";

            Genre genre2 = GameTestDataFactory.CreateGenre(2, "FPS");
            genre2.CreatedByUserId = "test-user-id";

            await SeedGenresAsync(genre1, genre2);

            GenreEditDto genreDto = new GenreEditDto
            {
                Id = 2,
                Name = "RPG",
                Description = "Updated description",
                ImageUrl = "updated-image.jpg"
            };

            // Act
            bool result = await genreService.GenreEdit(genreDto, "test-user-id", false);

            // Assert
            Assert.That(result, Is.False);

            Genre? unchangedGenre = await dbContext.Genres.SingleOrDefaultAsync(g => g.Id == 2);

            Assert.That(unchangedGenre, Is.Not.Null);
            Assert.That(unchangedGenre!.Name, Is.EqualTo("FPS"));
        }

        [Test]
        public async Task GenreEditShouldAllowExistingNameWhenEditingSameGenre()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            genre.CreatedByUserId = "test-user-id";

            await SeedGenresAsync(genre);

            GenreEditDto genreDto = new GenreEditDto
            {
                Id = 1,
                Name = "RPG",
                Description = "Updated description",
                ImageUrl = "updated-image.jpg"
            };

            // Act
            bool result = await genreService.GenreEdit(genreDto, "test-user-id", false);

            // Assert
            Assert.That(result, Is.True);

            Genre? updatedGenre = await dbContext.Genres.SingleOrDefaultAsync(g => g.Id == 1);

            Assert.That(updatedGenre, Is.Not.Null);
            Assert.That(updatedGenre!.Name, Is.EqualTo("RPG"));
            Assert.That(updatedGenre.Description, Is.EqualTo("Updated description"));
        }

        [Test]
        public async Task GenreDeleteShouldDeleteGenreWhenUserIsOwner()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            genre.CreatedByUserId = "test-user-id";

            Genre replacementGenre = GameTestDataFactory.CreateGenre(2, "FPS");

            await SeedGenresAsync(genre, replacementGenre);

            // Act
            bool result = await genreService.GenreDelete(1, "test-user-id", 2, false);

            // Assert
            Assert.That(result, Is.True);

            Genre? deletedGenre = await dbContext.Genres.SingleOrDefaultAsync(g => g.Id == 1);

            Assert.That(deletedGenre, Is.Null);

            Genre? existingReplacement = await dbContext.Genres.SingleOrDefaultAsync(g => g.Id == 2);

            Assert.That(existingReplacement, Is.Not.Null);
        }

        [Test]
        public async Task GenreDeleteShouldDeleteGenreWhenUserIsAdmin()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            genre.CreatedByUserId = "original-owner";

            Genre replacementGenre = GameTestDataFactory.CreateGenre(2, "FPS");

            await SeedGenresAsync(genre, replacementGenre);

            // Act
            bool result = await genreService.GenreDelete(1, "admin-user", 2, true);

            // Assert
            Assert.That(result, Is.True);

            Genre? deletedGenre = await dbContext.Genres.SingleOrDefaultAsync(g => g.Id == 1);

            Assert.That(deletedGenre, Is.Null);

            Genre? existingReplacement = await dbContext.Genres.SingleOrDefaultAsync(g => g.Id == 2);

            Assert.That(existingReplacement, Is.Not.Null);
        }

        [Test]
        public async Task GenreDeleteShouldReturnFalseWhenUserIsNotOwnerOrAdmin()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            genre.CreatedByUserId = "original-owner";

            Genre replacementGenre = GameTestDataFactory.CreateGenre(2, "FPS");

            await SeedGenresAsync(genre, replacementGenre);

            // Act
            bool result = await genreService.GenreDelete(1, "another-user", 2, false);

            // Assert
            Assert.That(result, Is.False);

            Genre? existingGenre = await dbContext.Genres.SingleOrDefaultAsync(g => g.Id == 1);

            Assert.That(existingGenre, Is.Not.Null);
            Assert.That(existingGenre!.Name, Is.EqualTo("RPG"));

            int genresCount = await dbContext.Genres.CountAsync();

            Assert.That(genresCount, Is.EqualTo(2));
        }

        [Test]
        public async Task GenreDeleteShouldReturnFalseWhenGenreDoesNotExist()
        {
            // Arrange
            Genre replacementGenre = GameTestDataFactory.CreateGenre(2, "FPS");

            await SeedGenresAsync(replacementGenre);

            // Act
            bool result = await genreService.GenreDelete(999, "test-user-id", 2, false);

            // Assert
            Assert.That(result, Is.False);

            int genresCount = await dbContext.Genres.CountAsync();

            Assert.That(genresCount, Is.EqualTo(1));
        }

        [Test]
        public async Task GenreDeleteShouldReturnFalseWhenReplacementGenreIsSameAsGenreBeingDeleted()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            genre.CreatedByUserId = "test-user-id";

            await SeedGenresAsync(genre);

            // Act
            bool result = await genreService.GenreDelete(1, "test-user-id", 1, false);

            // Assert
            Assert.That(result, Is.False);

            Genre? existingGenre = await dbContext.Genres.SingleOrDefaultAsync(g => g.Id == 1);

            Assert.That(existingGenre, Is.Not.Null);
            Assert.That(existingGenre!.Name, Is.EqualTo("RPG"));
        }

        [Test]
        public async Task GenreDeleteShouldReturnFalseWhenReplacementGenreDoesNotExist()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            genre.CreatedByUserId = "test-user-id";

            await SeedGenresAsync(genre);

            // Act
            bool result = await genreService.GenreDelete(1, "test-user-id", 999, false);

            // Assert
            Assert.That(result, Is.False);

            Genre? existingGenre = await dbContext.Genres.SingleOrDefaultAsync(g => g.Id == 1);

            Assert.That(existingGenre, Is.Not.Null);
            Assert.That(existingGenre!.Name, Is.EqualTo("RPG"));

            int genresCount = await dbContext.Genres.CountAsync();

            Assert.That(genresCount, Is.EqualTo(1));
        }

        [Test]
        public async Task GenreDeleteShouldReassignGamesToReplacementGenre()
        {
            // Arrange
            Genre genre = GameTestDataFactory.CreateGenre(1, "RPG");
            genre.CreatedByUserId = "test-user-id";

            Genre replacementGenre = GameTestDataFactory.CreateGenre(2, "FPS");

            Game game1 = GameTestDataFactory.CreateGame(1, "The Witcher 3", 1);
            Game game2 = GameTestDataFactory.CreateGame(2, "Baldur's Gate 3", 1);

            genre.Games.Add(game1);
            genre.Games.Add(game2);

            await SeedGenresAsync(genre, replacementGenre);

            // Act
            bool result = await genreService.GenreDelete(1, "test-user-id", 2, false);

            // Assert
            Assert.That(result, Is.True);

            Genre? deletedGenre = await dbContext.Genres.SingleOrDefaultAsync(g => g.Id == 1);

            Assert.That(deletedGenre, Is.Null);

            List<Game> reassignedGames = await dbContext.Games
                .OrderBy(g => g.Id)
                .ToListAsync();

            Assert.That(reassignedGames, Has.Count.EqualTo(2));

            Assert.That(reassignedGames[0].GenreId, Is.EqualTo(2));
            Assert.That(reassignedGames[1].GenreId, Is.EqualTo(2));
        }

        [Test]
        public async Task GenresGetAllShouldReturnGenresInCorrectOrder()
        {
            // Arrange
            Genre genre1 = GameTestDataFactory.CreateGenre(3, "Survival");
            genre1.ImageUrl = "survival.jpg";

            Genre genre2 = GameTestDataFactory.CreateGenre(1, "RPG");
            genre2.ImageUrl = "rpg.jpg";

            Genre genre3 = GameTestDataFactory.CreateGenre(2, "FPS");
            genre3.ImageUrl = "fps.jpg";

            await SeedGenresAsync(genre1, genre2, genre3);

            // Act
            IEnumerable<GenreDto> result = await genreService.GenresGetAll();

            // Assert
            List<GenreDto> genres = result.ToList();

            Assert.That(genres, Has.Count.EqualTo(3));

            Assert.That(genres.Select(g => g.Name),Is.EqualTo(new[] { "RPG", "FPS", "Survival" }));

            Assert.That(genres[0].ImageUrl, Is.EqualTo("rpg.jpg"));
            Assert.That(genres[1].ImageUrl, Is.EqualTo("fps.jpg"));
            Assert.That(genres[2].ImageUrl, Is.EqualTo("survival.jpg"));
        }

        [Test]
        public async Task GenresGetAllShouldReturnEmptyCollectionWhenNoGenresExist()
        {
            // Act
            IEnumerable<GenreDto> result = await genreService.GenresGetAll();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.Empty);
        }
    }
}