namespace GameFinder.Services.Interfaces
{
    using GameFinder.Services.DTOs;

    public interface IGenreService
    {
        Task<PagedResultDto<GenreDto>> GenresGetList(int page, int pageSize);

        Task<IEnumerable<GenreDto>> GenresGetAll();

        Task<GenreDetailsDto?> GenreGetDetails(int id); 

        Task<int> GenreAdd(GenreAddDto genreDto);

        Task<bool> GenreEdit(GenreEditDto genreDto, string userId, bool isAdmin);

        Task<bool> GenreDelete(int id, string userId, int replacementGenreId, bool isAdmin);
    }
}
