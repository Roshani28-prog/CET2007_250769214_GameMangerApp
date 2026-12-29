using System;
using System.Collections.Generic;
using System.Text;

namespace CET2007_250769214_GameMangerApp.Models
{
    /// <summary>
    /// Inherits from the abstract Player class and represents a player with premium privileges.
    /// </summary>
    public sealed class PremiumPlayer : Player
    {
        /// <summary>
        /// Initializes a new instance of the PremiumPlayer class.
        /// </summary>
        
        public PremiumPlayer(
            Guid id,
            string username,
            double hours = 0,
            int score = 0,
            DateTime? createdAtUtc = null)
            : base(id, username, hours, score, createdAtUtc)
        {
            // Additional initialization for PremiumPlayer can be added here if needed.
        }
        /// <summary>
        /// identifies the type of player as "Premium". 
        /// </summary>
        /// <returns> player type as "Premium" </returns>
        public override string GetPlayerType()
        {
            return "Premium";
        }
    }
}
