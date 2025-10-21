using GameFramework2D.Core.Models;

namespace GameFramework2D.Core.Interfaces
{
    /// <summary>
    /// Interface for creatures in the game world
    /// </summary>
    public interface ICreature : IAttackable, IHittable
    {
        /// <summary>
        /// Gets or sets the X coordinate position
        /// </summary>
        int X { get; set; }
        
        /// <summary>
        /// Gets or sets the Y coordinate position
        /// </summary>
        int Y { get; set; }
        
        /// <summary>
        /// Gets the creature's name
        /// </summary>
        string Name { get; }
        
        /// <summary>
        /// Gets the list of attack items
        /// </summary>
        List<AttackItem> AttackItems { get; }
        
        /// <summary>
        /// Gets the list of defence items
        /// </summary>
        List<DefenceItem> DefenceItems { get; }
        
        /// <summary>
        /// Loots an object from the world
        /// </summary>
        /// <param name="lootable">The object to loot</param>
        void Loot(ILootable lootable);
        
        /// <summary>
        /// Moves to a new position
        /// </summary>
        /// <param name="newX">New X coordinate</param>
        /// <param name="newY">New Y coordinate</param>
        void MoveTo(int newX, int newY);
    }
}