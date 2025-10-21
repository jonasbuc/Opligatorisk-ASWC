# GameFramework2D - Obligatorisk Opgave i Avanceret Software Konstruktion

## Projektoversigt
Dette projekt implementerer et omfattende 2D turbaseret spil framework i C# der demonstrerer avancerede softwarekonstruktionsprincipper, designmønstre og bedste praksis.

## ✅ Gennemførte Krav

### Kernefunktioner i Framework
- **2D Spilverden**: Implementeret `World` klasse med konfigurerbare dimensioner
- **Skabninger**: Abstrakt `Creature` basisklasse med konkrete implementeringer (Kriger, Bueskytte, Magiker, Drage, osv.)
- **Genstande**: `AttackItem` og `DefenceItem` klasser med holdbarhed og effekter
- **Kampsystem**: Turbaseret kamp med skadeberegning og forsvar

### Uge 37 Krav ✅
- **XML Konfiguration**: `ConfigurationService` indlæser verdenstørrelse, spilniveau og logging indstillinger fra XML
- **Singleton Logger**: `MyLogger` klasse med fleksibel TraceListener support til konsol og fil logging

### Uge 36 Krav ✅
- **XML Dokumentation**: Alle klasser dokumenteret med /// kommentarer
- **Genereret Dokumentation**: Klar til doxygen dokumentationsgenerering

### Uge 43 Krav - SOLID Principper ✅
1. **Single Responsibility**: Hver klasse har ét klart formål
2. **Open/Closed**: Udvidelig gennem arv og komposition
3. **Liskov Substitution**: Alle afledte klasser kan erstatte basisklasser
4. **Interface Segregation**: Små, fokuserede interfaces (IAttackable, IHittable, ILootable)
5. **Dependency Inversion**: Afhænger af abstraktioner, ikke konkretioner

### Designmønstre ✅
1. **Singleton**: `MyLogger` klasse
2. **Template Method**: `Creature` basisklasse med tilpasselig angrebsadfærd
3. **Observer**: Skabning event notifikationer for træfere og dødsfald
4. **Strategy**: `IAttackStrategy` med MeleeAttackStrategy, RangedAttackStrategy, MagicAttackStrategy
5. **Decorator**: `DefenceItemDecorator` med EnchantedDefenceDecorator, ReinforcedDefenceDecorator, CursedDefenceDecorator
6. **Composite**: `CompositeDefenceItem` til at kombinere flere forsvarsgenstande
7. **Factory**: `GameObjectFactory` med BasicGameObjectFactory og MagicalGameObjectFactory

### Uge 41 Krav ✅
- **Operator Overloading**: `Position` struct med +, -, ==, != operatorer og afstandsberegninger

### Uge 45 Krav ✅
- **NuGet Pakke**: Oprettet GameFramework2D.Core.1.0.0.nupkg med korrekt metadata

## Projektstruktur
```
GameFramework2D.Core/
├── Configuration/          # XML konfigurationssystem
├── Interfaces/            # Kerne interfaces (IAttackable, IHittable, osv.)
├── Logging/              # Singleton logger med TraceListener support
├── Models/               # Kerne spil entiteter (World, Creature, Items)
├── Patterns/             # Designmønster implementeringer
└── README.md             # Pakke dokumentation

GameFramework2D.ConsoleDemo/
└── Program.cs            # Omfattende demonstrations applikation
```

## Vigtige Tekniske Funktioner

### Brugte Avancerede C# Funktioner
- **Generics**: Type-sikre samlinger og interfaces
- **Events & Delegates**: Observer mønster implementering
- **Properties**: Ren dataadgang med validering
- **Nullable Reference Types**: Forbedret type sikkerhed
- **LINQ**: Effektiv data forespørgsel
- **File I/O**: XML konfiguration og logging
- **Exception Handling**: Robust fejlhåndtering

### Framework Fleksibilitet
- **Konfigurerbar**: Verdenstørrelse, spilvanskelighed, logging niveauer
- **Udvidelig**: Let at tilføje nye skabningstyper, genstande og strategier
- **Testbar**: Dependency injection klar, interface-baseret design
- **Loggbar**: Omfattende logging gennem hele framework'et

## Demonstrationsfunktioner
Konsol applikationen demonstrerer:
- Verdens oprettelse og konfigurations indlæsning
- Skabnings oprettelse med Factory mønster
- Genstand plyndring og udstyr
- Kampsystem med strategimønstre
- Decorator mønster til forbedrede genstande
- Composite mønster til rustningssæt
- Position operator overloading
- Observer mønster notifikationer

## Oprettede Filer
- **15+ C# klasser** der implementerer framework'et
- **Konsol demo applikation** der viser alle funktioner
- **XML konfiguration** med standardindstillinger
- **NuGet pakke** klar til distribution
- **Omfattende dokumentation** med XML kommentarer

## Avancerede Funktioner Udover Krav
- **Holdbarhedssystem**: Genstande går i stykker ved brug
- **Mana System**: Magi brugere har ressourcehåndtering
- **Positionssystem**: Matematiske operationer på koordinater
- **Event System**: Observer notifikationer for spil events
- **Strategi Skift**: Runtime adfærdsmodifikation
- **Sammensatte Rustninger**: Komplekse udstyrskombinationer

## Framework Brug Eksempel
```csharp
// Indlæs konfiguration
var config = new ConfigurationService().LoadConfiguration();

// Opret verden
var world = new World(config.World.MaxX, config.World.MaxY);

// Opret skabninger
var factory = new BasicGameObjectFactory();
var warrior = factory.CreateCreature("warrior", "Helt", 5, 5);

// Tilføj forbedret udstyr
var enchantedSword = new EnchantedDefenceDecorator(
    factory.CreateDefenseItem("sword", 0, 0), 5);

// Kamp med strategi
warrior.AttackStrategy = new MeleeAttackStrategy();
int damage = warrior.Attack(enemy);
```

## Deployment
- **NuGet Pakke**: GameFramework2D.Core.1.0.0.nupkg
- **Symbols Pakke**: GameFramework2D.Core.1.0.0.snupkg
- **Dokumentation**: Indlejret XML dokumentation
- **Demo Applikation**: Fuldt funktionel konsol demonstration

Dette framework demonstrerer succesfuldt beherskelse af avancerede softwarekonstruktionsprincipper inklusive designmønstre, SOLID principper, moderne C# funktioner og professionel udviklingspraksis.
