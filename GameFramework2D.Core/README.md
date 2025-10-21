# GameFramework2D.Core

Et fleksibelt og udvidbart 2D turbaseret spil framework til C# applikationer, der implementerer flere designmønstre og bedste praksis fra avanceret softwarekonstruktion.

## Funktioner

### Kernekompomenter
- **Verden**: 2D spilverden med konfigurerbare dimensioner
- **Skabninger**: Fleksibelt skabningssystem med forskellige typer (Kriger, Bueskytte, Magiker, osv.)
- **Genstande**: Angreb- og forsvarsgenstande med holdbarhed og effekter
- **Kampystem**: Turbaseret kamp med strategibaserede beregninger

### Implementerede Designmønstre
- **Singleton Mønster**: Logger system med fleksibel TraceListener support
- **Template Mønster**: Skabning basisklasse med tilpasselige angrebsadfærd
- **Observer Mønster**: Skabning event notifikationer for træfere og dødsfald
- **Strategy Mønster**: Konfigurerbare angrebsstrategier (Nærkamp, Fjernkamp, Magi)
- **Decorator Mønster**: Forbedrede forsvarsgenstande med magiske/forstærkede egenskaber
- **Composite Mønster**: Kombinerede forsvarsgenstande til komplekse rustningssæt
- **Factory Mønster**: Objektoprettelse til forskellige genstandskvaliteter og skabningstyper

### Avancerede Funktioner
- **XML Konfiguration**: Indlæs spilindstillinger fra XML filer
- **Fleksibel Logging**: Singleton logger med flere TraceListener support
- **Operator Overloading**: Positionsberegninger med matematiske operatorer
- **SOLID Principper**: Ren arkitektur der følger alle 5 SOLID principper

## Hurtig Start

```csharp
using GameFramework2D.Core.Configuration;
using GameFramework2D.Core.Models;
using GameFramework2D.Core.Patterns;

// Indlæs konfiguration
var configService = new ConfigurationService();
var config = configService.LoadConfiguration();

// Opret verden
var world = new World(config.World.MaxX, config.World.MaxY);

// Opret skabninger med factory
var factory = new BasicGameObjectFactory();
var warrior = factory.CreateCreature("warrior", "Sir Lancelot", 5, 5);
var archer = factory.CreateCreature("archer", "Robin Hood", 10, 10);

// Tilføj til verden
world.AddCreature(warrior);
world.AddCreature(archer);

// Opret og udstyr genstande
var sword = factory.CreateAttackItem("sword", 5, 6);
var shield = factory.CreateDefenseItem("shield", 5, 7);

warrior.Loot(sword);
warrior.Loot(shield);

// Kamp
int damage = warrior.Attack(archer);
Console.WriteLine($"Kriger gjorde {damage} skade på bueskytte");
```

## Konfiguration

Opret en `gameconfig.xml` fil:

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

// Hent logger instans (Singleton)
var logger = MyLogger.Instance;

// Tilføj fil logging
logger.AddTraceListener(new FileTraceListener("game.log"));

// Log beskeder
logger.LogInfo("Spil startet", "Game");
logger.LogWarning("Lav sundhed advarsel", "Combat");
logger.LogError("Kritisk fejl opstod", "System");
```

## Designmønster Eksempler

### Strategy Mønster
```csharp
var warrior = new Warrior("Conan", 0, 0);
warrior.AttackStrategy = new MeleeAttackStrategy(); // Nærkamps bonus
// eller
warrior.AttackStrategy = new RangedAttackStrategy(); // Fjernkamp
```

### Decorator Mønster
```csharp
var baseArmor = new DefenceItem("Kæde Rustning", 0, 0, 5, "armor");
var enchantedArmor = new EnchantedDefenceDecorator(baseArmor, 3);
var reinforcedArmor = new ReinforcedDefenceDecorator(enchantedArmor, 1.5);
```

### Composite Mønster
```csharp
var fullPlate = new CompositeDefenceItem("Fuldt Plade Sæt", 0, 0);
fullPlate.AddComponent(new DefenceItem("Hjelm", 0, 0, 3, "helmet"));
fullPlate.AddComponent(new DefenceItem("Brystplade", 0, 0, 8, "armor"));
fullPlate.AddComponent(new DefenceItem("Støvler", 0, 0, 2, "boots"));
```

## Krav
- .NET 9.0 eller senere

## Licens
MIT Licens

## Bidrag
Dette framework blev udviklet som del af en Avanceret Softwarekonstruktion kursusopgave, der demonstrerer moderne C# udviklingspraksis og designmønstre.