using CET2007_250769214_GameMangerApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CET2007_250769214_GameMangerApp.Services
{
    public class ReportGeneration
    {
        public IReadOnlyList<Player> MostActive(IEnumerable<Player> players, int count = 5)
        {
            ArgumentNullException.ThrowIfNull(players);

            if (count <= 0)
                throw new ArgumentOutOfRangeException(nameof(count));

            return players
                .OrderByDescending(p => p.HoursPlayed)
                .Take(count)
                .ToList();
        }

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
