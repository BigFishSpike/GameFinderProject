namespace GameFinder.ViewModels.Game
{
    using Data.Models.Enums;
    using ViewModels.Genre;

    public class GameSearchViewModel
    {
        public string? Genre { get; set; }

        public PlayerOption? PlayerOption { get; set; }

        public Mode? Mode { get; set; }

        public Difficulty? Difficulty { get; set; }

        public List<GameListViewModel> Games { get; set; } = new List<GameListViewModel>();

        public List<GenreListViewModel> Genres { get; set; } = new List<GenreListViewModel>();

        public bool Searched { get; set; }

        public int CurrentPage { get; set; } = 1;

        public int TotalPages { get; set; }

        public int TotalItems { get; set; }
    }
}
