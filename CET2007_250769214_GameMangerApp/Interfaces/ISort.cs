using CET2007_250769214_GameMangerApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CET2007_250769214_GameMangerApp.Interfaces
{
    public interface ISort
    {
        IReadOnlyList<Player> SortByHighScore(IEnumerable<Player> players);
    }
}
