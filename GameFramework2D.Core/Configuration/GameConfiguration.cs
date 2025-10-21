namespace GameFramework2D.Core.Configuration
{
    /// <summary>
    /// Represents the game configuration loaded from XML
    /// </summary>
    public class GameConfiguration
    {
        /// <summary>
        /// World configuration
        /// </summary>
        public WorldConfig World { get; set; } = new();
        
        /// <summary>
        /// Game level configuration
        /// </summary>
        public GameLevel GameLevel { get; set; } = GameLevel.Normal;
        
        /// <summary>
        /// Logging configuration
        /// </summary>
        public LoggingConfig Logging { get; set; } = new();
    }
    
    /// <summary>
    /// World configuration settings
    /// </summary>
    public class WorldConfig
    {
        /// <summary>
        /// Maximum X coordinate of the world
        /// </summary>
        public int MaxX { get; set; } = 10;
        
        /// <summary>
        /// Maximum Y coordinate of the world
        /// </summary>
        public int MaxY { get; set; } = 10;
    }
    
    /// <summary>
    /// Logging configuration settings
    /// </summary>
    public class LoggingConfig
    {
        /// <summary>
        /// Whether logging is enabled
        /// </summary>
        public bool Enabled { get; set; } = true;
        
        /// <summary>
        /// Minimum log level
        /// </summary>
        public string LogLevel { get; set; } = "Info";
        
        /// <summary>
        /// Whether to log to file
        /// </summary>
        public bool LogToFile { get; set; } = false;
        
        /// <summary>
        /// Log file path
        /// </summary>
        public string LogFilePath { get; set; } = "game.log";
    }
    
    /// <summary>
    /// Game difficulty levels
    /// </summary>
    public enum GameLevel
    {
        /// <summary>
        /// Beginner level
        /// </summary>
        Beginner,
        
        /// <summary>
        /// Normal level
        /// </summary>
        Normal,
        
        /// <summary>
        /// Expert level
        /// </summary>
        Expert
    }
}