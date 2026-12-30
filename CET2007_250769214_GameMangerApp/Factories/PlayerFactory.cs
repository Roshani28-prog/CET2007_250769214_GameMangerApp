using CET2007_250769214_GameMangerApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CET2007_250769214_GameMangerApp.Factories
{
    public class PlayerFactory
    {
        /// <summary>
        /// Creates a new player object based on the specified type and username.
        /// </summary>
        /// <param name="type"> Player type: "Standard" or "Premium".</param>
        /// <param name="username"> Username for the new player.</param>
        /// <returns> New player object.</returns>
        /// <exception cref="ArgumentException"> Thrown when the player type or username is invalid.</exception>
        public Player Create(string type, string username)
        {
            // Validate input parameters.
            if (string.IsNullOrWhiteSpace(type)) 
                throw new ArgumentException("Player type is required.");

            if (string.IsNullOrWhiteSpace(username)) 
                throw new ArgumentException("Username is required.");

            // Select the appropriate player type based on the input and create a new player object.
            return type.Trim().ToLowerInvariant() switch
            {
                "standard" => new StandardPlayer(Guid.NewGuid(), username), 

                "premium" => new PremiumPlayer(Guid.NewGuid(), username),

                // If the player type is not recognized, throw an exception.
                _ => throw new ArgumentException("Invalid player type. Valid types are \"Standard\" or \"Premium\".")
            };
        }
    }
}
