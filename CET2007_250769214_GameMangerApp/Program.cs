using CET2007_250769214_GameMangerApp.Factories;
using CET2007_250769214_GameMangerApp.Interfaces;
using CET2007_250769214_GameMangerApp.Models;
using CET2007_250769214_GameMangerApp.Services;
using CET2007_250769214_GameMangerApp.Workspace;

namespace GameLibraryApp;

/// <summary>
/// Provides the console entry point and menu-driven interface for managing player data and gameplay statistics.
/// </summary>
/// <remarks>Loads player data from JSON storage, provides registration and update operations, searches and sorts
/// players, generates reports, displays logs, and saves changes.</remarks>
internal class Program
{
    /// <summary>
    /// Start application and manage its main execution loop.
    /// </summary>
    static async Task Main()
    {
        // Configure paths for data and logs.
        string dataPath = Path.Combine(AppContext.BaseDirectory,"Data", "players.json");
        string logPath = Path.Combine(AppContext.BaseDirectory,"Data", "application-log.txt");

        // Initialize dependencies. 
        var factory = new PlayerFactory();

        // Interfaces allow implemetation details to remain seperate.
        ILogger logger = new FileLogger(logPath);
        IPlayerRepository repository = new JsonPlayerRepository(dataPath, factory);
        ISearch search = new SearchPlayer();
        ISort sorter = new SortPlayer();
        var reports = new ReportGeneration();

        // Load previously saved player data, if available. Handle exceptions.
        IReadOnlyList<Player> initialPlayers;

        try
        {
            initialPlayers = await repository.LoadAsync();
            logger.Info($"Loaded {initialPlayers.Count} players.");
        }
        catch (Exception ex) when (
            ex is IOException ||
            ex is InvalidDataException ||
            ex is UnauthorizedAccessException)
        {
            logger.Error("Initial data loading failed.", ex);
            Console.WriteLine($"Loading warning: {ex.Message}");
            initialPlayers = Array.Empty<Player>();
        }

        // Initialize main service with loaded players and dependencies.
        var service = new PlayerManagement(initialPlayers, factory, logger);

        bool running = true;
        // Main application loop.
        while (running)
        {
            ShowMenu();

            Console.Write("\nSelect option: ");
            string choice = Console.ReadLine()?.Trim() ?? "";

            try
            {
                switch (choice)
                {
                    case "1":
                        AddPlayer(service);
                        break;

                    case "2":
                        UpdatePlayer(service);
                        break;

                    case "3":
                        RecordStats(service);
                        break;

                    case "4":
                        SearchById(service, search);
                        break;

                    case "5":
                        SearchByUsername(service, search);
                        break;

                    case "6":
                        DisplayPlayers(service.GetAll());
                        break;

                    case "7":
                        DisplayPlayers(sorter.SortByHighScore(service.GetAll()));
                        break;

                    case "8":
                        DisplayPlayers(reports.MostActive(service.GetAll()));
                        break;

                    case "9":
                        DisplayPlayers(reports.TopScores(service.GetAll()));
                        break;

                    case "10":
                        await repository.SaveAsync(service.GetAll());
                        logger.Info("Data saved successfully.");
                        Console.WriteLine("Data saved.");
                        break;

                    case "11":
                        var loaded = await repository.LoadAsync();
                        service.ReplaceAll(loaded);
                        Console.WriteLine("Data loaded successfully.");
                        break;

                    case "12":
                        DisplayLogs(logPath);
                        break;

                    case "00":
                        await repository.SaveAsync(service.GetAll());
                        logger.Info("Application closed.");
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid menu option.");
                        logger.Warning("Invalid menu option.");
                        break;
                }
            }
            catch (Exception ex) when (
                ex is ArgumentException ||
                ex is InvalidOperationException ||
                ex is KeyNotFoundException ||
                ex is IOException ||
                ex is InvalidDataException ||
                ex is UnauthorizedAccessException)
            {
                logger.Warning(ex.Message);
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                logger.Error("Unexpected error.", ex);
                Console.WriteLine("Unexpected error. Check application log.");
            }

            if (running)
            {
                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
            }
        }
    }

    /// <summary>
    /// Shows the main menu options.
    /// </summary>
    static void ShowMenu()
    {
        Console.Clear();

        Console.WriteLine("==============================================");
        Console.WriteLine("     GAME LIBRARY & PLAYER STATS MANAGER      ");
        Console.WriteLine("==============================================");
        Console.WriteLine("1.   Register player");
        Console.WriteLine("2.   Update username");
        Console.WriteLine("3.   Record gameplay statistics");
        Console.WriteLine("4.   Search by ID");
        Console.WriteLine("5.   Search by username");
        Console.WriteLine("6.   Display all players");
        Console.WriteLine("7.   Sort by high score");
        Console.WriteLine("8.   Most active players");
        Console.WriteLine("9.   Highest scores");
        Console.WriteLine("10.  Save data");
        Console.WriteLine("11.  Load data");
        Console.WriteLine("12.  Display logs");
        Console.WriteLine("00.  Save and exit");
    }

