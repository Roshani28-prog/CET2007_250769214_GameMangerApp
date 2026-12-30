using System;
using System.Collections.Generic;
using System.Text;

namespace CET2007_250769214_GameMangerApp.Interfaces
{
    /// <summary>
    /// Defines contract for application logging.
    /// </summary>
    public interface ILogger
    {
        // Records an informational message.
        void Info(string message);
        // Records a warning message.
        void Warning(string message);
        // Records an error message.
        void Error(string message, Exception? ex = null);
    }
}
