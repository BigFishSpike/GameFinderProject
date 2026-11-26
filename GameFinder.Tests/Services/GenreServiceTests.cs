namespace GameFinder.Tests.Services
{
    using GameFinder.Data;
    using GameFinder.Data.Models;
    using GameFinder.Services;
    using GameFinder.Services.DTOs;
    using GameFinder.Tests.Helpers;
    using Microsoft.EntityFrameworkCore;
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
            genreService = new GenreService(dbContext);
        }

        [TearDown]
        public void TearDown()
        {
            dbContext.Database.EnsureDeleted();
            dbContext.Dispose();
        }

        private async Task SeedGenres(params Genre[] genres)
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

            await SeedGenres(genres.ToArray());

            // Act
            PagedResultDto<GenreDto> result = await genreService.GenresGetList(1, 10);

            // Assert
            Assert.That(result.Items.Select(g => g.Name), Is.EqualTo(new List<string> { "RPG", "FPS", "Survival", "Cleaning" }));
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

            await SeedGenres(genres.ToArray());

            // Act
            PagedResultDto<GenreDto> result = await genreService.GenresGetList(2, 2);

            // Assert
            Assert.That(result.Items.Select(g => g.Name), Is.EqualTo(new List<string> { "Survival", "Cleaning" }));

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

            await SeedGenres(genres.ToArray());

            // Act
            PagedResultDto<GenreDto> result = await genreService.GenresGetList(1, 2);

            // Assert
            Assert.That(result.TotalItems, Is.EqualTo(5));
            Assert.That(result.TotalPages, Is.EqualTo(3));
            Assert.That(result.CurrentPage, Is.EqualTo(1));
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

            await SeedGenres(genre);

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

            await SeedGenres(genre);

            // Act
            GenreDetailsDto? result = await genreService.GenreGetDetails(1);

            // Assert
            Assert.That(result, Is.Not.Null);

            Assert.That(result!.Games.Select(g => g.Name), Is.EqualTo(new[]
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

            await SeedGenres(existingGenre);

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


    }
}