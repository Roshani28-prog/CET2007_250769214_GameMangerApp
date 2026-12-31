using CET2007_250769214_GameMangerApp.Models;
using CET2007_250769214_GameMangerApp.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CET2007_250769214_GameMangerApp.Services
{
    /// <summary>
    /// Implement quick sort algorithm to sort players by high score in descending order.
    /// </summary>
    public class SortPlayer: ISort
    {
        /// <summary>
        /// Sorts the players by high score in descending order using the quick sort algorithm.
        /// </summary>
        /// <param name="players">The list of players to sort.</param>
        /// <returns>The sorted list of players.</returns>
        public IReadOnlyList<Player> SortByHighScore(IEnumerable<Player> players)
        {
            ArgumentNullException.ThrowIfNull(players);
            // Create a copy of the players to avoid modifying the original collection
            Player[] result = players.ToArray();

            // No need to sort if the array has 0 or 1 elements
            if (result.Length <= 1)
                return result;

            // Perform quick sort on the array
            QuickSort(result, 0, result.Length - 1);
            return result;
        }

        /// <summary>
        /// Recursively sorts the players array using the quick sort algorithm.
        /// </summary>
        /// <param name="players">The array of players to sort.</param>
        /// <param name="low">The lower index of the subarray to sort.</param>
        /// <param name="high">The upper index of the subarray to sort.</param>
        private static void QuickSort(Player[] players, int low, int high)
        {
            if (low >= high)
                return;

            // Partition the array and get the pivot index
            int pivotIndex = Partition(players, low, high);

            // Recursively sort the subarrays on either side of the pivot
            QuickSort(players, low, pivotIndex - 1);
            QuickSort(players, pivotIndex + 1, high);
        }


        /// <summary>
        /// Partitions the players array around a pivot element, 
        /// placing elements greater than or equal to the pivot on the left and 
        /// elements less than the pivot on the right.
        /// </summary>
        private static int Partition(Player[] players, int low, int high)
        {
            // Use the last element as the pivot
            int pivot = players[high].HighScore;
            // Track the position where the next greater element should be placed
            int boundary = low - 1;

            for (int current = low; current < high; current++)
            {
                // descending order higher scores appear first
                if (players[current].HighScore >= pivot)
                {
                    boundary++;
                    (players[boundary], players[current]) = (players[current], players[boundary]);
                }
            }
            // Place the pivot in its correct position
            (players[boundary + 1], players[high]) = (players[high], players[boundary + 1]);

            return boundary + 1;
        }
    }
}