    /// <summary>
    /// Add player's type and username, then registers the player.
    /// </summary>
    /// <param name="service">The player management service used to register the player.</param>
    static void AddPlayer(PlayerManagement service)
    {
        Console.Write("Enter player type: ");
        string type = ReadRequired();

        Console.Write("Enter username: ");
        string username = ReadRequired();

        Player player = service.AddPlayer(type, username);

        Console.WriteLine($"Player is registered with following details:");
        Console.WriteLine($"ID: {player.Id} " +
            $"\nUsername: {player.Username} " +
            $"\nType: {player.GetPlayerType()}");
    }

    /// <summary>
    /// Updates the username of a player.
    /// </summary>
    /// <param name="service">The player management service used to update the username.</param>
    static void UpdatePlayer(PlayerManagement service)
    {
        Guid id = ReadGuid();

        Console.Write("Enter new username: ");
        string username = ReadRequired();

        service.UpdateUsername(id, username);

        Console.WriteLine("Username is updated.");
    }


    /// <summary>
    /// Records additional gameplay hours and a new score for a player.
    /// </summary>
    /// <param name="service">The player management service used to update gameplay statistics.</param>
    static void RecordStats(PlayerManagement service)
    {
        Guid id = ReadGuid();

        double hours = ReadDouble("Enter additional hours: ");
        int score = ReadInt("Enter new score: ");

        service.RecordGameplayInfo(id, hours, score);

        Console.WriteLine("Statistics is updated.");
    }

    /// <summary>
    /// Search for a player by ID.
    /// </summary>
    /// <param name="service">Provides the players to search.</param>
    /// <param name="search">Defines the search operation used to find a player by ID.</param>
    static void SearchById(PlayerManagement service, ISearch search)
    {
        Guid id = ReadGuid();

        Player? result = search.FindById(service.GetAll(), id);

        if (result == null)
            Console.WriteLine("Player not found.");
        else
            DisplayPlayers(new[] { result });
    }


    /// <summary>
    /// Searcgh for a player by username.
    /// </summary>
    /// <param name="service">Provides the player collection to search.</param>
    /// <param name="search">Provides the username search operation.</param>
    static void SearchByUsername(PlayerManagement service, ISearch search)
    {
        Console.Write("Enter username: ");
        string username = ReadRequired();

        Player? result = search.FindByUsername(service.GetAll(), username);

        if (result == null)
            Console.WriteLine("Player not found.");
        else
            DisplayPlayers(new[] { result });
    }

    /// <summary>
    /// Displays player details or a message when no players are available.
    /// </summary>
    /// <param name="players">The collection of players to display.</param>
    static void DisplayPlayers(IEnumerable<Player> players)
    {
        var records = players.ToList();

        if (records.Count == 0)
        {
            Console.WriteLine("No players available.");
            return;
        }
        Console.WriteLine(
            "\n\tID \t\t\t     |  USERNAME  | TYPE | HOURS | HIGH SCORE");

        foreach (Player p in records)
        {
            Console.WriteLine(
                $"{p.Id} | " +
                $"{p.Username} | " +
                $"{p.GetPlayerType()} | " +
                $"{p.HoursPlayed:F1} |" +
                $"{p.HighScore}");
        }
    }


    /// <summary>
    /// Displays the contents of the specified log file.
    /// </summary>
    /// <param name="path">The path to the log file.</param>
    static void DisplayLogs(string path)
    {
        if (!File.Exists(path))
        {
            Console.WriteLine("No log file found.");
            return;
        }
        Console.WriteLine(File.ReadAllText(path));
    }


    /// <summary>
    /// Reads required input from the console.
    /// </summary>
    /// <returns>The trimmed, non-empty input string.</returns>
    static string ReadRequired()
    {
        string value = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Input cannot be empty.");

        return value.Trim();
    }


    /// <summary>
    /// Reads a valid player ID.
    /// </summary>
    /// <returns>A non-empty GUID representing the player ID.</returns>
    static Guid ReadGuid()
    {
        Console.Write("Enter Player ID: ");

        if (!Guid.TryParse(Console.ReadLine(), out Guid id) ||id == Guid.Empty)
            throw new ArgumentException("Invalid player ID.");

        return id;
    }

    
    /// <summary>
    /// Reads a valid non-negative double.
    /// </summary>
    /// <param name="prompt">The text displayed before reading input.</param>
    /// <returns>The non-negative, finite double entered by the user.</returns>
    static double ReadDouble(string prompt)
    {
        Console.Write(prompt);

        if (!double.TryParse(Console.ReadLine(), out double value) ||
            value < 0 ||
            double.IsNaN(value) ||
            double.IsInfinity(value))
            throw new ArgumentException("Invalid hours.");

        return value;
    }

    
    /// <summary>
    /// Reads a non-negative integer from standard input.
    /// </summary>
    /// <param name="prompt">The text to display before reading input.</param>
    /// <returns>The parsed non-negative integer.</returns>
    /// <exception cref="ArgumentException">The input is not an integer or is negative.</exception>
    static int ReadInt(string prompt)
    {
        Console.Write(prompt);

        if (!int.TryParse(Console.ReadLine(), out int value) ||
            value < 0)
            throw new ArgumentException("Invalid score.");

        return value;
    }
}