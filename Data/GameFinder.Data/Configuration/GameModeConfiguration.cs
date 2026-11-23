namespace GameFinder.Data.Configuration
{
    using GameFinder.Data.Models.Enums;
    using GameFinder.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class GameModeConfiguration : IEntityTypeConfiguration<GameMode>
    {
        public static readonly IEnumerable<GameMode> InitialSeedModes = new List<GameMode>()
        {
            new GameMode
            {
                GameId = 1, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 2, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 3, Mode = Mode.PvE
            },            
            new GameMode
            {
                GameId = 3, Mode = Mode.PvP
            },
            new GameMode
            {
                GameId = 4, Mode = Mode.PvE
            },          
            new GameMode
            {
                GameId = 5, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 5, Mode = Mode.PvP
            },
            new GameMode
            {
                GameId = 6, Mode = Mode.PvP
            },
            new GameMode
            {
                GameId = 7, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 8, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 9, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 10, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 11, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 11, Mode = Mode.PvP
            },
            new GameMode
            {
                GameId = 12, Mode = Mode.PvE
            },  
            new GameMode
            {
                GameId = 12, Mode = Mode.PvP
            },
            new GameMode
            {
                GameId = 12, Mode = Mode.PvPvE
            },
            new GameMode
            {
                GameId = 13, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 14, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 15, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 16, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 17, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 18, Mode = Mode.PvE
            }, 
            new GameMode
            {
                GameId = 19, Mode = Mode.PvE
            },  
            new GameMode
            {
                GameId = 19, Mode = Mode.PvP
            },
            new GameMode
            {
                GameId = 20, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 21, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 21, Mode = Mode.PvP
            },
            new GameMode
            {
                GameId = 22, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 22, Mode = Mode.PvP
            },
            new GameMode
            {
                GameId = 22, Mode = Mode.PvPvE
            },
            new GameMode
            {
                GameId = 23, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 23, Mode = Mode.PvP
            },
            new GameMode
            {
                GameId = 24, Mode = Mode.PvP
            },
            new GameMode
            {
                GameId = 24, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 25, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 26, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 27, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 28, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 29, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 30, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 31, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 32, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 33, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 34, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 35, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 36, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 37, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 38, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 39, Mode = Mode.PvE
            },
            new GameMode
            {
                GameId = 40, Mode = Mode.PvE
            },

        };
        public void Configure(EntityTypeBuilder<GameMode> builder)
        {
            builder.HasKey(gm => new
            {
                gm.GameId,
                gm.Mode,
            });

            builder.HasOne(gm => gm.Game)
                .WithMany(g => g.Modes)
                .HasForeignKey(gm => gm.GameId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(InitialSeedModes);
        }
    }
}
