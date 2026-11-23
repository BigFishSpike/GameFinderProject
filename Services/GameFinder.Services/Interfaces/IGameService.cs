using GameFinder.Services.DTOs;

namespace GameFinder.Services.Interfaces
{
    public interface IGameService
    {
        Task<PagedResultDto<GameDto>> GetGamesList(int page, int pageSize);

        Task<PagedResultDto<GameDto>> FindGames(GameFindDto userRequest, int page, int pageSize);

        Task<GameDetailsDto?> GetGameDetails(int id);

        Task<int> AddGame(GameAddDto gameDto);
        
        Task<bool> UpdateGame(GameUpdateDto gameDto, string userId, bool isAdmin);

        Task<bool> DeleteGame(int id, string userId, bool isAdmin);
    }
}
