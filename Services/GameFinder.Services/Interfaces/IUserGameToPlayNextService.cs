namespace GameFinder.Services.Interfaces
{
    using GameFinder.Services.DTOs;

    public interface IUserGameToPlayNextService
    {
        Task<IEnumerable<GameDto>> GetGamesToPlayNextAsync(string userId);

        Task<bool> AddGameToPlayNextAsync(string userId, int gameId);

        Task<bool> IsGameToPlayNextAsync(string userId, int gameId);

        Task<bool> RemoveGameFromPlayNextAsync(string userId, int gameId);
    }
}
