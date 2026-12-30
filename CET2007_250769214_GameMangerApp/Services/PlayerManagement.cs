using CET2007_250769214_GameMangerApp.Factories;
using CET2007_250769214_GameMangerApp.Interfaces;
using CET2007_250769214_GameMangerApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CET2007_250769214_GameMangerApp.Services
{
    /// <summary>
    /// Defines a service for managing player records, including adding, updating, and validating players.
    /// </summary>

    public class PlayerManagement
    {
        // prevents instantiation of the class from outside
        private readonly List<Player> players;
        private readonly PlayerFactory factory;
        private readonly ILogger logger;

        /// <summary>
        ///  Initialize management of player with existing data and dependencies.
        /// </summary>
        /// <param name="initialPlayers"> The initial collection of players to manage.</param>
        /// <param name="factory">Create new player instances.</param>
        /// <param name="logger">Log player management activities.</param>
        
        public PlayerManagement(IEnumerable<Player> initialPlayers,PlayerFactory factory, ILogger logger)
        {
            ArgumentNullException.ThrowIfNull(initialPlayers);

            this.factory = factory ??
                throw new ArgumentNullException(nameof(factory));

            this.logger = logger ??
                throw new ArgumentNullException(nameof(logger));

            // Copy the supplied records into a private managed collection.
            players = initialPlayers.ToList();

            // Validate the initial player records.
            ValidatePlayers(players);
        }

        // Returns a read-only list of players to prevent external modification.
        public IReadOnlyList<Player> GetAll() => players.AsReadOnly();

        /// <summary>
        /// Creates a new player and adds it to the collection.
        /// </summary>
        /// <param name="type">The type of the player to create.</param>
        /// <param name="username">The username of the player to create.</param>
        /// <returns>The created player.</returns>
        /// <exception cref="InvalidOperationException">Thrown when a player with the specified username already exists.</exception>
        /// <exception cref="ArgumentException">Thrown when the username is invalid.</exception>
        public Player AddPlayer(string type, string username)
        {
            // Check if the username is null, empty, or whitespace.
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username is required.", nameof(username));

            // Check if a player with the same username already exists (case-insensitive).
            if (players.Any(p => string.Equals(p.Username, username?.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Username already exists.");

            // Factory method to create a new player and add it to the collection.
            Player player = factory.Create(type, username);
            players.Add(player);

            // Log the registration of the new player.
            logger.Info($"Registered {player.Username}, ID: {player.Id}");

            return player;
        }

        /// <summary>
        /// Updates the username of an existing player.
        /// </summary>
        public void UpdateUsername(Guid id, string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username is required.", nameof(username));

            Player? player = players.FirstOrDefault(p => p.Id == id);

            if (player == null)
                throw new KeyNotFoundException("Player not found.");

            if (players.Any(p => p.Id != id && string.Equals(p.Username, username?.Trim(),StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Username already exists.");
            
            player.UpdateUsername(username);
            logger.Info($"Username updated: {id}");
        }

        /// <summary>
        /// Records gameplay information for a specific player.
        /// </summary>
        /// <param name="id">The ID of the player.</param>
        /// <param name="hours">The number of hours played.</param>
        /// <param name="score">The score achieved.</param>
        public void RecordGameplayInfo(Guid id, double hours, int score)
        {
            Player? player = players.FirstOrDefault(p => p.Id == id);

            if (player == null)
                throw new KeyNotFoundException("Player not found.");
   
            player.RecordGameplay(hours, score);
            logger.Info($"Gameplay recorded: {player.Username}, " + $"Hours: {hours}, Score: {score}");
        }

        /// <summary>
        /// Validates the player records for null entries, duplicate IDs, and duplicate usernames.
        /// </summary>
        /// <param name="records">The list of player records to validate.</param>
        private static void ValidatePlayers(List<Player> records)
        {
            if (records.Any(p => p == null))
                throw new InvalidDataException("Player collection contains a null record.");

            if (records.GroupBy(p => p.Id).Any(g => g.Count() > 1))
                throw new InvalidDataException("Duplicate player IDs.");

            if (records.GroupBy(p => p.Username, StringComparer.OrdinalIgnoreCase).Any(g => g.Count() > 1))
                throw new InvalidDataException("Duplicate usernames.");
        }


        /// <summary>
        /// Replace current player collection with a new set of players after validation.
        /// </summary>
        /// <param name="loadedPlayers">The new set of players to replace the current collection.</param>
        public void ReplaceAll(IEnumerable<Player> loadedPlayers)
        {
            ArgumentNullException.ThrowIfNull(loadedPlayers);

            // Create a copy of the loaded players to avoid modifying the original collection.
            List<Player> replacement = loadedPlayers.ToList();

            ValidatePlayers(replacement);

            // Clear the current collection and add the validated replacement players.
            players.Clear();
            players.AddRange(replacement);

            logger.Info($"Player collection reloaded: {players.Count} records.");
        }
    }
}
