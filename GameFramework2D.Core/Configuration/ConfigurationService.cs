using System.Xml.Serialization;

namespace GameFramework2D.Core.Configuration
{
    /// <summary>
    /// Service for loading and saving game configuration from/to XML files
    /// </summary>
    public class ConfigurationService
    {
        private readonly string _defaultConfigPath;
        
        /// <summary>
        /// Initializes a new instance of the ConfigurationService class
        /// </summary>
        /// <param name="defaultConfigPath">Default path for configuration file</param>
        public ConfigurationService(string defaultConfigPath = "gameconfig.xml")
        {
            _defaultConfigPath = defaultConfigPath ?? throw new ArgumentNullException(nameof(defaultConfigPath));
        }
        
        /// <summary>
        /// Loads configuration from XML file
        /// </summary>
        /// <param name="configPath">Path to configuration file (optional)</param>
        /// <returns>Game configuration</returns>
        public GameConfiguration LoadConfiguration(string? configPath = null)
        {
            string filePath = configPath ?? _defaultConfigPath;
            
            if (!File.Exists(filePath))
            {
                // Create default configuration if file doesn't exist
                var defaultConfig = CreateDefaultConfiguration();
                SaveConfiguration(defaultConfig, filePath);
                return defaultConfig;
            }
            
            try
            {
                var serializer = new XmlSerializer(typeof(GameConfiguration));
                using var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                var config = (GameConfiguration?)serializer.Deserialize(fileStream);
                return config ?? CreateDefaultConfiguration();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to load configuration from {filePath}", ex);
            }
        }
        
        /// <summary>
        /// Saves configuration to XML file
        /// </summary>
        /// <param name="configuration">Configuration to save</param>
        /// <param name="configPath">Path to save configuration file (optional)</param>
        public void SaveConfiguration(GameConfiguration configuration, string? configPath = null)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));
                
            string filePath = configPath ?? _defaultConfigPath;
            
            try
            {
                var serializer = new XmlSerializer(typeof(GameConfiguration));
                using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
                serializer.Serialize(fileStream, configuration);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to save configuration to {filePath}", ex);
            }
        }
        
        /// <summary>
        /// Creates a default configuration
        /// </summary>
        /// <returns>Default game configuration</returns>
        public GameConfiguration CreateDefaultConfiguration()
        {
            return new GameConfiguration
            {
                World = new WorldConfig
                {
                    MaxX = 20,
                    MaxY = 20
                },
                GameLevel = GameLevel.Normal,
                Logging = new LoggingConfig
                {
                    Enabled = true,
                    LogLevel = "Info",
                    LogToFile = true,
                    LogFilePath = "game.log"
                }
            };
        }
        
        /// <summary>
        /// Validates configuration settings
        /// </summary>
        /// <param name="configuration">Configuration to validate</param>
        /// <returns>True if configuration is valid</returns>
        public bool ValidateConfiguration(GameConfiguration configuration)
        {
            if (configuration == null)
                return false;
                
            if (configuration.World.MaxX <= 0 || configuration.World.MaxY <= 0)
                return false;
                
            if (!Enum.IsDefined(typeof(GameLevel), configuration.GameLevel))
                return false;
                
            return true;
        }
    }
}