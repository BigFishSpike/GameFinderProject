# Looking For Games

A web application built with **ASP.NET Core MVC** to help users discover their next favourite game!

Looking For Games allows users to browse games and genres, search for games based on their preferences, and maintain a personal gaming library.

## Features

- **Game catalogue** - Browse available games and view their details.
    
- **Genres** - Explore games by genre.
    
- **Custom search** - Find games based on preferences such as genre, difficulty, player options, and game modes.
    
- **Pagination** - Browse the game catalogue through paginated results.
    
- **Game ratings** - Rate games from 1 to 5 and view average ratings and rating counts.
    
- **Personal game library** - Add games to your personal collection and organise them.
    
- **Favourite games** - Mark games as favourites for easier access.
    
- **Games to play next** - Keep track of games you intend to play.
    
- **Played games** - Maintain a collection of games you have already played.
    
- **Random game selection** - Pick a random game from your library.
    
- **User authentication** - Register an account and log in using ASP.NET Core Identity.
    
- **Role-based authorization** - Separate regular users from administrators.
    
- **Game and genre management** - Create, edit, and delete content according to user permissions.
    
- **Administration area** - Manage users and administrative functionality.
    
- **Featured content** - Discover selected games and genres on the home page.
    

## Technologies Used

- C#
    
- .NET 10
    
- ASP.NET Core MVC
    
- Entity Framework Core
    
- Microsoft SQL Server Express
    
- ASP.NET Core Identity
    
- Razor Views
    
- HTML and CSS
    
- Bootstrap
    
- Dependency Injection
    
- NUnit
    
- Moq
    
- Entity Framework Core InMemory (testing)
    

## Prerequisites

Before running Looking For Games, install the following:

1. **Git** - To clone the repository.
    
