namespace GameFinder.ViewModels.Game
{
    using System.ComponentModel.DataAnnotations;

    public class GameRatingViewModel
    {
        [Required]
        public int GameId { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int Rating { get; set; }
    }
}
