using CET2007_250769214_GameMangerApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CET2007_250769214_GameMangerApp.Interfaces
{
    /// <summary>
    /// Defines operations for searching players by their unique identifiers (id) or username.
    /// </summary>
    public interface ISearch
    {
        // Searches for a player by their unique identifier (id).
        Player? FindById(IEnumerable<Player> players, Guid id);
        // Searches for a player by their username.
        Player? FindByUsername(IEnumerable<Player> players, string username);
    }
}
