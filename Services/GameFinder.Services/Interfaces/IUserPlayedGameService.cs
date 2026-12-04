namespace GameFinder.Services.Interfaces
{
    using GameFinder.Services.DTOs;

    public interface IUserPlayedGameService
    {
        Task<bool> AddPlayedGameAsync(string userId, int gameId);

        Task<bool> RemovePlayedGameAsync(string userId, int gameId);

        Task<bool> IsPlayedAsync(string userId, int gameId);

        Task<IEnumerable<GameDto>> GetUserPlayedGamesAsync(string userId);
    }
}
