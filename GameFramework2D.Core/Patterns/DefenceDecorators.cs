using GameFramework2D.Core.Models;

namespace GameFramework2D.Core.Patterns
{
    /// <summary>
    /// Enchanted defense item that provides magical protection
    /// </summary>
    public class EnchantedDefenceDecorator : DefenceItemDecorator
    {
        private readonly int _magicalBonus;
        
        /// <summary>
        /// Initializes a new instance of the EnchantedDefenceDecorator class
        /// </summary>
        /// <param name="defenceItem">Base defense item</param>
        /// <param name="magicalBonus">Additional magical defense</param>
        public EnchantedDefenceDecorator(DefenceItem defenceItem, int magicalBonus = 2)
            : base(defenceItem)
        {
            _magicalBonus = Math.Max(0, magicalBonus);
            Name = $"Enchanted {WrappedItem.Name}";
        }
        
        /// <summary>
        /// Gets additional magical defense
        /// </summary>
        /// <param name="incomingDamage">Incoming damage</param>
        /// <returns>Magical defense bonus</returns>
        protected override int GetAdditionalDefense(int incomingDamage)
        {
            return _magicalBonus;
        }
    }
    
    /// <summary>
    /// Reinforced defense item with extra durability and protection
    /// </summary>
    public class ReinforcedDefenceDecorator : DefenceItemDecorator
    {
        private readonly double _reinforcementMultiplier;
        
        /// <summary>
        /// Initializes a new instance of the ReinforcedDefenceDecorator class
        /// </summary>
        /// <param name="defenceItem">Base defense item</param>
        /// <param name="reinforcementMultiplier">Defense multiplier</param>
        public ReinforcedDefenceDecorator(DefenceItem defenceItem, double reinforcementMultiplier = 1.5)
            : base(defenceItem)
        {
            _reinforcementMultiplier = Math.Max(1.0, reinforcementMultiplier);
            Name = $"Reinforced {WrappedItem.Name}";
        }
        
        /// <summary>
        /// Gets additional reinforcement defense
        /// </summary>
        /// <param name="incomingDamage">Incoming damage</param>
        /// <returns>Reinforcement defense bonus</returns>
        protected override int GetAdditionalDefense(int incomingDamage)
        {
            int baseDefense = WrappedItem.DefensePower;
            int reinforcedDefense = (int)(baseDefense * _reinforcementMultiplier) - baseDefense;
            return reinforcedDefense;
        }
    }
    
    /// <summary>
    /// Cursed defense item that weakens protection
    /// </summary>
    public class CursedDefenceDecorator : DefenceItemDecorator
    {
        private readonly int _cursePenalty;
        
        /// <summary>
        /// Initializes a new instance of the CursedDefenceDecorator class
        /// </summary>
        /// <param name="defenceItem">Base defense item</param>
        /// <param name="cursePenalty">Defense penalty (negative value)</param>
        public CursedDefenceDecorator(DefenceItem defenceItem, int cursePenalty = 1)
            : base(defenceItem)
        {
            _cursePenalty = Math.Max(0, cursePenalty);
            Name = $"Cursed {WrappedItem.Name}";
        }
        
        /// <summary>
        /// Gets the curse penalty (negative defense)
        /// </summary>
        /// <param name="incomingDamage">Incoming damage</param>
        /// <returns>Curse penalty (negative)</returns>
        protected override int GetAdditionalDefense(int incomingDamage)
        {
            return -_cursePenalty;
        }
    }
}