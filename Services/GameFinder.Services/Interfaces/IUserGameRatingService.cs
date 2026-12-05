namespace GameFinder.Services.Interfaces
{
    using GameFinder.Services.DTOs;

    public interface IUserGameRatingService
    {
        Task<bool> AddOrUpdateRatingAsync(string userId, int gameId, int rating);

        Task<bool> RemoveRatingAsync(string userId, int gameId);

        Task<int?> GetUserGameRatingAsync(string userId, int gameId);

        Task<IEnumerable<GameRatingDto>> GetUserRatingsAsync(string userId);
    }
}
