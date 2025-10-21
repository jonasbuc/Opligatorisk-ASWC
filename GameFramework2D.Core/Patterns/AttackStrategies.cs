namespace GameFramework2D.Core.Patterns
{
    /// <summary>
    /// Melee attack strategy - bonus damage at close range
    /// </summary>
    public class MeleeAttackStrategy : IAttackStrategy
    {
        /// <summary>
        /// Gets the name of the strategy
        /// </summary>
        public string Name => "Melee Attack";
        
        /// <summary>
        /// Executes melee attack with close-range bonus
        /// </summary>
        /// <param name="attackPower">Base attack power</param>
        /// <param name="distance">Distance to target</param>
        /// <returns>Modified attack power</returns>
        public int Execute(int attackPower, int distance)
        {
            if (distance <= 1)
            {
                // Bonus damage for adjacent attacks
                return (int)(attackPower * 1.2);
            }
            else if (distance <= 2)
            {
                // Normal damage for short range
                return attackPower;
            }
            else
            {
                // Reduced damage for longer range
                return (int)(attackPower * 0.5);
            }
        }
    }
    
    /// <summary>
    /// Ranged attack strategy - consistent damage at range
    /// </summary>
    public class RangedAttackStrategy : IAttackStrategy
    {
        /// <summary>
        /// Gets the name of the strategy
        /// </summary>
        public string Name => "Ranged Attack";
        
        /// <summary>
        /// Executes ranged attack with consistent damage
        /// </summary>
        /// <param name="attackPower">Base attack power</param>
        /// <param name="distance">Distance to target</param>
        /// <returns>Modified attack power</returns>
        public int Execute(int attackPower, int distance)
        {
            if (distance <= 3)
            {
                // Optimal range
                return attackPower;
            }
            else if (distance <= 6)
            {
                // Reduced damage at longer range
                return (int)(attackPower * 0.8);
            }
            else
            {
                // Very long range penalty
                return (int)(attackPower * 0.6);
            }
        }
    }
    
    /// <summary>
    /// Magic attack strategy - ignores some defenses
    /// </summary>
    public class MagicAttackStrategy : IAttackStrategy
    {
        /// <summary>
        /// Gets the name of the strategy
        /// </summary>
        public string Name => "Magic Attack";
        
        /// <summary>
        /// Executes magic attack with consistent power
        /// </summary>
        /// <param name="attackPower">Base attack power</param>
        /// <param name="distance">Distance to target</param>
        /// <returns>Modified attack power</returns>
        public int Execute(int attackPower, int distance)
        {
            // Magic attacks have consistent power regardless of distance
            // But might have mana cost or cooldown in a full implementation
            return attackPower;
        }
    }
}