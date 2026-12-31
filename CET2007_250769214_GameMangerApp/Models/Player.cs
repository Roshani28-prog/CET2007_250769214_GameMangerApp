using System;
using System.Collections.Generic;
using System.Text;

namespace CET2007_250769214_GameMangerApp.Models
{
    /// <summary>
    /// This abstract class gives a shared structure for different player categories,
    /// such as StandardPlayer and PremiumPlayer
    /// </summary>
    public abstract class Player
    {
        public Guid Id { get; private set; }

        public string Username { get; private set; }

        public double HoursPlayed { get; private set; }

        public int HighScore { get; private set; }

        public DateTime CreatedAtUtc { get; private set; }

        /// <summary>
        /// Initializes a new instance of the Player class with the specified parameters.
        /// </summary>
        /// <param name="id"> Unique identifier for the player.</param>
        /// <param name="username"> The player's username.</param>
        /// <param name="hours"> The number of hours the player has played.</param>
        /// <param name="score"> The player's high score.</param>
        /// <param name="createdAtUtc"> The UTC timestamp when the player was created.</param>
        /// <exception cref="ArgumentException">Thrown when the player ID or username is invalid.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the hours or score is negative.</exception>
        protected Player(
        Guid id,
        string username,
        double hours = 0,
        int score = 0,
        DateTime? createdAtUtc = null)
        {
            // Validate input parameters and throw exceptions for invalid values using Guard clauses.
            if (id == Guid.Empty)
                throw new ArgumentException(
                    "Player ID cannot be empty.", nameof(id));

            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException(
                    "Username cannot be empty.", nameof(username));

            if (hours < 0 || double.IsNaN(hours) ||
                double.IsInfinity(hours))
                throw new ArgumentOutOfRangeException(nameof(hours));

            if (score < 0)
                throw new ArgumentOutOfRangeException(nameof(score));

            Id = Guid.NewGuid();
            Username = username.Trim();
            HoursPlayed = 0;
            HighScore = 0;
            CreatedAtUtc = createdAtUtc ?? DateTime.UtcNow;

        }


        /// <summary>
        ///  Update player's name after validation
        /// </summary>
        /// <param name="username">The new username for the player.</param>
        
        public void UpdateUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException(
                    "Username cannot be empty.", nameof(username));

            Username = username.Trim();
        }

        /// <summary>
        /// Records additional gameplay hours and updates the high score
        /// when the new score is greater than the existing high score.
        /// </summary>
        /// <param name="additionalHours">Additional hours played.</param>
        /// <param name="newScore">Score achieved in the latest game session.</param>
        
        public void RecordGameplay(double additionalHours, int newScore)
        {
            // Decline invalid gameplay information before changing statistics.
            if (additionalHours < 0 ||
                double.IsNaN(additionalHours) ||
                double.IsInfinity(additionalHours))
                throw new ArgumentOutOfRangeException(
                    nameof(additionalHours));

            if (newScore < 0)
                throw new ArgumentOutOfRangeException(nameof(newScore));

            // Update the estimated gaming hours.
            HoursPlayed += additionalHours;

            // A high score should only increase, never decrease.
            if (newScore > HighScore)
            {
                HighScore = newScore;
            }
        }

        /// <summary>
        /// Returns the category of the player.
        /// </summary>
        public abstract string GetPlayerType();
    }
}