2. **.NET 10 SDK** - Required to restore, build, and run the application. [Download .NET](https://dotnet.microsoft.com/download/dotnet/10.0).
    
3. **Microsoft SQL Server Express** - The database engine used by the application. [Download SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads).
    
4. **SQL Server Management Studio (SSMS)** - Optional, but recommended for managing and inspecting the database. [Download SSMS](https://learn.microsoft.com/en-us/ssms/install/install).
    

The instructions below assume Windows, SQL Server Express, and a local SQL Server instance named `SQLEXPRESS`.

## Installation and Setup

### 1. Clone the repository

Open a terminal and run:

```
git clone https://github.com/BigFishSpike/GameFinderProject.git
cd GameFinderProject
```

### 2. Configure the database connection

Looking For Games uses SQL Server and reads its connection string from the `ConnectionStrings:DefaultConnection` configuration setting.

Configure the connection string for your local SQL Server instance. For example, in PowerShell:

```
$env:ConnectionStrings__DefaultConnection = "Server=.\SQLEXPRESS;Database=GameFinder;Trusted_Connection=True;Encrypt=False;"
```

Replace `.\SQLEXPRESS` with your SQL Server instance name if necessary.

This environment variable applies to the current PowerShell session. Keep the same terminal open for the remaining setup commands.

Alternatively, you can configure the connection string in `appsettings.json`.

### 3. Restore NuGet packages

From the solution root, run:

```
dotnet restore
```

NuGet dependencies are declared in the project files and will be restored automatically.

### 4. Build the solution

```
dotnet build
```

Ensure the solution builds successfully before continuing.

### 5. Install the Entity Framework Core CLI tool

If `dotnet ef` is not already available, install it using:

```
dotnet tool install --global dotnet-ef --version 10.0.13
```

Verify the installation:

```
dotnet ef --version
```

### 6. Configure the administrator account

Set `AdminSettings:Email` in your configuration to the email address of the account that should receive the Administrator role.

The account must already exist for the seeder to assign the role.

### 7. Create the database

Apply the existing Entity Framework Core migrations:

```
dotnet ef database update --project Data\GameFinder.Data\GameFinder.Data.csproj --startup-project Web\GameFinder\GameFinder.csproj
```

This creates the database schema and applies the migrations in order.

The initial genres and games are configured through EF Core `HasData()` and are applied through migrations.

**Note:** The database name in the connection string determines which database receives the migrations. If you already have a database called `GameFinder` that you want to preserve, use a different database name for testing.

### 8. Run the application

```
dotnet run --project Web\GameFinder\GameFinder.csproj
```

Open the local URL displayed in the terminal to access Looking For Games.

## Project Structure

The solution is divided into five projects:

- **GameFinder** - ASP.NET Core MVC web application, controllers, views, view models, and application configuration.
    
- **GameFinder.Data** - Entity models, Entity Framework Core database context, entity configurations, migrations, and database-related configuration.
    
- **GameFinder.Services** - Business logic, service implementations, and DTOs used by the web application.
    
- **GameFinder.Common** - Shared constants and common definitions used across the solution.
    
- **GameFinder.Tests** - Unit tests for the application's service layer.
    

The application uses dependency injection to connect the web layer with the service layer and data layer.

### Service Layer

The service layer contains the application's main business logic.

The main services include:

- `GameService`
    
- `GenreService`
    
- `UserGameLibraryService`
    
- `UserGameToPlayNextService`
    
- `UserPlayedGameService`
    
- `UserGameRatingService`
    

### Database Design

The application uses Entity Framework Core with SQL Server.

A user's game library acts as the central relationship between a user and their games. Favourite, played, play-next, and rating information is associated with games in that library.

Removing a game from a user's library also removes its associated played, play-next, and rating records.

Entity configurations define database relationships, constraints, indexes, and initial seed data.

## Initial Data and Demo Accounts

The application includes initial catalogue data configured through EF Core `HasData()`:

- **5 genres:** RPG, FPS, Roguelike, Survival, and Cleaning.
    
- **40 games:** Distributed across the five genres.
    

Identity roles and the configured administrator account assignment are handled by the identity seeder.

Additional demo accounts and sample user activity are seeded only when the application runs in the Development environment. This includes sample library entries, favourites, played games, games to play next, and ratings.

### Demo Accounts

The following demo accounts are automatically created when the application runs in the Development environment.

|Account|Email|Password|Role|
|---|---|---|---|
|Demo Player|`demo.player@example.com`|`DemoPlayer123!`|User|
|Demo Collector|`demo.collector@example.com`|`DemoCollector123!`|User|
|Demo Admin|`demo.admin@example.com`|`DemoAdmin123!`|Administrator|

These accounts allow testers to explore the application with different user roles and pre-populated game libraries.
## Authentication and Authorization

ASP.NET Core Identity handles user registration, login, and authentication.

The application uses two roles:

- **User** - Can browse games, maintain a personal library, and manage personal game preferences.
    
- **Administrator** - Has access to administrative functionality, including user management and content management.
    

The Admin area is protected through role-based authorization.

## Error Handling

The application includes custom error pages:

- **404 - Page Not Found:** Displays a friendly message when a requested page cannot be found.
    
- **Server Error:** Displays a generic error message and request ID when an unexpected exception occurs in Production.
    

Exception handling and HSTS are configured outside the Development environment.

## Testing and Code Coverage

The solution includes a dedicated `GameFinder.Tests` project containing unit tests for the service layer.

The tests use:

- **NUnit** - Test organisation and assertions.
    
- **Moq** - Mocking dependencies.
    
- **Entity Framework Core InMemory** - Isolated database testing.
    

The tests cover service functionality, validation, user-game relationships, and business logic.

### Code Coverage

Code coverage is measured using Visual Studio's built-in code coverage tools.

The reported coverage results are:

| Project / area                           | Coverage |
| ---------------------------------------- | -------- |
| `GameFinder.Services`                    | 99%      |
| `GameFinder.Tests`                       | 100%     |
| `GameFinder.Data` (excluding migrations) | 100%     |

Database migrations are excluded from the Data layer coverage figure.

## NuGet Packages

NuGet packages are managed through the individual `.csproj` files and restored automatically with `dotnet restore`.

The main libraries used include Entity Framework Core, the SQL Server provider, ASP.NET Core Identity, NUnit, and Moq.

Individual package versions can be found in the project files.

## License

This project was developed as an educational ASP.NET Core MVC application.
