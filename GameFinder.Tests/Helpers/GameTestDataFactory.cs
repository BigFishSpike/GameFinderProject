namespace GameFinder.Tests.Helpers
{
    using Data.Models;

    public static class GameTestDataFactory
    {
        public static Genre CreateGenre(int id, string name)
        {
            return new Genre
            {
                Id = id,
                Name = name
            };
        }

        public static Game CreateGame(int id, string name, int genreId, string? createdByUserId = null)
        {
            return new Game
            {
                Id = id,
                Name = name,
                GenreId = genreId,
                CreatedByUserId = createdByUserId
            };
        }
    }
}
