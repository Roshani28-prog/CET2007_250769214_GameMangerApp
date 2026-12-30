using CET2007_250769214_GameMangerApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CET2007_250769214_GameMangerApp.Interfaces
{
    /// <summary>
    /// Defines operations for sorting players by their high scores.
    /// </summary>
    public interface ISort
    {
        // Sorts the players by their high scores in descending order.
        IReadOnlyList<Player> SortByHighScore(IEnumerable<Player> players);
    }
}
