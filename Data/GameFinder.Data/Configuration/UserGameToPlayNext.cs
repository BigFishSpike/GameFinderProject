namespace GameFinder.Data.Configurations
{
    using GameFinder.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class UserGameToPlayNextConfiguration : IEntityTypeConfiguration<UserGameToPlayNext>
    {
        public void Configure(EntityTypeBuilder<UserGameToPlayNext> builder)
        {
            builder.HasKey(ug => new { ug.UserId, ug.GameId });

            builder
                .HasOne(ug => ug.User)
                .WithMany()
                .HasForeignKey(ug => ug.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(ug => ug.Game)
                .WithMany()
                .HasForeignKey(ug => ug.GameId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasIndex(ug => ug.GameId);
        }
    }
}