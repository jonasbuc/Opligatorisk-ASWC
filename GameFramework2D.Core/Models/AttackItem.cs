using GameFramework2D.Core.Interfaces;

namespace GameFramework2D.Core.Models
{
    /// <summary>
    /// Represents an attack item (weapon) that can be used by creatures
    /// </summary>
    public class AttackItem : WorldObject, ILootable
    {
        /// <summary>
        /// Attack power of the item
        /// </summary>
        public int AttackPower { get; protected set; }
        
        /// <summary>
        /// Range of the attack item
        /// </summary>
        public int Range { get; protected set; }
        
        /// <summary>
        /// Durability of the item (how many uses before it breaks)
        /// </summary>
        public int Durability { get; protected set; }
        
        /// <summary>
        /// Current durability remaining
        /// </summary>
        public int CurrentDurability { get; private set; }
        
        /// <summary>
        /// Gets a value indicating whether the item is broken
        /// </summary>
        public bool IsBroken => CurrentDurability <= 0;
        
        /// <summary>
        /// Initializes a new instance of the AttackItem class
        /// </summary>
        /// <param name="name">Name of the attack item</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        /// <param name="attackPower">Attack power</param>
        /// <param name="range">Attack range</param>
        /// <param name="durability">Item durability</param>
        public AttackItem(string name, int x, int y, int attackPower, int range = 1, int durability = 100)
            : base(name, x, y, true)
        {
            AttackPower = Math.Max(0, attackPower);
            Range = Math.Max(1, range);
            Durability = Math.Max(1, durability);
            CurrentDurability = Durability;
        }
        
        /// <summary>
        /// Uses the attack item, reducing its durability
        /// </summary>
        /// <returns>The effective attack power, or 0 if broken</returns>
        public virtual int Use()
        {
            if (IsBroken)
                return 0;
                
            CurrentDurability--;
            return AttackPower;
        }
        
        /// <summary>
        /// Repairs the item to full durability
        /// </summary>
        public void Repair()
        {
            CurrentDurability = Durability;
        }
        
        /// <summary>
        /// Creates a copy of this attack item
        /// </summary>
        /// <returns>A new AttackItem with the same properties</returns>
        public virtual AttackItem Clone()
        {
            return new AttackItem(Name, Position.X, Position.Y, AttackPower, Range, Durability);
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