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

        public static Game CreateGame(int id, string name, int genreId = 1, string? createdByUserId = null)
        {
            return new Game
            {
                Id = id,
                Name = name,
                GenreId = genreId,
                CreatedByUserId = createdByUserId
            };
        }
        public static UserGameLibrary CreateUserGameLibrary(string userId, int gameId)
        {
            return new UserGameLibrary
            {
                UserId = userId,
                GameId = gameId,
                IsFavourite = false
            };
        }
    }
}
