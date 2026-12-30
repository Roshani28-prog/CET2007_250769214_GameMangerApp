using CET2007_250769214_GameMangerApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CET2007_250769214_GameMangerApp.Interfaces
{
    public interface ISearch
    {
        Player? FindById(IEnumerable<Player> players, Guid id);
        Player? FindByUsername(IEnumerable<Player> players, string username);
    }
}
