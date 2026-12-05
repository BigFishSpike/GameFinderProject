namespace GameFinder.ViewModels.Game
{
    using GameFinder.Data.Models.Enums;
    using System.ComponentModel.DataAnnotations;

    public class GameDetailsViewModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public string GenreName { get; set; } = null!;

        public List<Difficulty> Difficulties { get; set; } = new List<Difficulty>();

        public List<PlayerOption> PlayerOptions { get; set; } = new List<PlayerOption>();

        public List<Mode> Modes { get; set; } = new List<Mode>();

        public DateOnly ReleaseDate { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsOwner { get; set; }

        public bool IsInLibrary { get; set; }

        public bool IsInPlayNext { get; set; }

        public bool IsPlayed { get; set; }

        public bool IsFavourite { get; set; }

        public int? UserRating { get; set; }

        public decimal? AverageRating { get; set; }

        public int RatingCount { get; set; }
    }
}
