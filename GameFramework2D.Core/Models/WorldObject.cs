using GameFramework2D.Core.Interfaces;

namespace GameFramework2D.Core.Models
{
    /// <summary>
    /// Base class for all objects that exist in the game world
    /// </summary>
    public abstract class WorldObject
    {
        /// <summary>
        /// Unique identifier for the world object
        /// </summary>
        public Guid Id { get; private set; }
        
        /// <summary>
        /// Position of the object in the world
        /// </summary>
        public Position Position { get; set; }
        
        /// <summary>
        /// Name of the world object
        /// </summary>
        public string Name { get; protected set; }
        
        /// <summary>
        /// Indicates whether this object can be removed from the world
        /// </summary>
        public virtual bool IsRemovable { get; protected set; }
        
        /// <summary>
        /// Initializes a new instance of the WorldObject class
        /// </summary>
        /// <param name="name">Name of the object</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        /// <param name="isRemovable">Whether the object can be removed</param>
        protected WorldObject(string name, int x, int y, bool isRemovable = false)
        {
            Id = Guid.NewGuid();
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Position = new Position(x, y);
            IsRemovable = isRemovable;
        }
        
        /// <summary>
        /// Returns string representation of the world object
        /// </summary>
        /// <returns>String representation</returns>
        public override string ToString()
        {
            return $"{Name} at {Position}";
        }
    }
}