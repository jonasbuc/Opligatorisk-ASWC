using GameFramework2D.Core.Models;

namespace GameFramework2D.Core.Patterns
{
    /// <summary>
    /// Concrete factory for creating basic game objects
    /// </summary>
    public class BasicGameObjectFactory : GameObjectFactory
    {
        /// <summary>
        /// Creates an attack item based on type
        /// </summary>
        /// <param name="type">Type of attack item (sword, bow, staff, axe)</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        /// <returns>Created attack item</returns>
        public override AttackItem CreateAttackItem(string type, int x, int y)
        {
            return type.ToLower() switch
            {
                "sword" => new AttackItem("Iron Sword", x, y, 8, 1, 100),
                "bow" => new AttackItem("Wooden Bow", x, y, 6, 5, 80),
                "staff" => new AttackItem("Magic Staff", x, y, 10, 3, 60),
                "axe" => new AttackItem("Battle Axe", x, y, 12, 1, 120),
                "dagger" => new AttackItem("Steel Dagger", x, y, 5, 1, 90),
                _ => new AttackItem("Basic Weapon", x, y, 4, 1, 50)
            };
        }
        
        /// <summary>
        /// Creates a defense item based on type
        /// </summary>
        /// <param name="type">Type of defense item (shield, armor, helmet, boots)</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        /// <returns>Created defense item</returns>
        public override DefenceItem CreateDefenseItem(string type, int x, int y)
        {
            return type.ToLower() switch
            {
                "shield" => new DefenceItem("Iron Shield", x, y, 5, "shield", 100),
                "armor" => new DefenceItem("Chain Mail", x, y, 8, "armor", 150),
                "helmet" => new DefenceItem("Iron Helmet", x, y, 3, "helmet", 80),
                "boots" => new DefenceItem("Leather Boots", x, y, 2, "boots", 60),
                "cloak" => new DefenceItem("Magic Cloak", x, y, 4, "cloak", 70),
                _ => new DefenceItem("Basic Protection", x, y, 2, "basic", 40)
            };
        }
        
        /// <summary>
        /// Creates a creature based on type
        /// </summary>
        /// <param name="type">Type of creature (warrior, archer, mage)</param>
        /// <param name="name">Name of the creature</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        /// <returns>Created creature</returns>
        public override Creature CreateCreature(string type, string name, int x, int y)
        {
            return type.ToLower() switch
            {
                "warrior" => new Warrior(name, x, y),
                "archer" => new Archer(name, x, y),
                "mage" => new Mage(name, x, y),
                _ => new Warrior(name, x, y) // Default to warrior
            };
        }
    }
    
    /// <summary>
    /// Factory for creating advanced/magical game objects
    /// </summary>
    public class MagicalGameObjectFactory : GameObjectFactory
    {
        /// <summary>
        /// Creates a magical attack item
        /// </summary>
        /// <param name="type">Type of magical attack item</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        /// <returns>Created magical attack item</returns>
        public override AttackItem CreateAttackItem(string type, int x, int y)
        {
            return type.ToLower() switch
            {
                "sword" => new AttackItem("Enchanted Sword", x, y, 15, 2, 200),
                "bow" => new AttackItem("Elven Bow", x, y, 12, 7, 150),
                "staff" => new AttackItem("Arcane Staff", x, y, 20, 4, 120),
                "axe" => new AttackItem("Runic Axe", x, y, 18, 1, 180),
                "wand" => new AttackItem("Crystal Wand", x, y, 14, 3, 100),
                _ => new AttackItem("Magical Weapon", x, y, 10, 2, 100)
            };
        }
        
        /// <summary>
        /// Creates a magical defense item
        /// </summary>
        /// <param name="type">Type of magical defense item</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        /// <returns>Created magical defense item</returns>
        public override DefenceItem CreateDefenseItem(string type, int x, int y)
        {
            return type.ToLower() switch
            {
                "shield" => new DefenceItem("Magical Shield", x, y, 10, "shield", 200),
                "armor" => new DefenceItem("Plate Armor", x, y, 15, "armor", 250),
                "helmet" => new DefenceItem("Crown of Protection", x, y, 8, "helmet", 150),
                "boots" => new DefenceItem("Boots of Swiftness", x, y, 5, "boots", 120),
                "robe" => new DefenceItem("Mage Robe", x, y, 12, "robe", 180),
                _ => new DefenceItem("Enchanted Protection", x, y, 6, "magical", 100)
            };
        }
        
        /// <summary>
        /// Creates a magical creature
        /// </summary>
        /// <param name="type">Type of magical creature</param>
        /// <param name="name">Name of the creature</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        /// <returns>Created magical creature</returns>
        public override Creature CreateCreature(string type, string name, int x, int y)
        {
            return type.ToLower() switch
            {
                "warrior" => new EliteWarrior(name, x, y),
                "archer" => new RangerMaster(name, x, y),
                "mage" => new Archmage(name, x, y),
                "dragon" => new Dragon(name, x, y),
                _ => new EliteWarrior(name, x, y)
            };
        }
    }
}