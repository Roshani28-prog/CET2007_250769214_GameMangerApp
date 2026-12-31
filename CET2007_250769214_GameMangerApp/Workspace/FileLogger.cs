using CET2007_250769214_GameMangerApp.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CET2007_250769214_GameMangerApp.Workspace
{
    /// <summary>
    /// Writes application log entries to a file.
    /// </summary>
    /// <remarks>Log entries include a UTC timestamp and severity level.</remarks>
    public class FileLogger : ILogger
    {
        private readonly string path;
        // Synchronization object to ensure thread-safe writes to the log file.
        private readonly object sync = new();

        /// <summary>
        /// Create a new instance of <see cref="FileLogger"/> with the specified log file path.
        /// </summary>
        /// <param name="path">The path to the log file.</param>
        public FileLogger(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Log path required.");

            this.path = Path.GetFullPath(path);

            Directory.CreateDirectory(Path.GetDirectoryName(this.path)!);
        }

        /// <summary>
        /// Record an informational message to the log file.
        /// </summary>
        /// <param name="message">The message to log.</param>
        public void Info(string message)=> Write("INFO", message);

        /// <summary>
        /// Record a warning message to the log file.
        /// </summary>
        /// <param name="message">The message to log.</param>
        public void Warning(string message)=> Write("WARNING", message);

        /// <summary>
        /// Record an error message to the log file.
        /// </summary>
        /// <param name="message">The message to log.</param>
        /// <param name="ex">The exception associated with the error, if any.</param>
        public void Error(string message, Exception? ex = null)
            => Write("ERROR", ex == null ? message : $"{message}: {ex.Message}");

        /// <summary>
        /// Formats and appends a log entry to the log file.
        /// </summary>
        /// <param name="level">The severity level of the log entry.</param>
        /// <param name="message">The message to log.</param>
        private void Write(string level, string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Log message cannot be empty.", nameof(message));

            // Format the log entry with a UTC timestamp, severity level, and message.
            string entry = $"{DateTime.UtcNow:O} [{level}] {message}{Environment.NewLine}";

            lock (sync)
            {
                // Append the log entry to the file in a thread-safe manner.
                File.AppendAllText(path, entry);
            }
        }

    }
}
