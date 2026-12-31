using CET2007_250769214_GameMangerApp.Factories;
using CET2007_250769214_GameMangerApp.Interfaces;
using CET2007_250769214_GameMangerApp.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace CET2007_250769214_GameMangerApp.Workspace
{
    public class JsonPlayerRepository : IPlayerRepository
    {
        private readonly string filePath;
        private readonly PlayerFactory factory;

        private readonly JsonSerializerOptions options = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        private sealed record PlayerDto(
            Guid Id,
            string Type,
            string Username,
            double HoursPlayed,
            int HighScore,
            DateTime CreatedAtUtc
        );

        public JsonPlayerRepository(string filePath, PlayerFactory factory)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path required.");

            this.filePath = Path.GetFullPath(filePath);
            this.factory = factory ??
                throw new ArgumentNullException(nameof(factory));
        }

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
