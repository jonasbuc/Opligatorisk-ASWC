using System.Diagnostics;

namespace GameFramework2D.Core.Logging
{
    /// <summary>
    /// Custom file trace listener for logging to files
    /// </summary>
    public class FileTraceListener : TraceListener
    {
        private readonly string _filePath;
        private readonly object _lock = new();
        
        /// <summary>
        /// Initializes a new instance of the FileTraceListener class
        /// </summary>
        /// <param name="filePath">Path to the log file</param>
        public FileTraceListener(string filePath)
        {
            _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
            
            // Ensure directory exists
            string? directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }
        
        /// <summary>
        /// Writes a message to the log file
        /// </summary>
        /// <param name="message">Message to write</param>
        public override void Write(string? message)
        {
            if (string.IsNullOrEmpty(message))
                return;
                
            lock (_lock)
            {
                try
                {
                    File.AppendAllText(_filePath, message);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Failed to write to log file {_filePath}: {ex.Message}");
                }
            }
        }
        
        /// <summary>
        /// Writes a line to the log file
        /// </summary>
        /// <param name="message">Message to write</param>
        public override void WriteLine(string? message)
        {
            Write(message + Environment.NewLine);
        }
        
        /// <summary>
        /// Flushes the listener (no-op for file writing)
        /// </summary>
        public override void Flush()
        {
            // File.AppendAllText automatically flushes
        }
        
        /// <summary>
        /// Closes the listener
        /// </summary>
        public override void Close()
        {
            base.Close();
        }
        
        /// <summary>
        /// Disposes the listener
        /// </summary>
        /// <param name="disposing">True if disposing</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Close();
            }
            base.Dispose(disposing);
        }
    }
}