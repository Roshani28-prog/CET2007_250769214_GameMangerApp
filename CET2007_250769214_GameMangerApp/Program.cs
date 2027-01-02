
using CET2007_250769214_GameMangerApp.Factories;
using CET2007_250769214_GameMangerApp.Interfaces;
using CET2007_250769214_GameMangerApp.Menu;
using CET2007_250769214_GameMangerApp.Models;
using CET2007_250769214_GameMangerApp.Services;
using CET2007_250769214_GameMangerApp.Workspace;

namespace GameLibraryApp;

/// <summary>
/// Main entry point of the Game Library and Player Stats Manager.
/// </summary>
internal class Program
{
    static async Task Main()
    {
        // Define paths for data and logs.
        string dataPath = Path.Combine(AppContext.BaseDirectory, "Data", "players.json");
        string logPath = Path.Combine(AppContext.BaseDirectory, "Data", "application-log.txt");

        var factory = new PlayerFactory();
        // Initialize the logger, repository, search, sort, and report generation services.
        ILogger logger = new FileLogger(logPath);
        IPlayerRepository repository = new JsonPlayerRepository(dataPath, factory);
        ISearch search = new SearchPlayer();
        ISort sorter = new SortPlayer();
        var reports = new ReportGeneration();

        // Load existing player data.
        IReadOnlyList<Player> initialPlayers;

        try
        {
            initialPlayers = await repository.LoadAsync();

            logger.Info($"Successfully loaded {initialPlayers.Count} players.");
        }
        catch (Exception ex) when (
            ex is IOException ||
            ex is UnauthorizedAccessException ||
            ex is InvalidDataException)
        {
            logger.Error("Failed to load player data.", ex);

            Console.WriteLine($"Warning: Could not load player data. {ex.Message}");

            initialPlayers = Array.Empty<Player>();
        }

        // Initialise the player management service.
        var service = new PlayerManagement(initialPlayers,factory,logger);

        // Start the console menu.
        var menu = new ConsoleMenu(
            service,
            repository,
            search,
            sorter,
            reports,
            logger,
            logPath);

        await menu.RunAsync();
    }
}
