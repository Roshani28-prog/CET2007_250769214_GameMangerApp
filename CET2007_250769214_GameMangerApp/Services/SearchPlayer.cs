using CET2007_250769214_GameMangerApp.Models;
using CET2007_250769214_GameMangerApp.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CET2007_250769214_GameMangerApp.Services
{
    /// <summary>
    /// Provides functionality to search for players by ID or usernam using linear search algorithm.
    /// </summary>
    public class SearchPlayer : ISearch
    {
        /// <summary>
        /// Finds a player by their unique identifier (ID) from a collection of players using linear search algorithm.
        /// </summary>
        /// <param name="players">The collection of players to search.</param>
        /// <param name="id">The unique identifier of the player to find.</param>
        /// <returns>The found player or null if not found.</returns>
        public Player? FindById(IEnumerable<Player> players, Guid id)
        {
            ArgumentNullException.ThrowIfNull(players);

            // Validate that the provided ID is not empty.
            if (id == Guid.Empty)
                throw new ArgumentException("Player ID cannot be empty.", nameof(id));

            // Check each player in the collection for a matching ID.
            foreach (Player player in players)
            {
                if (player.Id == id)
                    return player;
            }

            // Return null if no player with the specified ID is found.
            return null;
        }


        /// <summary>
        /// Finds a player by their username from a collection of players using linear search algorithm.
        /// </summary>
        /// <param name="players">The collection of players to search.</param>
        /// <param name="username">The username of the player to find.</param>
        /// <returns>The found player or null if not found.</returns>
        public Player? FindByUsername(IEnumerable<Player> players, string username)
        {
            ArgumentNullException.ThrowIfNull(players);

            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty.", nameof(username));

            // Trim whitespace from the username to ensure accurate comparison.
            string searchName = username.Trim();

            // Check each player in the collection for a matching username (case-insensitive).
            foreach (Player player in players)
            {
                if (string.Equals(player.Username,searchName,StringComparison.OrdinalIgnoreCase))
                    return player;
            }

            return null;
        }
    }
}
