namespace GameFinder.Infrastructure.Identity
{
    using GameFinder.Data;
    using GameFinder.Data.Models;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;

    public static class DemoDataSeeder
    {
        private static readonly List<DemoUserProfile> DemoUsers = new()
        {
            new DemoUserProfile
            {
                Email = "demo.player@example.com",
                LibraryGameIds = new[] { 1, 2, 3, 7, 8, 16, 20, 26, 30, 34 },
                FavouriteGameIds = new[] { 1, 2, 20 },
                PlayedGameIds = new[] { 1, 2, 7, 8 },
                GamesToPlayNextIds = new[] { 3, 16, 26, 30 },
                Ratings = new Dictionary<int, int>
                {
                    { 1, 5 },
                    { 2, 5 },
                    { 7, 4 },
                    { 8, 4 },
                    { 20, 5 }
                }
            },

            new DemoUserProfile
            {
                Email = "demo.collector@example.com",
                LibraryGameIds = new[]
                {
                    4, 5, 6, 9, 10, 11, 12, 13, 14, 15,
                    17, 18, 19, 21, 22, 23, 24, 25, 27, 28,
                    29, 31, 32, 33, 35, 36, 37, 38, 39, 40
                },
                FavouriteGameIds = new[] { 4, 17, 18, 31, 32, 38 },
                PlayedGameIds = new[] { 4, 5, 9, 10, 13, 17, 18, 23, 31, 32 },
                GamesToPlayNextIds = new[] { 6, 11, 19, 22, 27, 29, 35, 39 },
                Ratings = new Dictionary<int, int>
                {
                    { 4, 5 },
                    { 5, 4 },
                    { 9, 4 },
                    { 13, 5 },
                    { 17, 5 },
                    { 18, 4 },
                    { 23, 5 },
                    { 31, 4 },
                    { 32, 5 },
                    { 38, 4 }
                }
            },

            new DemoUserProfile
            {
                Email = "demo.admin@example.com",
                LibraryGameIds = new[] { 1, 6, 20, 26, 35, 40 },
                FavouriteGameIds = new[] { 20, 26 },
                PlayedGameIds = new[] { 1, 20 },
                GamesToPlayNextIds = new[] { 35, 40 },
                Ratings = new Dictionary<int, int>
                {
                    { 1, 4 },
                    { 20, 5 },
                    { 26, 5 }
                }
            }
        };

        public static async Task SeedAsync(GameFinderDbContext context, UserManager<IdentityUser> userManager)
        {
            HashSet<int> existingGameIds = await context.Games
                .Select(g => g.Id)
                .ToHashSetAsync();

            if (existingGameIds.Count == 0)
            {
                return;
            }

            foreach (DemoUserProfile profile in DemoUsers)
            {
                IdentityUser? user = await userManager.FindByEmailAsync(profile.Email);

                if (user == null)
                {
                    throw new InvalidOperationException($"Demo user '{profile.Email}' could not be found. Seed demo users before demo activity.");
                }

                HashSet<int> libraryGameIds = profile.LibraryGameIds
                    .Where(existingGameIds.Contains)
                    .ToHashSet();

                HashSet<int> favouriteGameIds = profile.FavouriteGameIds
                    .Where(libraryGameIds.Contains)
                    .ToHashSet();

                List<UserGameLibrary> libraryEntries = await context.UserGameLibrary
                    .Where(ugl => ugl.UserId == user.Id)
                    .ToListAsync();

                HashSet<int> existingLibraryGameIds = libraryEntries
                    .Select(ugl => ugl.GameId)
                    .ToHashSet();

                foreach (int gameId in libraryGameIds)
                {
                    if (!existingLibraryGameIds.Contains(gameId))
                    {
                        context.UserGameLibrary.Add(new UserGameLibrary
                        {
                            UserId = user.Id,
                            GameId = gameId,
                            IsFavourite = favouriteGameIds.Contains(gameId)
                        });

                        existingLibraryGameIds.Add(gameId);
                    }
                }

                foreach (UserGameLibrary entry in libraryEntries)
                {
                    if (favouriteGameIds.Contains(entry.GameId))
                    {
                        entry.IsFavourite = true;
                    }
                }

                HashSet<int> playedGameIds = profile.PlayedGameIds
                    .Where(libraryGameIds.Contains)
                    .ToHashSet();

                HashSet<int> existingPlayedGameIds = await context.UserPlayedGames
                    .Where(upg => upg.UserId == user.Id)
                    .Select(upg => upg.GameId)
                    .ToHashSetAsync();

                foreach (int gameId in playedGameIds)
                {
                    if (!existingPlayedGameIds.Contains(gameId))
                    {
                        context.UserPlayedGames.Add(new UserPlayedGame
                        {
                            UserId = user.Id,
                            GameId = gameId
                        });
                    }
                }

                HashSet<int> nextGameIds = profile.GamesToPlayNextIds
                    .Where(libraryGameIds.Contains)
                    .ToHashSet();

                HashSet<int> existingNextGameIds = await context.UserGameToPlayNext
                    .Where(ug => ug.UserId == user.Id)
                    .Select(ug => ug.GameId)
                    .ToHashSetAsync();

                foreach (int gameId in nextGameIds)
                {
                    if (!existingNextGameIds.Contains(gameId))
                    {
                        context.UserGameToPlayNext.Add(new UserGameToPlayNext
                        {
                            UserId = user.Id,
                            GameId = gameId
                        });
                    }
                }

                HashSet<int> existingRatingGameIds = await context.UserGameRatings
                    .Where(ugr => ugr.UserId == user.Id)
                    .Select(ugr => ugr.GameId)
                    .ToHashSetAsync();

                foreach (KeyValuePair<int, int> rating in profile.Ratings)
                {
                    if (libraryGameIds.Contains(rating.Key) && !existingRatingGameIds.Contains(rating.Key))
                    {
                        context.UserGameRatings.Add(new UserGameRating
                        {
                            UserId = user.Id,
                            GameId = rating.Key,
                            Rating = rating.Value
                        });
                    }
                }
            }

            await context.SaveChangesAsync();
        }

        private class DemoUserProfile
        {
            public string Email { get; set; } = null!;

            public int[] LibraryGameIds { get; set; } = Array.Empty<int>();

            public int[] FavouriteGameIds { get; set; } = Array.Empty<int>();

            public int[] PlayedGameIds { get; set; } = Array.Empty<int>();

            public int[] GamesToPlayNextIds { get; set; } = Array.Empty<int>();

            public Dictionary<int, int> Ratings { get; set; } = new();
        }
    }
}
