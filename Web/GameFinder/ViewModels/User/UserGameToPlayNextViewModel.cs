namespace GameFinder.ViewModels.User
{
    using GameFinder.ViewModels.Game;

    public class UserGameToPlayNextViewModel
    {
        public List<GameListViewModel> Games { get; set; } = new List<GameListViewModel>();
    }
}