using GameFramework2D.Core.Interfaces;
using GameFramework2D.Core.Logging;

namespace GameFramework2D.Core.Models
{
    /// <summary>
    /// Repræsenterer spilverdenen der indeholder skabninger og objekter
    /// Implementerer Observer mønster til at overvåge skabnings events
    /// </summary>
    public class World : ICreatureObserver
    {
        private readonly List<ICreature> _creatures = new();
        private readonly List<WorldObject> _worldObjects = new();
        private readonly MyLogger _logger = MyLogger.Instance;
        
        /// <summary>
        /// Maksimum X koordinat for verdenen
        /// </summary>
        public int MaxX { get; private set; }
        
        /// <summary>
        /// Maksimum Y koordinat for verdenen
        /// </summary>
        public int MaxY { get; private set; }
        
        /// <summary>
        /// Henter listen af skabninger i verdenen
        /// </summary>
        public IReadOnlyList<ICreature> Creatures => _creatures.AsReadOnly();
        
        /// <summary>
        /// Henter listen af verdensobjekter
        /// </summary>
        public IReadOnlyList<WorldObject> WorldObjects => _worldObjects.AsReadOnly();
        
        /// <summary>
        /// Henter antallet af levende skabninger
        /// </summary>
        public int LivingCreatureCount => _creatures.Count(c => !c.IsDead);
        
        /// <summary>
        /// Initialiserer en ny instans af World klassen
        /// </summary>
        /// <param name="maxX">Maksimum X koordinat</param>
        /// <param name="maxY">Maksimum Y koordinat</param>
        public World(int maxX, int maxY)
        {
            MaxX = Math.Max(1, maxX);
            MaxY = Math.Max(1, maxY);
            
            _logger.LogInfo($"Verden oprettet med dimensioner {MaxX}x{MaxY}", "World");
        }
        
        /// <summary>
        /// Adds a creature to the world
        /// </summary>
        /// <param name="creature">Creature to add</param>
        /// <returns>True if successfully added</returns>
        public bool AddCreature(ICreature creature)
        {
            if (creature == null)
                return false;
                
            if (!IsValidPosition(creature.X, creature.Y))
            {
                _logger.LogWarning($"Cannot add creature {creature.Name} at invalid position ({creature.X}, {creature.Y})", "World");
                return false;
            }
                
            if (_creatures.Contains(creature))
                return false;
                
            _creatures.Add(creature);
            
            // Subscribe to creature events if it's our Creature class
            if (creature is Creature concreteCreature)
            {
                concreteCreature.AddObserver(this);
            }
            
            _logger.LogInfo($"Creature {creature.Name} added to world at ({creature.X}, {creature.Y})", "World");
            return true;
        }
        
        /// <summary>
        /// Removes a creature from the world
        /// </summary>
        /// <param name="creature">Creature to remove</param>
        /// <returns>True if successfully removed</returns>
        public bool RemoveCreature(ICreature creature)
        {
            if (creature == null)
                return false;
                
            bool removed = _creatures.Remove(creature);
            
            if (removed)
            {
                // Unsubscribe from creature events
                if (creature is Creature concreteCreature)
                {
                    concreteCreature.RemoveObserver(this);
                }
                
                _logger.LogInfo($"Creature {creature.Name} removed from world", "World");
            }
            
            return removed;
        }
        
        /// <summary>
        /// Adds a world object
        /// </summary>
        /// <param name="worldObject">Object to add</param>
        /// <returns>True if successfully added</returns>
        public bool AddWorldObject(WorldObject worldObject)
        {
            if (worldObject == null)
                return false;
                
            if (!IsValidPosition(worldObject.Position.X, worldObject.Position.Y))
                return false;
                
            _worldObjects.Add(worldObject);
            return true;
        }
        
        /// <summary>
        /// Removes a world object
        /// </summary>
        /// <param name="worldObject">Object to remove</param>
        /// <returns>True if successfully removed</returns>
        public bool RemoveWorldObject(WorldObject worldObject)
        {
            return _worldObjects.Remove(worldObject);
        }
        
