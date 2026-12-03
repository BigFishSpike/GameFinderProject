namespace GameFinder.ViewModels.User
{
    using GameFinder.ViewModels.Game;

    public class UserGameLibraryViewModel
    {
        public List<GameListViewModel> Games { get; set; } = new();
    }
}
