namespace GameFramework2D.Core.Configuration
{
    /// <summary>
    /// Repræsenterer spil konfigurationen indlæst fra XML
    /// </summary>
    public class GameConfiguration
    {
        /// <summary>
        /// Verdens konfiguration
        /// </summary>
        public WorldConfig World { get; set; } = new();
        
        /// <summary>
        /// Spil niveau konfiguration
        /// </summary>
        public GameLevel GameLevel { get; set; } = GameLevel.Normal;
        
        /// <summary>
        /// Logging konfiguration
        /// </summary>
        public LoggingConfig Logging { get; set; } = new();
    }
    
    /// <summary>
    /// Verdens konfigurationsindstillinger
    /// </summary>
    public class WorldConfig
    {
        /// <summary>
        /// Maksimum X koordinat for verdenen
        /// </summary>
        public int MaxX { get; set; } = 10;
        
        /// <summary>
        /// Maksimum Y koordinat for verdenen
        /// </summary>
        public int MaxY { get; set; } = 10;
    }
    
    /// <summary>
    /// Logging konfigurationsindstillinger
    /// </summary>
    public class LoggingConfig
    {
        /// <summary>
        /// Om logging er aktiveret
        /// </summary>
        public bool Enabled { get; set; } = true;
        
        /// <summary>
        /// Minimum log niveau
        /// </summary>
        public string LogLevel { get; set; } = "Info";
        
        /// <summary>
        /// Om der skal logges til fil
        /// </summary>
        public bool LogToFile { get; set; } = false;
        
        /// <summary>
        /// Log fil sti
        /// </summary>
        public string LogFilePath { get; set; } = "game.log";
    }
    
    /// <summary>
    /// Spil sværhedsgrader
    /// </summary>
    public enum GameLevel
    {
        /// <summary>
        /// Begynder niveau
        /// </summary>
        Beginner,
        
        /// <summary>
        /// Normal niveau
        /// </summary>
        Normal,
        
        /// <summary>
        /// Ekspert niveau
        /// </summary>
        Expert
    }
}