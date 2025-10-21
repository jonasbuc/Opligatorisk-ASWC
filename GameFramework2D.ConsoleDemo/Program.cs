using GameFramework2D.Core.Configuration;
using GameFramework2D.Core.Interfaces;
using GameFramework2D.Core.Logging;
using GameFramework2D.Core.Models;
using GameFramework2D.Core.Patterns;
using System.Diagnostics;

namespace GameFramework2D.ConsoleDemo
{
    /// <summary>
    /// Konsol applikation der demonstrerer GameFramework2D biblioteket
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== GameFramework2D Konsol Demo ===");
            Console.WriteLine();

            try
            {
                // Initialiser logging
                SetupLogging();
                
                // Indlæs konfiguration
                var config = LoadConfiguration();
                
                // Opret og demonstrer spilverdenen
                DemonstrateFramework(config);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fejl: {ex.Message}");
                MyLogger.Instance.LogException(ex, "Demo applikations fejl");
            }
            
            Console.WriteLine("\nTryk på en vilkårlig tast for at afslutte...");
            Console.ReadKey();
        }
        
        /// <summary>
        /// Sætter logging op med konsol og fil output
        /// </summary>
        static void SetupLogging()
        {
            Console.WriteLine("Sætter logging op...");
            
            var logger = MyLogger.Instance;
            logger.MinLogLevel = LogLevel.Debug;
            
            // Tilføj fil logging
            logger.AddTraceListener(new FileTraceListener("demo.log"));
            
            logger.LogInfo("Demo applikation startet", "Demo");
            Console.WriteLine("Logging konfigureret - check demo.log for detaljerede logs");
        }
        
        /// <summary>
        /// Indlæser konfiguration fra XML
        /// </summary>
        /// <returns>Spil konfiguration</returns>
        static GameConfiguration LoadConfiguration()
        {
            Console.WriteLine("\nIndlæser konfiguration...");
            
            var configService = new ConfigurationService("demo-config.xml");
            var config = configService.LoadConfiguration();
            
            Console.WriteLine($"Verdens størrelse: {config.World.MaxX}x{config.World.MaxY}");
            Console.WriteLine($"Spil niveau: {config.GameLevel}");
            
            return config;
        }
        
        /// <summary>
        /// Demonstrerer framework funktionaliteten
        /// </summary>
        /// <param name="config">Spil konfiguration</param>
        static void DemonstrateFramework(GameConfiguration config)
        {
            Console.WriteLine("\n=== Creating Game World ===");
            
            // Create world
            var world = new World(config.World.MaxX, config.World.MaxY);
            Console.WriteLine($"Created world: {world}");
            
            // Create factories for different quality items
            var basicFactory = new BasicGameObjectFactory();
            var magicalFactory = new MagicalGameObjectFactory();
            
            Console.WriteLine("\n=== Creating Creatures ===");
            
            // Create creatures using factory pattern
            var warrior = basicFactory.CreateCreature("warrior", "Sir Lancelot", 2, 3);
            var archer = basicFactory.CreateCreature("archer", "Robin Hood", 8, 5);
            var mage = magicalFactory.CreateCreature("mage", "Gandalf", 15, 10);
            
            // Add creatures to world
            world.AddCreature(warrior);
            world.AddCreature(archer);
            world.AddCreature(mage);
            
            Console.WriteLine($"Created warrior: {warrior}");
            Console.WriteLine($"Created archer: {archer}");
            Console.WriteLine($"Created mage: {mage}");
            
            Console.WriteLine("\n=== Creating Items ===");
            
            // Create items using factory pattern
            var sword = basicFactory.CreateAttackItem("sword", 3, 3);
            var magicStaff = magicalFactory.CreateAttackItem("staff", 15, 11);
            var shield = basicFactory.CreateDefenseItem("shield", 2, 4);
            var magicArmor = magicalFactory.CreateDefenseItem("armor", 8, 6);
            
            // Add items to world
            world.AddWorldObject(sword);
            world.AddWorldObject(magicStaff);
            world.AddWorldObject(shield);
            world.AddWorldObject(magicArmor);
            
            Console.WriteLine($"Created items and added to world");
            
            Console.WriteLine("\n=== Demonstrating Looting ===");
            
            // Warrior loots sword and shield
            if (sword is ILootable lootableSword)
            {
                warrior.Loot(lootableSword);
                Console.WriteLine($"{warrior.Name} looted {sword.Name}");
            }
            
            if (shield is ILootable lootableShield)
            {
                warrior.Loot(lootableShield);
                Console.WriteLine($"{warrior.Name} looted {shield.Name}");
            }
            
            // Mage loots magic staff
            if (magicStaff is ILootable lootableStaff)
            {
                mage.Loot(lootableStaff);
                Console.WriteLine($"{mage.Name} looted {magicStaff.Name}");
            }
            
            Console.WriteLine("\n=== Demonstrating Combat ===");
            
            // Show initial stats
            Console.WriteLine($"Before combat:");
            Console.WriteLine($"  {warrior.Name}: HP={warrior.HitPoints}, Attack={warrior.AttackPower}");
            Console.WriteLine($"  {archer.Name}: HP={archer.HitPoints}, Attack={archer.AttackPower}");
            
            // Warrior attacks archer (demonstrating strategy pattern)
            Console.WriteLine($"\n{warrior.Name} attacks {archer.Name}!");
            int damage = warrior.Attack(archer);
            Console.WriteLine($"Damage dealt: {damage}");
            
            // Show results
            Console.WriteLine($"After combat:");
            Console.WriteLine($"  {warrior.Name}: HP={warrior.HitPoints}");
            Console.WriteLine($"  {archer.Name}: HP={archer.HitPoints}");
            
            Console.WriteLine("\n=== Demonstrating Decorator Pattern ===");
            
            // Create base defense item
            var baseArmor = basicFactory.CreateDefenseItem("armor", 0, 0);
            Console.WriteLine($"Base armor defense: {baseArmor.DefensePower}");
            
            // Apply decorators
            var enchantedArmor = new EnchantedDefenceDecorator(baseArmor, 3);
            var reinforcedEnchantedArmor = new ReinforcedDefenceDecorator(enchantedArmor, 1.5);
            
            Console.WriteLine($"Enchanted armor defense: {enchantedArmor.DefensePower}");
            Console.WriteLine($"Reinforced enchanted armor: {reinforcedEnchantedArmor.Name}");
            
            // Test defense
            int testDamage = 10;
            int reduction = reinforcedEnchantedArmor.Defend(testDamage);
            Console.WriteLine($"Defense against {testDamage} damage: {reduction} reduced");
            
            Console.WriteLine("\n=== Demonstrating Composite Pattern ===");
            
            // Create composite defense
            var compositeArmor = new CompositeDefenceItem("Full Plate Set", 0, 0);
            compositeArmor.AddComponent(basicFactory.CreateDefenseItem("helmet", 0, 0));
            compositeArmor.AddComponent(basicFactory.CreateDefenseItem("armor", 0, 0));
            compositeArmor.AddComponent(basicFactory.CreateDefenseItem("boots", 0, 0));
            
            Console.WriteLine($"Composite armor: {compositeArmor}");
            Console.WriteLine($"Total defense power: {compositeArmor.DefensePower}");
            
            Console.WriteLine("\n=== Demonstrating Position Operators ===");
            
            var pos1 = new Position(5, 5);
            var pos2 = new Position(3, 2);
            var sum = pos1 + pos2;
            var diff = pos1 - pos2;
            
            Console.WriteLine($"Position 1: {pos1}");
            Console.WriteLine($"Position 2: {pos2}");
            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Difference: {diff}");
            Console.WriteLine($"Distance: {pos1.DistanceTo(pos2)}");
            
            Console.WriteLine("\n=== World Statistics ===");
            Console.WriteLine($"World stats: {world.GetWorldStats()}");
            Console.WriteLine($"Living creatures: {world.LivingCreatureCount}");
            Console.WriteLine($"Total objects: {world.WorldObjects.Count}");
            
            // Demonstrate strategy switching
            Console.WriteLine("\n=== Demonstrating Strategy Switching ===");
            if (warrior is Warrior w)
            {
                Console.WriteLine($"Current strategy: {w.AttackStrategy.Name}");
                w.AttackStrategy = new RangedAttackStrategy();
                Console.WriteLine($"Switched to: {w.AttackStrategy.Name}");
            }
            
            Console.WriteLine("\n=== Demo Complete ===");
            MyLogger.Instance.LogInfo("Demo completed successfully", "Demo");
        }
    }
}
