namespace GameFinder.Data.Configuration
{
    using GameFinder.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class UserGameRatingConfiguration : IEntityTypeConfiguration<UserGameRating>
    {
        public void Configure(EntityTypeBuilder<UserGameRating> entity)
        {
            entity.HasKey(ugr => new { ugr.UserId, ugr.GameId });

            entity.HasOne(ugr => ugr.User)
                .WithMany()
                .HasForeignKey(ugr => ugr.UserId);

            entity.HasOne(ugr => ugr.Game)
                .WithMany()
                .HasForeignKey(ugr => ugr.GameId);

            entity.ToTable("UserGameRatings", table => table
            .HasCheckConstraint("CK_UserGameRatings_Rating","[Rating] >= 1 AND [Rating] <= 5"));
        }
    }
}