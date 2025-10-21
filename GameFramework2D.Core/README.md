# GameFramework2D.Core

A flexible and extensible 2D turn-based game framework for C# applications, implementing multiple design patterns and best practices from advanced software construction.

## Features

### Core Components
- **World**: 2D game world with configurable dimensions
- **Creatures**: Flexible creature system with different types (Warrior, Archer, Mage, etc.)
- **Items**: Attack and defense items with durability and effects
- **Combat System**: Turn-based combat with strategy-based calculations

### Design Patterns Implemented
- **Singleton Pattern**: Logger system with flexible TraceListener support
- **Template Pattern**: Creature base class with customizable attack behavior
- **Observer Pattern**: Creature event notifications for hits and deaths
- **Strategy Pattern**: Configurable attack strategies (Melee, Ranged, Magic)
- **Decorator Pattern**: Enhanced defense items with magical/reinforced properties
- **Composite Pattern**: Combined defense items for complex armor sets
- **Factory Pattern**: Object creation for different item qualities and creature types

### Advanced Features
- **XML Configuration**: Load game settings from XML files
- **Flexible Logging**: Singleton logger with multiple TraceListener support
- **Operator Overloading**: Position calculations with mathematical operators
- **SOLID Principles**: Clean architecture following all 5 SOLID principles

## Quick Start

```csharp
using GameFramework2D.Core.Configuration;
using GameFramework2D.Core.Models;
using GameFramework2D.Core.Patterns;

// Load configuration
var configService = new ConfigurationService();
var config = configService.LoadConfiguration();

// Create world
var world = new World(config.World.MaxX, config.World.MaxY);

// Create creatures using factory
var factory = new BasicGameObjectFactory();
var warrior = factory.CreateCreature("warrior", "Sir Lancelot", 5, 5);
var archer = factory.CreateCreature("archer", "Robin Hood", 10, 10);

// Add to world
world.AddCreature(warrior);
world.AddCreature(archer);

// Create and equip items
var sword = factory.CreateAttackItem("sword", 5, 6);
var shield = factory.CreateDefenseItem("shield", 5, 7);

warrior.Loot(sword);
warrior.Loot(shield);

// Combat
int damage = warrior.Attack(archer);
Console.WriteLine($"Warrior dealt {damage} damage to archer");
```

## Configuration

Create a `gameconfig.xml` file:

```xml
<?xml version="1.0" encoding="utf-8"?>
<GameConfiguration>
  <World>
    <MaxX>20</MaxX>
    <MaxY>20</MaxY>
  </World>
  <GameLevel>Normal</GameLevel>
  <Logging>
    <Enabled>true</Enabled>
    <LogLevel>Info</LogLevel>
    <LogToFile>true</LogToFile>
    <LogFilePath>game.log</LogFilePath>
  </Logging>
</GameConfiguration>
```

## Logging

```csharp
using GameFramework2D.Core.Logging;

// Get logger instance (Singleton)
var logger = MyLogger.Instance;

// Add file logging
logger.AddTraceListener(new FileTraceListener("game.log"));

// Log messages
logger.LogInfo("Game started", "Game");
logger.LogWarning("Low health warning", "Combat");
logger.LogError("Critical error occurred", "System");
```

## Design Patterns Examples

### Strategy Pattern
```csharp
var warrior = new Warrior("Conan", 0, 0);
warrior.AttackStrategy = new MeleeAttackStrategy(); // Close combat bonus
// or
warrior.AttackStrategy = new RangedAttackStrategy(); // Ranged combat
```

### Decorator Pattern
```csharp
var baseArmor = new DefenceItem("Chain Mail", 0, 0, 5, "armor");
var enchantedArmor = new EnchantedDefenceDecorator(baseArmor, 3);
var reinforcedArmor = new ReinforcedDefenceDecorator(enchantedArmor, 1.5);
```

### Composite Pattern
```csharp
var fullPlate = new CompositeDefenceItem("Full Plate Set", 0, 0);
fullPlate.AddComponent(new DefenceItem("Helmet", 0, 0, 3, "helmet"));
fullPlate.AddComponent(new DefenceItem("Chestplate", 0, 0, 8, "armor"));
fullPlate.AddComponent(new DefenceItem("Boots", 0, 0, 2, "boots"));
```

## Requirements
- .NET 9.0 or later

## License
MIT License

## Contributing
This framework was developed as part of an Advanced Software Construction course assignment, demonstrating modern C# development practices and design patterns.