        /// <summary>
        /// Gets creatures at a specific position
        /// </summary>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        /// <returns>List of creatures at the position</returns>
        public IEnumerable<ICreature> GetCreaturesAt(int x, int y)
        {
            return _creatures.Where(c => c.X == x && c.Y == y);
        }
        
        /// <summary>
        /// Gets world objects at a specific position
        /// </summary>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        /// <returns>List of objects at the position</returns>
        public IEnumerable<WorldObject> GetWorldObjectsAt(int x, int y)
        {
            return _worldObjects.Where(obj => obj.Position.X == x && obj.Position.Y == y);
        }
        
        /// <summary>
        /// Gets lootable objects at a specific position
        /// </summary>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        /// <returns>List of lootable objects</returns>
        public IEnumerable<ILootable> GetLootableObjectsAt(int x, int y)
        {
            return _worldObjects
                .Where(obj => obj.Position.X == x && obj.Position.Y == y && obj is ILootable)
                .Cast<ILootable>();
        }
        
        /// <summary>
        /// Checks if a position is valid within the world bounds
        /// </summary>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        /// <returns>True if position is valid</returns>
        public bool IsValidPosition(int x, int y)
        {
            return x >= 0 && x < MaxX && y >= 0 && y < MaxY;
        }
        
        /// <summary>
        /// Removes all dead creatures from the world
        /// </summary>
        public void RemoveDeadCreatures()
        {
            _creatures.RemoveAll(c => c.IsDead);
        }
        
        /// <summary>
        /// Removes all removable objects that have been looted
        /// </summary>
        public void RemoveLootedObjects()
        {
            _worldObjects.RemoveAll(obj => obj.IsRemovable && 
                obj is ILootable lootable && 
                // This would need to be tracked separately in a real implementation
                false);
        }
        
        /// <summary>
        /// Gets all creatures within a certain range of a position
        /// </summary>
        /// <param name="x">Center X coordinate</param>
        /// <param name="y">Center Y coordinate</param>
        /// <param name="range">Range to search</param>
        /// <returns>Creatures within range</returns>
        public IEnumerable<ICreature> GetCreaturesInRange(int x, int y, int range)
        {
            return _creatures.Where(c => 
                Math.Abs(c.X - x) + Math.Abs(c.Y - y) <= range);
        }
        
        /// <summary>
        /// Checks if there's an obstacle at the given position
        /// </summary>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        /// <returns>True if there's an obstacle</returns>
        public bool HasObstacleAt(int x, int y)
        {
            return _worldObjects.Any(obj => 
                obj.Position.X == x && 
                obj.Position.Y == y && 
                !obj.IsRemovable);
        }
        
        /// <summary>
        /// Returns string representation of the world
        /// </summary>
        /// <returns>String representation</returns>
        public override string ToString()
        {
            return $"World {MaxX}x{MaxY} - Creatures: {_creatures.Count}, Objects: {_worldObjects.Count}";
        }
        
        /// <summary>
        /// Gets world statistics
        /// </summary>
        /// <returns>World statistics string</returns>
        public string GetWorldStats()
        {
            int livingCreatures = LivingCreatureCount;
            int deadCreatures = _creatures.Count - livingCreatures;
            int totalObjects = _worldObjects.Count;
            
            return $"World ({MaxX}x{MaxY}) - Living: {livingCreatures}, Dead: {deadCreatures}, Objects: {totalObjects}";
        }
        
        /// <summary>
        /// Called when a creature is hit (Observer pattern)
        /// </summary>
        /// <param name="creature">Creature that was hit</param>
        /// <param name="damage">Damage taken</param>
        public void OnCreatureHit(ICreature creature, int damage)
        {
            _logger.LogInfo($"{creature.Name} took {damage} damage (HP: {creature.HitPoints})", "Combat");
        }
        
        /// <summary>
        /// Called when a creature dies (Observer pattern)
        /// </summary>
        /// <param name="creature">Creature that died</param>
        public void OnCreatureDeath(ICreature creature)
        {
            _logger.LogInfo($"{creature.Name} has died at ({creature.X}, {creature.Y})", "Combat");
        }
    }
}