namespace GameFramework2D.Core.Patterns
{
    /// <summary>
    /// Strategy interface for different attack strategies
    /// </summary>
    public interface IAttackStrategy
    {
        /// <summary>
        /// Executes the attack strategy
        /// </summary>
        /// <param name="attackPower">Base attack power</param>
        /// <param name="distance">Distance to target</param>
        /// <returns>Modified attack power</returns>
        int Execute(int attackPower, int distance);
        
        /// <summary>
        /// Gets the name of the strategy
        /// </summary>
        string Name { get; }
    }
}