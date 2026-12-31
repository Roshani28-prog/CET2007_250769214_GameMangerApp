using CET2007_250769214_GameMangerApp.Models;
using CET2007_250769214_GameMangerApp.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CET2007_250769214_GameMangerApp.Services
{
    public class SortPlayer: ISort
    {
        public IReadOnlyList<Player> SortByHighScore(IEnumerable<Player> players)
        {
            ArgumentNullException.ThrowIfNull(players);
            Player[] result = players.ToArray();

            if (result.Length <= 1)
                return result;

            QuickSort(result, 0, result.Length - 1);
            return result;
        }

        private static void QuickSort(Player[] players, int low, int high)
        {
            while (low < high)
            {
                int pivot = Partition(players, low, high);

                if (pivot - low < high - pivot)
                {
                    QuickSort(players, low, pivot - 1);
                    low = pivot + 1;
                }
                else
                {
                    QuickSort(players, pivot + 1, high);
                    high = pivot - 1;
                }
            }
        }

        private static int Partition(Player[] players, int low, int high)
        {
            int pivot = players[high].HighScore;
            int boundary = low - 1;

            for (int current = low; current < high; current++)
            {
                if (players[current].HighScore >= pivot)
                {
                    boundary++;
                    (players[boundary], players[current]) = (players[current], players[boundary]);
                }
            }

            (players[boundary + 1], players[high]) = (players[high], players[boundary + 1]);

            return boundary + 1;
        }
    }
}
