using CET2007_250769214_GameMangerApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CET2007_250769214_GameMangerApp.Interfaces
{
    /// <summary>
    /// Defines operations for loading and saving players. i.e. a repository for players.
    /// </summary>
    public interface IPlayerRepository
    {
        /// <summary>
        /// Loads all players.
        /// </summary>
        /// <returns>List of players.</returns>
        Task<IReadOnlyList<Player>> LoadAsync();

        /// <summary>
        /// Saves the specified players.
        /// </summary>
        /// <param name="players">The players that need to be saved.</param>
        Task SaveAsync(IEnumerable<Player> players);
    }
}
