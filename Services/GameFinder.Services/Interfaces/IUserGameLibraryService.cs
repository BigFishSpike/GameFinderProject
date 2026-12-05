namespace GameFinder.Services.Interfaces
{
    using GameFinder.Services.DTOs;

    public interface IUserGameLibraryService
    {
        Task<bool>  AddGameToLibraryAsync(string userId, int gameId);

        Task<bool> RemoveFromLibraryAsync(string userId, int gameId);

        Task<bool> IsInLibraryAsync(string userId, int gameId);

        Task<bool> ToggleFavouriteAsync(string userId, int gameId);

        Task<IEnumerable<GameDto>> GetUserLibraryAsync(string userId);

        Task<IEnumerable<GameDto>> GetFavouriteGamesAsync(string userId);

    }
}
