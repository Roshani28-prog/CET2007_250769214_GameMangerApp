using CET2007_250769214_GameMangerApp.Factories;
using CET2007_250769214_GameMangerApp.Interfaces;
using CET2007_250769214_GameMangerApp.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace CET2007_250769214_GameMangerApp.Workspace
{
    /// <summary>
    /// Provides JSON based storage for player data.
    /// </summary>
    public class JsonPlayerRepository : IPlayerRepository
    {
        private readonly string filePath;
        private readonly PlayerFactory factory;

        /// <summary>
        /// Configures JSON serialization and deserialization behavior.
        /// </summary>
        private readonly JsonSerializerOptions options = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        /// <summary>
        /// Represents serializeable form of player data.
        /// </summary>
        /// <param name="Id">The unique identifier of the player.</param>
        /// <param name="Type">The type of the player.</param>
        /// <param name="Username">The player's username.</param>
        /// <param name="HoursPlayed">The total number of hours the player has played.</param>
        /// <param name="HighScore">The player's highest recorded score.</param>
        /// <param name="CreatedAtUtc">The UTC date and time when the player record was created.</param>
        private sealed record PlayerDto(
            Guid Id,
            string Type,
            string Username,
            double HoursPlayed,
            int HighScore,
            DateTime CreatedAtUtc
        );

        /// <summary>
        /// Initializes a new instance of the JsonPlayerRepository class.
        /// </summary>
        /// <param name="filePath">The path of the JSON file used to store player data.</param>
        /// <param name="factory">The factory used to create player instances.</param>
        public JsonPlayerRepository(string filePath, PlayerFactory factory)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path required.");

            this.filePath = Path.GetFullPath(filePath);
            this.factory = factory ??
                throw new ArgumentNullException(nameof(factory));
        }

        /// <summary>
        /// Loads the saved player records from the JSON file.
        /// </summary>
        /// <returns>The loaded players, or an empty read-only list when no player file exists.</returns>
        public async Task<IReadOnlyList<Player>> LoadAsync()
        {
            if (!File.Exists(filePath))
                return Array.Empty<Player>();

            try
            {
                await using FileStream stream = File.OpenRead(filePath);

                List<PlayerDto>? records = 
                    await JsonSerializer.DeserializeAsync<List<PlayerDto>>(stream, options);

                if (records == null)
                    throw new InvalidDataException("Invalid player data.");

                return records.Select(dto =>
                    dto.Type.Trim().ToLowerInvariant() switch
                    {
                        "standard" => (Player)new StandardPlayer(dto.Id, dto.Username, dto.HoursPlayed,
                            dto.HighScore, dto.CreatedAtUtc),

                        "premium" => new PremiumPlayer(dto.Id, dto.Username, dto.HoursPlayed,
                            dto.HighScore, dto.CreatedAtUtc),

                        _ => throw new InvalidDataException("Unknown player type in JSON.")
                    }).ToList();
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("The player JSON file is malformed.", ex);
            }
            catch (IOException ex)
            {
                throw new IOException("Unable to read player data.", ex);
            }
        }

        /// <summary>
        /// Saves the specified players to the configured JSON file.
        /// </summary>
        /// <remarks>The save uses a temporary file and replaces the existing destination file only after
        /// serialization completes.</remarks>
        /// <param name="players">The players to serialize and save.</param>
        /// <returns>A task that represents the asynchronous save operation.</returns>
        public async Task SaveAsync(IEnumerable<Player> players)
        {
            ArgumentNullException.ThrowIfNull(players);

            string? directory = Path.GetDirectoryName(filePath);

            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            List<PlayerDto> records = players.Select(p => new PlayerDto(
                    p.Id,
                    p.GetPlayerType(),
                    p.Username,
                    p.HoursPlayed,
                    p.HighScore,
                    p.CreatedAtUtc
                )).ToList();

            string temporaryPath = filePath + ".tmp";

            try
            {
                await using (FileStream stream = File.Create(temporaryPath))
                {
                    await JsonSerializer.SerializeAsync(stream, records, options);
                }

                File.Move(temporaryPath, filePath, true);
            }
            catch
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);

                throw;
            }
        }
    }
}
