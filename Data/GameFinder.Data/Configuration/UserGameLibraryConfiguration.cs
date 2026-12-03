namespace GameFinder.Data.Configuration
{
    using GameFinder.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class UserGameLibraryConfiguration : IEntityTypeConfiguration<UserGameLibrary>
    {
        public void Configure(EntityTypeBuilder<UserGameLibrary> entity)
        {
            entity.ToTable("UserFavourites");

            entity.HasKey(uf => new 
            { 
                uf.UserId, uf.GameId 
            });

            entity.HasOne(uf => uf.User)
                .WithMany()
                .HasForeignKey(uf => uf.UserId);

            entity.HasOne(uf => uf.Game)
                .WithMany()
                .HasForeignKey(uf => uf.GameId);
        }
    }
}
