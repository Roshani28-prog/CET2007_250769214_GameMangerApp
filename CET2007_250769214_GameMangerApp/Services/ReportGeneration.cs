using CET2007_250769214_GameMangerApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CET2007_250769214_GameMangerApp.Services
{
    /// <summary>
    /// Generate performance reports for players based on their activity and scores.
    /// </summary>
    public class ReportGeneration
    {
        /// <summary>
        /// Provides a list of the most active players based on hours played.
        /// </summary>
        /// <param name="players">The list of players to evaluate.</param>
        /// <param name="count">The number of top players to return.</param>
        /// <returns>A list of the most active players.</returns>
        public IReadOnlyList<Player> MostActive(IEnumerable<Player> players, int count = 5)
        {
            ArgumentNullException.ThrowIfNull(players);

            // Validate that the count is a positive integer.
            if (count <= 0)
                throw new ArgumentOutOfRangeException(nameof(count));

            // Descending order by hours played and place the active player first.
            return players
                .OrderByDescending(p => p.HoursPlayed)
                .Take(count)
                .ToList();
        }

        /// <summary>
        /// Provides players based on their highest scores.
        /// </summary>
        /// <param name="players">The list of players to evaluate.</param>
        /// <param name="count">The number of top players to return.</param>
        /// <returns>A list of the top players by score.</returns>
        public IReadOnlyList<Player> TopScores(IEnumerable<Player> players, int count = 5)
        {
            ArgumentNullException.ThrowIfNull(players);

            if (count <= 0)
                throw new ArgumentOutOfRangeException(nameof(count));
            
            return players
                .OrderByDescending(p => p.HighScore)
                .Take(count)
                .ToList();
        }
    }
}
