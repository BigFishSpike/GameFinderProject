namespace GameFinder.Data.Configuration
{
    using GameFinder.Data.Models.Enums;
    using GameFinder.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class GameDifficultyConfiguration : IEntityTypeConfiguration<GameDifficulty>
    {
        public static readonly IEnumerable<GameDifficulty> InitialSeedDifficulties = new List<GameDifficulty>()
        {
            new GameDifficulty
            {
                GameId = 1, Difficulty = Difficulty.Easy
            },
            new GameDifficulty
            {
                GameId = 1, Difficulty = Difficulty.Medium
            },
            new GameDifficulty
            {
                GameId = 1, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 2, Difficulty = Difficulty.Easy
            }, 
            new GameDifficulty
            {
                GameId = 2, Difficulty = Difficulty.Medium
            }, 
            new GameDifficulty
            {
                GameId = 2, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 3, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 4, Difficulty = Difficulty.Easy
            },       
            new GameDifficulty
            {
                GameId = 4, Difficulty = Difficulty.Medium 
            },            
            new GameDifficulty
            {
                GameId = 4, Difficulty = Difficulty.Hard
            },
            new GameDifficulty 
            {
                GameId = 5, Difficulty = Difficulty.Easy
            },            
            new GameDifficulty
            {
                GameId = 5, Difficulty = Difficulty.Medium
            },  
            new GameDifficulty
            {
                GameId = 5, Difficulty = Difficulty.Hard
            },
            new GameDifficulty 
            {
                GameId = 6, Difficulty = Difficulty.Hard 
            },        
            new GameDifficulty 
            {
                GameId = 7, Difficulty = Difficulty.Easy       
            },            
            new GameDifficulty
            {
                GameId = 7, Difficulty = Difficulty.Medium
            },    
            new GameDifficulty
            {
                GameId = 7, Difficulty = Difficulty.Hard
            },
            new GameDifficulty 
            {
                GameId = 8, Difficulty = Difficulty.Medium
            },            
            new GameDifficulty
            {
                GameId = 8, Difficulty = Difficulty.Hard
            },
            new GameDifficulty 
            {
                GameId = 9, Difficulty = Difficulty.Hard
            },
            new GameDifficulty 
            {
                GameId = 10, Difficulty = Difficulty.Easy
            },            
            new GameDifficulty
            {
                GameId = 10, Difficulty = Difficulty.Medium
            },           
            new GameDifficulty
            {
                GameId = 10, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 11, Difficulty = Difficulty.Medium
            },            
            new GameDifficulty
            {
                GameId = 11, Difficulty = Difficulty.Hard
            },
            new GameDifficulty 
            {
                GameId = 12, Difficulty = Difficulty.Hard 
            },
            new GameDifficulty
            {
                GameId = 13, Difficulty = Difficulty.Casual
            },            
            new GameDifficulty
            {
                GameId = 13, Difficulty = Difficulty.Easy
            },
            new GameDifficulty
            {
                GameId = 14, Difficulty = Difficulty.Easy
            },              
            new GameDifficulty
            {
                GameId = 14, Difficulty = Difficulty.Medium
            },
            new GameDifficulty
            {
                GameId = 15, Difficulty = Difficulty.Easy
            },
            new GameDifficulty
            {
                GameId = 15, Difficulty = Difficulty.Medium
            },
            new GameDifficulty 
            {
                GameId = 15, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 16, Difficulty = Difficulty.Easy
            },
            new GameDifficulty
            {
                GameId = 16, Difficulty = Difficulty.Medium
            },
            new GameDifficulty
            {
                GameId = 16, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 17, Difficulty = Difficulty.Easy
            },
            new GameDifficulty
            {
                GameId = 17, Difficulty = Difficulty.Medium
            },
            new GameDifficulty
            {
                GameId = 17, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 17, Difficulty = Difficulty.Expert
            }, 
            new GameDifficulty
            {
                GameId = 18, Difficulty = Difficulty.Casual
            }, 
            new GameDifficulty
            {
                GameId = 18, Difficulty = Difficulty.Easy
            },
            new GameDifficulty
            {
                GameId = 18, Difficulty = Difficulty.Medium
            },
            new GameDifficulty
            {
                GameId = 18, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 19, Difficulty = Difficulty.Easy
            },
            new GameDifficulty
            {
                GameId = 19, Difficulty = Difficulty.Medium
            },
            new GameDifficulty
            {
                GameId = 19, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 19, Difficulty = Difficulty.Expert
            },
            new GameDifficulty
            {
                GameId = 20, Difficulty = Difficulty.Easy
            },
            new GameDifficulty
            {
                GameId = 20, Difficulty = Difficulty.Medium
            },
            new GameDifficulty
            {
                GameId = 20, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 20, Difficulty = Difficulty.Expert
            },
            new GameDifficulty
            {
                GameId = 21, Difficulty = Difficulty.Medium
            },
            new GameDifficulty
            {
                GameId = 22, Difficulty = Difficulty.Easy
            },
            new GameDifficulty
            {
                GameId = 22, Difficulty = Difficulty.Medium
            },
            new GameDifficulty
            {
                GameId = 22, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 23, Difficulty = Difficulty.Medium
            },
            new GameDifficulty
            {
                GameId = 23, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 24, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 25, Difficulty = Difficulty.Easy
            },
            new GameDifficulty
            {
                GameId = 25, Difficulty = Difficulty.Medium
            },
            new GameDifficulty
            {
                GameId = 25, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 26, Difficulty = Difficulty.Medium
            }, 
            new GameDifficulty
            {
                GameId = 27, Difficulty = Difficulty.Easy
            },  
            new GameDifficulty
            {
                GameId = 27, Difficulty = Difficulty.Medium
            },
            new GameDifficulty
            {
                GameId = 27, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 28, Difficulty = Difficulty.Casual
            },
            new GameDifficulty
            {
                GameId = 28, Difficulty = Difficulty.Easy
            },
            new GameDifficulty
            {
                GameId = 28, Difficulty = Difficulty.Medium
            },
            new GameDifficulty
            {
                GameId = 28, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 29, Difficulty = Difficulty.Easy
            },
            new GameDifficulty
            {
                GameId = 29, Difficulty = Difficulty.Medium
            },
            new GameDifficulty
            {
                GameId = 29, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 30, Difficulty = Difficulty.Medium
            },
            new GameDifficulty
            {
                GameId = 30, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 31, Difficulty = Difficulty.Casual
            },
            new GameDifficulty
            {
                GameId = 31, Difficulty = Difficulty.Easy
            }, 
            new GameDifficulty
            {
                GameId = 31, Difficulty = Difficulty.Medium
            }, 
            new GameDifficulty
            {
                GameId = 31, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 32, Difficulty = Difficulty.Casual
            },
            new GameDifficulty
            {
                GameId = 33, Difficulty = Difficulty.Casual
            },
            new GameDifficulty
            {
                GameId = 33, Difficulty = Difficulty.Easy
            },
            new GameDifficulty
            {
                GameId = 34, Difficulty = Difficulty.Medium
            }, 
            new GameDifficulty
            {
                GameId = 34, Difficulty = Difficulty.Hard
            }, 
            new GameDifficulty
            {
                GameId = 34, Difficulty = Difficulty.Expert
            }, 
            new GameDifficulty
            {
                GameId = 35, Difficulty = Difficulty.Easy
            },
            new GameDifficulty
            {
                GameId = 35, Difficulty = Difficulty.Medium
            },
            new GameDifficulty
            {
                GameId = 35, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 36, Difficulty = Difficulty.Medium
            },
            new GameDifficulty
            {
                GameId = 36, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 37, Difficulty = Difficulty.Medium
            },
            new GameDifficulty
            {
                GameId = 37, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 38, Difficulty = Difficulty.Casual
            },
            new GameDifficulty
            {
                GameId = 39, Difficulty = Difficulty.Medium
            },
            new GameDifficulty
            {
                GameId = 39, Difficulty = Difficulty.Hard
            },
            new GameDifficulty
            {
                GameId = 40, Difficulty = Difficulty.Medium
            },
            new GameDifficulty
            {
                GameId = 40, Difficulty = Difficulty.Hard
            },
        };

        public void Configure(EntityTypeBuilder<GameDifficulty> builder)
        {
            builder.HasKey(gd => new
            {
                gd.GameId,
                gd.Difficulty,
            });

            builder.HasOne(gd => gd.Game)
                .WithMany(g=> g.Difficulties)
                .HasForeignKey(gd => gd.GameId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(InitialSeedDifficulties);


        }
    }
}
