using System.Diagnostics;

namespace GameFramework2D.Core.Logging
{
    /// <summary>
    /// Singleton logger klasse med TraceListener support (Singleton Pattern)
    /// Giver fleksible logging muligheder til spil framework'et
    /// </summary>
    public sealed class MyLogger
    {
        private static readonly Lazy<MyLogger> _instance = new(() => new MyLogger());
        private readonly List<TraceListener> _traceListeners = new();
        private readonly object _lock = new();
        
        /// <summary>
        /// Henter singleton instansen af loggeren
        /// </summary>
        public static MyLogger Instance => _instance.Value;
        
        /// <summary>
        /// Henter eller sætter minimum log niveau
        /// </summary>
        public LogLevel MinLogLevel { get; set; } = LogLevel.Info;
        
        /// <summary>
        /// Henter eller sætter om logging er aktiveret
        /// </summary>
        public bool IsEnabled { get; set; } = true;
        
        /// <summary>
        /// Forhindrer ekstern instantiering (Singleton Pattern)
        /// </summary>
        private MyLogger()
        {
            // Tilføj standard konsol listener
            AddTraceListener(new ConsoleTraceListener());
        }
        
        /// <summary>
        /// Adds a trace listener to the logger
        /// </summary>
        /// <param name="listener">Trace listener to add</param>
        public void AddTraceListener(TraceListener listener)
        {
            if (listener == null)
                throw new ArgumentNullException(nameof(listener));
                
            lock (_lock)
            {
                if (!_traceListeners.Contains(listener))
                {
                    _traceListeners.Add(listener);
                }
            }
        }
        
        /// <summary>
        /// Removes a trace listener from the logger
        /// </summary>
        /// <param name="listener">Trace listener to remove</param>
        /// <returns>True if listener was removed</returns>
        public bool RemoveTraceListener(TraceListener listener)
        {
            if (listener == null)
                return false;
                
            lock (_lock)
            {
                return _traceListeners.Remove(listener);
            }
        }
        
        /// <summary>
        /// Removes all trace listeners
        /// </summary>
        public void ClearTraceListeners()
        {
            lock (_lock)
            {
                foreach (var listener in _traceListeners)
                {
                    listener.Flush();
                    listener.Close();
                }
                _traceListeners.Clear();
            }
        }
        
        /// <summary>
        /// Logs a debug message
        /// </summary>
        /// <param name="message">Message to log</param>
        /// <param name="category">Optional category</param>
        public void LogDebug(string message, string? category = null)
        {
            Log(LogLevel.Debug, message, category);
        }
        
        /// <summary>
        /// Logs an info message
        /// </summary>
        /// <param name="message">Message to log</param>
        /// <param name="category">Optional category</param>
        public void LogInfo(string message, string? category = null)
        {
            Log(LogLevel.Info, message, category);
        }
        
        /// <summary>
        /// Logs a warning message
        /// </summary>
        /// <param name="message">Message to log</param>
        /// <param name="category">Optional category</param>
        public void LogWarning(string message, string? category = null)
        {
            Log(LogLevel.Warning, message, category);
        }
        
        /// <summary>
        /// Logs an error message
        /// </summary>
        /// <param name="message">Message to log</param>
        /// <param name="category">Optional category</param>
        public void LogError(string message, string? category = null)
        {
            Log(LogLevel.Error, message, category);
        }
        
        /// <summary>
        /// Logs an exception
        /// </summary>
        /// <param name="exception">Exception to log</param>
        /// <param name="message">Additional message</param>
        /// <param name="category">Optional category</param>
        public void LogException(Exception exception, string? message = null, string? category = null)
        {
            string fullMessage = message != null 
                ? $"{message}: {exception}" 
                : exception.ToString();
            Log(LogLevel.Error, fullMessage, category);
        }
        
        /// <summary>
        /// Logs a message with specified log level
        /// </summary>
        /// <param name="level">Log level</param>
        /// <param name="message">Message to log</param>
        /// <param name="category">Optional category</param>
        public void Log(LogLevel level, string message, string? category = null)
        {
            if (!IsEnabled || level < MinLogLevel || string.IsNullOrEmpty(message))
                return;
                
            string formattedMessage = FormatMessage(level, message, category);
            
            lock (_lock)
            {
                foreach (var listener in _traceListeners.ToList())
                {
                    try
                    {
                        if (category != null)
                        {
                            listener.WriteLine(formattedMessage, category);
                        }
                        else
                        {
                            listener.WriteLine(formattedMessage);
                        }
                        listener.Flush();
                    }
                    catch (Exception ex)
                    {
                        // If a listener fails, continue with others
                        Debug.WriteLine($"TraceListener failed: {ex.Message}");
                    }
                }
            }
        }
        
        /// <summary>
        /// Formats a log message with timestamp and level
        /// </summary>
        /// <param name="level">Log level</param>
        /// <param name="message">Message to format</param>
        /// <param name="category">Optional category</param>
        /// <returns>Formatted message</returns>
        private static string FormatMessage(LogLevel level, string message, string? category)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            string levelStr = level.ToString().ToUpper().PadRight(7);
            string categoryStr = category != null ? $"[{category}] " : "";
            
            return $"{timestamp} {levelStr} {categoryStr}{message}";
        }
        
        /// <summary>
        /// Flushes all trace listeners
        /// </summary>
        public void Flush()
        {
            lock (_lock)
            {
                foreach (var listener in _traceListeners)
                {
                    listener.Flush();
                }
            }
        }
        
        /// <summary>
        /// Disposes the logger and cleans up resources
        /// </summary>
        public void Dispose()
        {
            ClearTraceListeners();
        }
    }
    
    /// <summary>
    /// Log levels for the logger
    /// </summary>
    public enum LogLevel
    {
        /// <summary>
        /// Debug level logging
        /// </summary>
        Debug = 0,
        
        /// <summary>
        /// Information level logging
        /// </summary>
        Info = 1,
        
        /// <summary>
        /// Warning level logging
        /// </summary>
        Warning = 2,
        
        /// <summary>
        /// Error level logging
        /// </summary>
        Error = 3
    }
}