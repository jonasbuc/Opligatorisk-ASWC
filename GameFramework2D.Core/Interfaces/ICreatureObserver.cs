namespace GameFramework2D.Core.Interfaces
{
    /// <summary>
    /// Interface for observing creature events
    /// </summary>
    public interface ICreatureObserver
    {
        /// <summary>
        /// Called when a creature is hit
        /// </summary>
        /// <param name="creature">The creature that was hit</param>
        /// <param name="damage">The damage taken</param>
        void OnCreatureHit(ICreature creature, int damage);
        
        /// <summary>
        /// Called when a creature dies
        /// </summary>
        /// <param name="creature">The creature that died</param>
        void OnCreatureDeath(ICreature creature);
    }
}