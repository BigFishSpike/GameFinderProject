namespace GameFinder.ViewModels.Game
{
    public class GameListPageViewModel
    {
        public List<GameListViewModel> Games { get; set; } = new List<GameListViewModel>();

        public int CurrentPage { get; set; }

        public int TotalPages { get; set; }

        public int TotalItems { get; set; }
    }
}
