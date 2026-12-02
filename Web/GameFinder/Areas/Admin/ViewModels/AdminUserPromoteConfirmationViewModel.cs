namespace GameFinder.Areas.Admin.ViewModels
{
    using System.ComponentModel.DataAnnotations;

    public class AdminUserPromoteConfirmationViewModel
    {
        [Required]
        public string Id { get; set; } = null!;

        public string? Email { get; set; }
    }
}
