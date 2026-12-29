using System;
using System.Collections.Generic;
using System.Text;

namespace CET2007_250769214_GameMangerApp.Models
{
    /// <summary>
    /// Inherits from the abstract Player class and represents a player with standard privileges.
    /// </summary>
    public sealed class StandardPlayer : Player
    {
        /// <summary>
        /// Initializes a new instance of the StandardPlayer class.
        /// </summary>
        
        public StandardPlayer(
            Guid id,
            string username,
            double hours = 0,
            int score = 0,
            DateTime? createdAtUtc = null)
            : base(id, username, hours, score, createdAtUtc)
        {
            // Additional initialization for StandardPlayer can be added here if needed.
        }

        /// <summary>
        /// identifies the type of player as "Standard". 
        /// </summary>
        /// <returns> player type as "Standard" </returns>
        public override string GetPlayerType()
        {
            return "Standard";
        }
    }
}
