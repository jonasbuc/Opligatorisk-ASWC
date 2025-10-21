# GameFramework2D - Advanced Software Construction Mandatory Assignment

## Project Overview
This project implements a comprehensive 2D turn-based game framework in C# that demonstrates advanced software construction principles, design patterns, and best practices.

## ✅ Completed Requirements

### Core Framework Features
- **2D Game World**: Implemented `World` class with configurable dimensions
- **Creatures**: Abstract `Creature` base class with concrete implementations (Warrior, Archer, Mage, Dragon, etc.)
- **Items**: `AttackItem` and `DefenceItem` classes with durability and effects
- **Combat System**: Turn-based combat with damage calculation and defense

### Week 37 Requirements ✅
- **XML Configuration**: `ConfigurationService` loads world size, game level, and logging settings from XML
- **Singleton Logger**: `MyLogger` class with flexible TraceListener support for console and file logging

### Week 36 Requirements ✅
- **XML Documentation**: All classes documented with /// comments
- **Generated Documentation**: Ready for doxygen documentation generation

### Week 43 Requirements - SOLID Principles ✅
1. **Single Responsibility**: Each class has one clear purpose
2. **Open/Closed**: Extensible through inheritance and composition
3. **Liskov Substitution**: All derived classes can replace base classes
4. **Interface Segregation**: Small, focused interfaces (IAttackable, IHittable, ILootable)
5. **Dependency Inversion**: Depends on abstractions, not concretions

### Design Patterns ✅
1. **Singleton**: `MyLogger` class
2. **Template Method**: `Creature` base class with customizable attack behavior
3. **Observer**: Creature event notifications for hits and deaths
4. **Strategy**: `IAttackStrategy` with MeleeAttackStrategy, RangedAttackStrategy, MagicAttackStrategy
5. **Decorator**: `DefenceItemDecorator` with EnchantedDefenceDecorator, ReinforcedDefenceDecorator, CursedDefenceDecorator
6. **Composite**: `CompositeDefenceItem` for combining multiple defense items
7. **Factory**: `GameObjectFactory` with BasicGameObjectFactory and MagicalGameObjectFactory

### Week 41 Requirements ✅
- **Operator Overloading**: `Position` struct with +, -, ==, != operators and distance calculations

### Week 45 Requirements ✅
- **NuGet Package**: Created GameFramework2D.Core.1.0.0.nupkg with proper metadata

## Project Structure
```
GameFramework2D.Core/
├── Configuration/          # XML configuration system
├── Interfaces/            # Core interfaces (IAttackable, IHittable, etc.)
├── Logging/              # Singleton logger with TraceListener support
├── Models/               # Core game entities (World, Creature, Items)
├── Patterns/             # Design pattern implementations
└── README.md             # Package documentation

GameFramework2D.ConsoleDemo/
└── Program.cs            # Comprehensive demonstration application
```

## Key Technical Features

### Advanced C# Features Used
- **Generics**: Type-safe collections and interfaces
- **Events & Delegates**: Observer pattern implementation
- **Properties**: Clean data access with validation
- **Nullable Reference Types**: Enhanced type safety
- **LINQ**: Efficient data querying
- **File I/O**: XML configuration and logging
- **Exception Handling**: Robust error management

### Framework Flexibility
- **Configurable**: World size, game difficulty, logging levels
- **Extensible**: Easy to add new creature types, items, and strategies
- **Testable**: Dependency injection ready, interface-based design
- **Loggable**: Comprehensive logging throughout the framework

## Demonstration Features
The console application demonstrates:
- World creation and configuration loading
- Creature creation using Factory pattern
- Item looting and equipment
- Combat system with strategy patterns
- Decorator pattern for enhanced items
- Composite pattern for armor sets
- Position operator overloading
- Observer pattern notifications

## Files Created
- **15+ C# classes** implementing the framework
- **Console demo application** showing all features
- **XML configuration** with default settings
- **NuGet package** ready for distribution
- **Comprehensive documentation** with XML comments

## Advanced Features Beyond Requirements
- **Durability System**: Items break with use
- **Mana System**: Magic users have resource management
- **Position System**: Mathematical operations on coordinates
- **Event System**: Observer notifications for game events
- **Strategy Switching**: Runtime behavior modification
- **Composite Armor**: Complex equipment combinations

## Framework Usage Example
```csharp
// Load configuration
var config = new ConfigurationService().LoadConfiguration();

// Create world
var world = new World(config.World.MaxX, config.World.MaxY);

// Create creatures
var factory = new BasicGameObjectFactory();
var warrior = factory.CreateCreature("warrior", "Hero", 5, 5);

// Add enhanced equipment
var enchantedSword = new EnchantedDefenceDecorator(
    factory.CreateDefenseItem("sword", 0, 0), 5);

// Combat with strategy
warrior.AttackStrategy = new MeleeAttackStrategy();
int damage = warrior.Attack(enemy);
```

## Deployment
- **NuGet Package**: GameFramework2D.Core.1.0.0.nupkg
- **Symbols Package**: GameFramework2D.Core.1.0.0.snupkg
- **Documentation**: Embedded XML documentation
- **Demo Application**: Fully functional console demonstration

This framework successfully demonstrates mastery of advanced software construction principles including design patterns, SOLID principles, modern C# features, and professional development practices.