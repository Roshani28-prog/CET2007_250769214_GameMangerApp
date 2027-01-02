using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using CET2007_250769214_GameMangerApp.Interfaces;
using CET2007_250769214_GameMangerApp.Models;
using CET2007_250769214_GameMangerApp.Services;

namespace CET2007_250769214_GameMangerApp.Menu;

/// <summary>
/// Provides the interactive console interface for managing players, gameplay statistics, search and sorting operations,
/// reports, saved data, and application logs.
/// </summary>
public class ConsoleMenu
{
    
    private readonly PlayerManagement _service;
    private readonly IPlayerRepository _repository;
    private readonly ISearch _search;
    private readonly ISort _sorter;
    private readonly ReportGeneration _reports;
    private readonly ILogger _logger;
    private readonly string _logPath;

    /// <summary>
    /// Initializes a new instance of the ConsoleMenu class.
    /// </summary>
    /// <param name="service">The player management service.</param>
    /// <param name="repository">The player repository.</param>
    /// <param name="search">The player search strategy.</param>
    /// <param name="sorter">The player sorting strategy.</param>
    /// <param name="reports">The report generation service.</param>
    /// <param name="logger">The logger used to record menu operations.</param>
    /// <param name="logPath">The file path used for logging.</param>
    public ConsoleMenu(
        PlayerManagement service,
        IPlayerRepository repository,
        ISearch search,
        ISort sorter,
        ReportGeneration reports,
        ILogger logger,
        string logPath)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _search = search ?? throw new ArgumentNullException(nameof(search));
        _sorter = sorter ?? throw new ArgumentNullException(nameof(sorter));
        _reports = reports ?? throw new ArgumentNullException(nameof(reports));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        if (string.IsNullOrWhiteSpace(logPath))
            throw new ArgumentException("Log path cannot be empty.");
        // Assign the log path after validation.
        _logPath = logPath;
    }

    /// <summary>
    /// Runs the console menu loop and processes user selections.
    /// </summary>
    /// <returns>A task that represents the asynchronous menu operation.</returns>
    public async Task RunAsync()
    {
        bool running = true;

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
                        AddPlayer();
                        break;

                    case "2":
                        UpdatePlayer();
                        break;

                    case "3":
                        RecordStats();
                        break;

                    case "4":
                        SearchById();
                        break;

                    case "5":
                        SearchByUsername();
                        break;

                    case "6":
                        DisplayPlayers(_service.GetAll());
                        break;

                    case "7":
                        DisplayPlayers(
                            _sorter.SortByHighScore(_service.GetAll()));
                        break;

                    case "8":
                        DisplayPlayers(
                            _reports.MostActive(_service.GetAll()));
                        break;

                    case "9":
                        DisplayPlayers(
                            _reports.TopScores(_service.GetAll()));
                        break;

                    case "10":
                        await SaveDataAsync();
                        break;

                    case "11":
                        await LoadDataAsync();
                        break;

                    case "12":
                        DisplayLogs();
                        break;

                    case "00":
                        await SaveDataAsync();
                        _logger.Info("Application closed.");

                        Console.WriteLine(
                            "Application closed successfully.");

                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid menu option.");
                        _logger.Warning("Invalid menu option.");
                        break;
                }
            }
            catch (Exception ex) when (
                ex is ArgumentException ||
                ex is InvalidOperationException ||
                ex is KeyNotFoundException ||
                ex is IOException ||
                ex is UnauthorizedAccessException)
            {
                _logger.Warning(ex.Message);
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.Error("Unexpected application error.", ex);
                Console.WriteLine(
                    "Unexpected error. Please check the application log.");
            }

            if (running)
            {
                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
            }
        }
    }

    /// <summary>
    /// Displays all available menu options.
    /// </summary>
    private static void ShowMenu()
    {
        Console.Clear();

        Console.WriteLine("======================================");
        Console.WriteLine(" GAME LIBRARY & PLAYER STATS MANAGER");
        Console.WriteLine("======================================");
        Console.WriteLine("1.  Add Player");
        Console.WriteLine("2.  Update Player Username");
        Console.WriteLine("3.  Record Gameplay Statistics");
        Console.WriteLine("4.  Search Player by ID");
        Console.WriteLine("5.  Search Player by Username");
        Console.WriteLine("6.  Display All Players");
        Console.WriteLine("7.  Sort Players by High Score");
        Console.WriteLine("8.  Display Most Active Players");
        Console.WriteLine("9.  Display Top Scores");
        Console.WriteLine("10. Save Player Data");
        Console.WriteLine("11. Load Player Data");
        Console.WriteLine("12. View Application Logs");
        Console.WriteLine("00. Save and Exit");
        Console.WriteLine("======================================");
    }

    private void AddPlayer()
    {
        Console.WriteLine("\n--- Add Player ---");

        Console.Write("Player type (standard/premium): ");
        string type = ReadRequired();

        Console.Write("Enter username: ");
        string username = ReadRequired();

        Player player = _service.AddPlayer(type, username);

        Console.WriteLine("\nPlayer added successfully.");
        DisplayPlayer(player);
    }

    private void UpdatePlayer()
    {
        Console.WriteLine("\n--- Update Player ---");

        Guid id = ReadGuid();

        Console.Write("Enter new username: ");
        string username = ReadRequired();

        _service.UpdateUsername(id, username);

        Console.WriteLine("Player updated successfully.");
    }

    private void RecordStats()
    {
        Console.WriteLine("\n--- Record Gameplay Statistics ---");

        Guid id = ReadGuid();

        double hours = ReadDouble("Additional hours played: ");

        int score = ReadInt("New high score: ");

        _service.RecordGameplayInfo(id, hours, score);

        Console.WriteLine("Gameplay statistics updated successfully.");
    }

    private void SearchById()
    {
        Console.WriteLine("\n--- Search Player by ID ---");

        Guid id = ReadGuid();

        Player? player = _search.FindById(_service.GetAll(), id);

        if (player == null)
            Console.WriteLine("Player not found.");
        else
            DisplayPlayer(player);
    }

    private void SearchByUsername()
    {
        Console.WriteLine("\n--- Search Player by Username ---");

        Console.Write("Enter username: ");
        string username = ReadRequired();

        Player? player =
            _search.FindByUsername(_service.GetAll(), username);

        if (player == null)
            Console.WriteLine("Player not found.");
        else
            DisplayPlayer(player);
    }

    private static void DisplayPlayers(IEnumerable<Player> players)
    {
        List<Player> playerList = players.ToList();

        Console.WriteLine("\n--- Player Records ---");

        if (playerList.Count == 0)
        {
            Console.WriteLine("No players available.");
            return;
        }

        foreach (Player player in playerList)
        {
            DisplayPlayer(player);
            Console.WriteLine("--------------------------------------");
        }
    }

    private static void DisplayPlayer(Player player)
    {
        Console.WriteLine($"ID: {player.Id}");
        Console.WriteLine($"Username: {player.Username}");
        Console.WriteLine($"Player Type: {player.GetPlayerType()}");
        Console.WriteLine($"Hours Played: {player.HoursPlayed}");
        Console.WriteLine($"High Score: {player.HighScore}");
        Console.WriteLine($"Created: {player.CreatedAtUtc}");
    }

    private async Task SaveDataAsync()
    {
        await _repository.SaveAsync(_service.GetAll());

        _logger.Info("Player data saved successfully.");

        Console.WriteLine("Player data saved successfully.");
    }

    private async Task LoadDataAsync()
    {
        IReadOnlyList<Player> loadedPlayers =
            await _repository.LoadAsync();

        _service.ReplaceAll(loadedPlayers);

        _logger.Info("Player data loaded successfully.");

        Console.WriteLine("Player data loaded successfully.");
    }

    private void DisplayLogs()
    {
        Console.WriteLine("\n--- Application Logs ---");

        if (!File.Exists(_logPath))
        {
            Console.WriteLine("No log file found.");
            return;
        }

        Console.WriteLine(File.ReadAllText(_logPath));
    }

    private static string ReadRequired()
    {
        string input = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Input cannot be empty.");

        return input.Trim();
    }

    private static Guid ReadGuid()
    {
        Console.Write("Enter player ID: ");

        string input = ReadRequired();

        if (!Guid.TryParse(input, out Guid id) || id == Guid.Empty)
            throw new ArgumentException("Invalid player ID.");

        return id;
    }

    private static double ReadDouble(string prompt)
    {
        Console.Write(prompt);

        string input = ReadRequired();

        if (!double.TryParse(input, out double value) ||
            !double.IsFinite(value) ||
            value < 0)
        {
            throw new ArgumentException("Enter a valid non-negative number.");
        }

        return value;
    }

    private static int ReadInt(string prompt)
    {
        Console.Write(prompt);

        string input = ReadRequired();

        if (!int.TryParse(input, out int value) || value < 0)       
            throw new ArgumentException("Enter a valid non-negative whole number.");
        

        return value;
    }
}

