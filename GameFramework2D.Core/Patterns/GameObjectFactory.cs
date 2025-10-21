using GameFramework2D.Core.Models;

namespace GameFramework2D.Core.Patterns
{
    /// <summary>
    /// Abstract factory for creating game objects (Factory Pattern)
    /// </summary>
    public abstract class GameObjectFactory
    {
        /// <summary>
        /// Creates an attack item
        /// </summary>
        /// <param name="type">Type of attack item</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        /// <returns>Created attack item</returns>
        public abstract AttackItem CreateAttackItem(string type, int x, int y);
        
        /// <summary>
        /// Creates a defense item
        /// </summary>
        /// <param name="type">Type of defense item</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        /// <returns>Created defense item</returns>
        public abstract DefenceItem CreateDefenseItem(string type, int x, int y);
        
        /// <summary>
        /// Creates a creature
        /// </summary>
        /// <param name="type">Type of creature</param>
        /// <param name="name">Name of the creature</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        /// <returns>Created creature</returns>
        public abstract Creature CreateCreature(string type, string name, int x, int y);
    }
}