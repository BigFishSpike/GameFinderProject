namespace GameFinder
{
    using GameFinder.Data;
    using GameFinder.Infrastructure.Identity;
    using GameFinder.Services;
    using GameFinder.Services.Interfaces;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;


    public class Program
    {
        public static async Task Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

            string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
             ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            builder.Services.AddDbContext<GameFinderDbContext>(opt =>
            {
                opt.UseSqlServer(connectionString);
            });

            builder.Services.AddScoped<IGameService, GameService>();
            builder.Services.AddScoped<IGenreService, GenreService>();
            builder.Services.AddScoped<IUserGameLibraryService, UserGameLibraryService>();
            builder.Services.AddScoped<IUserGameToPlayNextService, UserGameToPlayNextService>();
            builder.Services.AddScoped<IUserPlayedGameService, UserPlayedGameService>();
            builder.Services.AddScoped<IUserGameRatingService, UserGameRatingService>();


            builder.Services.AddDefaultIdentity<IdentityUser>(opt =>
            {
                ConfigureIdentityOptions(opt, builder.Configuration);
            })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<GameFinderDbContext>();

            builder.Services.AddControllersWithViews();
            builder.Services.AddRazorPages();

            WebApplication app = builder.Build();

            Console.WriteLine($"Environment: {app.Environment.EnvironmentName}");

            using (IServiceScope scope = app.Services.CreateScope())
            {
                IServiceProvider services = scope.ServiceProvider;

                RoleManager<IdentityRole> roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

                UserManager<IdentityUser> userManager = services.GetRequiredService<UserManager<IdentityUser>>();

                await IdentitySeeder.SeedRolesAndAdminAsync(roleManager, userManager, builder.Configuration);

                if (app.Environment.IsDevelopment())
                {
                    await IdentitySeeder.SeedDemoUsersAsync(userManager);

                    await DemoDataSeeder.SeedAsync(services.GetRequiredService<GameFinderDbContext>(), userManager);
                }
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseStaticFiles();

            app.UseStatusCodePagesWithReExecute("/Home/NotFoundPage", "?statusCode={0}");

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();

            app.MapAreaControllerRoute(
                name: "admin",
                areaName: "Admin",
                pattern: "Admin/{controller=Home}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.MapRazorPages();

            app.Run();
        }

        private static void ConfigureIdentityOptions(IdentityOptions opt, ConfigurationManager configuration)
        {
            opt.Password.RequireDigit = configuration.GetValue<bool>("Identity:Password:RequireDigit");
            opt.Password.RequireLowercase = configuration.GetValue<bool>("Identity:Password:RequireLowercase");
            opt.Password.RequireUppercase = configuration.GetValue<bool>("Identity:Password:RequireUppercase");
            opt.Password.RequiredUniqueChars = configuration.GetValue<int>("Identity:Password:RequiredUniqueChars");
            opt.Password.RequiredLength = configuration.GetValue<int>("Identity:Password:RequiredLength");
            opt.Password.RequireNonAlphanumeric = configuration.GetValue<bool>("Identity:Password:RequireNonAlphanumeric");

            opt.SignIn.RequireConfirmedAccount = configuration.GetValue<bool>("Identity:SignIn:RequireConfirmedAccount");
            opt.User.RequireUniqueEmail = configuration.GetValue<bool>("Identity:User:RequireUniqueEmail");
        }
    }
}
