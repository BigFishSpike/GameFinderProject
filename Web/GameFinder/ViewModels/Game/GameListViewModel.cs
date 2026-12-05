namespace GameFinder.ViewModels.Game
{
    using System.ComponentModel.DataAnnotations;

    public class GameListViewModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        public string? ImageUrl { get; set; }

        [Required]
        public string GenreName { get; set; } = null!;

        public decimal? AverageRating { get; set; }

        public int RatingCount { get; set; }
    }
}
