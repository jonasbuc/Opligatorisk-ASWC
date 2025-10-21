using GameFramework2D.Core.Models;

namespace GameFramework2D.Core.Patterns
{
    /// <summary>
    /// Abstract decorator for defense items (Decorator Pattern)
    /// </summary>
    public abstract class DefenceItemDecorator : DefenceItem
    {
        /// <summary>
        /// The wrapped defense item
        /// </summary>
        protected DefenceItem WrappedItem { get; private set; }
        
        /// <summary>
        /// Initializes a new instance of the DefenceItemDecorator class
        /// </summary>
        /// <param name="defenceItem">Defense item to wrap</param>
        protected DefenceItemDecorator(DefenceItem defenceItem)
            : base(defenceItem.Name, defenceItem.Position.X, defenceItem.Position.Y, 
                   defenceItem.DefensePower, defenceItem.DefenseType, defenceItem.Durability)
        {
            WrappedItem = defenceItem ?? throw new ArgumentNullException(nameof(defenceItem));
        }
        
        /// <summary>
        /// Calculates enhanced defense
        /// </summary>
        /// <param name="incomingDamage">Incoming damage</param>
        /// <returns>Damage reduction</returns>
        public override int Defend(int incomingDamage)
        {
            return WrappedItem.Defend(incomingDamage) + GetAdditionalDefense(incomingDamage);
        }
        
        /// <summary>
        /// Gets the additional defense provided by this decorator
        /// </summary>
        /// <param name="incomingDamage">Incoming damage</param>
        /// <returns>Additional defense value</returns>
        protected abstract int GetAdditionalDefense(int incomingDamage);
    }
}