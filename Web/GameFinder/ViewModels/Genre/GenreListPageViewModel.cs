namespace GameFinder.ViewModels.Genre
{
    public class GenreListPageViewModel
    {
        public List<GenreListViewModel> Genres { get; set; } = [];

        public int CurrentPage { get; set; }

        public int TotalPages { get; set; }

        public int TotalItems { get; set; }
    }
}
