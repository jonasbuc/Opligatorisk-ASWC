using GameFramework2D.Core.Interfaces;

namespace GameFramework2D.Core.Models
{
    /// <summary>
    /// Represents a defense item (armor) that can protect creatures
    /// </summary>
    public class DefenceItem : WorldObject, ILootable
    {
        /// <summary>
        /// Defense power of the item (damage reduction)
        /// </summary>
        public int DefensePower { get; protected set; }
        
        /// <summary>
        /// Durability of the item
        /// </summary>
        public int Durability { get; protected set; }
        
        /// <summary>
        /// Current durability remaining
        /// </summary>
        public int CurrentDurability { get; protected set; }
        
        /// <summary>
        /// Type of defense item (helmet, armor, boots, etc.)
        /// </summary>
        public string DefenseType { get; protected set; }
        
        /// <summary>
        /// Gets a value indicating whether the item is broken
        /// </summary>
        public bool IsBroken => CurrentDurability <= 0;
        
        /// <summary>
        /// Initializes a new instance of the DefenceItem class
        /// </summary>
        /// <param name="name">Name of the defense item</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        /// <param name="defensePower">Defense power</param>
        /// <param name="defenseType">Type of defense</param>
        /// <param name="durability">Item durability</param>
        public DefenceItem(string name, int x, int y, int defensePower, string defenseType = "armor", int durability = 100)
            : base(name, x, y, true)
        {
            DefensePower = Math.Max(0, defensePower);
            DefenseType = defenseType ?? "armor";
            Durability = Math.Max(1, durability);
            CurrentDurability = Durability;
        }
        
        /// <summary>
        /// Calculates damage reduction when defending against an attack
        /// </summary>
        /// <param name="incomingDamage">The incoming damage amount</param>
        /// <returns>The amount of damage to reduce</returns>
        public virtual int Defend(int incomingDamage)
        {
            if (IsBroken || incomingDamage <= 0)
                return 0;
                
            int reduction = Math.Min(DefensePower, incomingDamage);
            
            // Reduce durability based on damage blocked
            CurrentDurability = Math.Max(0, CurrentDurability - (reduction / 2));
            
            return reduction;
        }
        
        /// <summary>
        /// Repairs the item to full durability
        /// </summary>
        public void Repair()
        {
            CurrentDurability = Durability;
        }
        
        /// <summary>
        /// Creates a copy of this defense item
        /// </summary>
        /// <returns>A new DefenceItem with the same properties</returns>
        public virtual DefenceItem Clone()
        {
            return new DefenceItem(Name, Position.X, Position.Y, DefensePower, DefenseType, Durability);
        }
        
        /// <summary>
        /// Performs the loot action (ILootable implementation)
        /// </summary>
        public virtual void Loot()
        {
            // Implementation for when this item is looted
            // Could trigger events, effects, etc.
        }
    }
}