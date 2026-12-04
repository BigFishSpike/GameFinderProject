namespace GameFinder.ViewModels.User
{
    using GameFinder.ViewModels.Game;

    public class UserPlayedGameViewModel
    {
        public List<GameListViewModel> Games { get; set; } = new List<GameListViewModel>();
    }
}