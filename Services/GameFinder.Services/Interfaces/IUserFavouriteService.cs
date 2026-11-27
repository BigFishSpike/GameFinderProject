namespace GameFinder.Services.Interfaces
{
    using GameFinder.Services.DTOs;

    public interface IUserFavouriteService
    {
        Task<bool> AddFavouriteAsync(string userId, int gameId);

        Task<bool> RemoveFavouriteAsync(string userId, int gameId);

        Task<bool> IsFavouriteAsync(string userId, int gameId);

        Task<IEnumerable<GameDto>> GetUserFavouritesAsync(string userId);

    }
}
