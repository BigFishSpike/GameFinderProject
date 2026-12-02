namespace GameFinder.Data.Configuration
{
    using GameFinder.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    public class UserPlayedGameConfiguration : IEntityTypeConfiguration<UserPlayedGame>
    {
        public void Configure(EntityTypeBuilder<UserPlayedGame> entity)
        {
            entity.HasKey(upg => new { upg.UserId, upg.GameId });

            entity.HasOne(upg => upg.User)
                .WithMany()
                .HasForeignKey(upg => upg.UserId);

            entity.HasOne(upg => upg.Game)
                .WithMany()
                .HasForeignKey(upg => upg.GameId);
        }
    }
}
