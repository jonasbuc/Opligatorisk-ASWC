namespace GameFramework2D.Core.Interfaces
{
    /// <summary>
    /// Interface for objects that can be looted
    /// </summary>
    public interface ILootable
    {
        /// <summary>
        /// Gets a value indicating whether the object can be removed when looted
        /// </summary>
        bool IsRemovable { get; }
        
        /// <summary>
        /// Performs the loot action
        /// </summary>
        void Loot();
    }
}