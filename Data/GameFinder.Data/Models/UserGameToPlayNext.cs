namespace GameFinder.Data.Models
{
    using Microsoft.AspNetCore.Identity;

    public class UserGameToPlayNext
    {
        public string UserId { get; set; } = null!;

        public IdentityUser User { get; set; } = null!;

        public int GameId { get; set; }

        public Game Game { get; set; } = null!;
    }
}
