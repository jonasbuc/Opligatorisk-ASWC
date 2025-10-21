using GameFramework2D.Core.Models;

namespace GameFramework2D.Core.Interfaces
{
    /// <summary>
    /// Interface for objects that can perform attacks
    /// </summary>
    public interface IAttackable
    {
        /// <summary>
        /// Performs an attack on a target creature
        /// </summary>
        /// <param name="target">The target creature to attack</param>
        /// <returns>The amount of damage dealt</returns>
        int Attack(ICreature target);
        
        /// <summary>
        /// Gets the total attack power
        /// </summary>
        int AttackPower { get; }
    }
}