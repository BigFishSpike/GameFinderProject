
namespace GameFinder.Tests.Helpers
{
    using Data;
    using Microsoft.EntityFrameworkCore;

    public static class TestDbContextFactory
    {
        public static GameFinderDbContext CreateInMemory()
        {
            DbContextOptions<GameFinderDbContext> options = new DbContextOptionsBuilder<GameFinderDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;

            return new GameFinderDbContext(options);
        }
    }
}
