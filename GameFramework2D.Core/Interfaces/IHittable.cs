namespace GameFramework2D.Core.Interfaces
{
    /// <summary>
    /// Interface for objects that can be hit and take damage
    /// </summary>
    public interface IHittable
    {
        /// <summary>
        /// Receives damage from an attack
        /// </summary>
        /// <param name="damage">The amount of damage to receive</param>
        void ReceiveHit(int damage);
        
        /// <summary>
        /// Gets or sets the current hit points
        /// </summary>
        int HitPoints { get; set; }
        
        /// <summary>
        /// Gets a value indicating whether the object is dead
        /// </summary>
        bool IsDead { get; }
    }
}