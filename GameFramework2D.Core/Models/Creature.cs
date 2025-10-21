using GameFramework2D.Core.Interfaces;

namespace GameFramework2D.Core.Models
{
    /// <summary>
    /// Abstrakt basisklasse for alle skabninger i spilverdenen (Template Pattern)
    /// Implementerer Observer mønster for træffe notifikationer
    /// </summary>
    public abstract class Creature : ICreature
    {
        private readonly List<ICreatureObserver> _observers = new();
        private int _hitPoints;

        /// <summary>
        /// Henter eller sætter X koordinat positionen
        /// </summary>
        public int X { get; set; }
        
        /// <summary>
        /// Henter eller sætter Y koordinat positionen
        /// </summary>
        public int Y { get; set; }
        
        /// <summary>
        /// Henter skabningens navn
        /// </summary>
        public string Name { get; protected set; }
        
        /// <summary>
        /// Henter eller sætter nuværende livspunkter
        /// </summary>
        public int HitPoints 
        { 
            get => _hitPoints;
            set => _hitPoints = Math.Max(0, value);
        }
        
        /// <summary>
        /// Henter maksimum livspunkter
        /// </summary>
        public int MaxHitPoints { get; protected set; }
        
        /// <summary>
        /// Henter en værdi der indikerer om skabningen er død
        /// </summary>
        public bool IsDead => HitPoints <= 0;
        
        /// <summary>
        /// Gets the list of attack items
        /// </summary>
        public List<AttackItem> AttackItems { get; private set; } = new();
        
        /// <summary>
        /// Gets the list of defence items
        /// </summary>
        public List<DefenceItem> DefenceItems { get; private set; } = new();
        
        /// <summary>
        /// Gets the total attack power from all attack items
        /// </summary>
        public virtual int AttackPower 
        { 
            get 
            {
                return BaseAttackPower + AttackItems
                    .Where(item => !item.IsBroken)
                    .Sum(item => item.AttackPower);
            }
        }
        
        /// <summary>
        /// Gets the base attack power without items
        /// </summary>
        protected abstract int BaseAttackPower { get; }
        
        /// <summary>
        /// Initializes a new instance of the Creature class
        /// </summary>
        /// <param name="name">Name of the creature</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        /// <param name="hitPoints">Initial hit points</param>
        protected Creature(string name, int x, int y, int hitPoints)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            X = x;
            Y = y;
            MaxHitPoints = Math.Max(1, hitPoints);
            HitPoints = MaxHitPoints;
        }
        
        /// <summary>
        /// Template method for attacking (Template Pattern)
        /// </summary>
        /// <param name="target">The target to attack</param>
        /// <returns>Damage dealt</returns>
        public int Attack(ICreature target)
        {
            if (target == null || IsDead || target.IsDead)
                return 0;
                
            // Template method steps
            if (!CanAttack(target))
                return 0;
                
            int damage = CalculateDamage(target);
            ExecuteAttack(target, damage);
            OnAttackComplete(target, damage);
            
            return damage;
        }
        
        /// <summary>
        /// Checks if this creature can attack the target (Template Pattern step)
        /// </summary>
        /// <param name="target">Target to check</param>
        /// <returns>True if attack is possible</returns>
        protected virtual bool CanAttack(ICreature target)
        {
            // Default implementation: check if target is in range
            int distance = Math.Abs(X - target.X) + Math.Abs(Y - target.Y);
            int maxRange = AttackItems.Any() ? AttackItems.Max(item => item.Range) : 1;
            return distance <= maxRange;
        }
        
        /// <summary>
        /// Calculates the damage to deal (Template Pattern step)
        /// </summary>
        /// <param name="target">Target creature</param>
        /// <returns>Damage amount</returns>
        protected virtual int CalculateDamage(ICreature target)
        {
            return AttackPower;
        }
        
        /// <summary>
        /// Executes the actual attack (Template Pattern step)
        /// </summary>
        /// <param name="target">Target creature</param>
        /// <param name="damage">Damage to deal</param>
        protected virtual void ExecuteAttack(ICreature target, int damage)
        {
            // Use attack items (reduce durability)
            foreach (var item in AttackItems.Where(i => !i.IsBroken))
            {
                item.Use();
            }
            
            target.ReceiveHit(damage);
        }
        
        /// <summary>
        /// Called after attack is complete (Template Pattern step)
        /// </summary>
        /// <param name="target">Target creature</param>
        /// <param name="damage">Damage dealt</param>
        protected virtual void OnAttackComplete(ICreature target, int damage)
        {
            // Override in derived classes for special effects
        }
        
        /// <summary>
        /// Receives damage from an attack
        /// </summary>
        /// <param name="damage">Amount of damage to receive</param>
        public virtual void ReceiveHit(int damage)
        {
            if (IsDead || damage <= 0)
                return;
                
            // Calculate defense
            int totalDefense = CalculateDefense(damage);
            int actualDamage = Math.Max(0, damage - totalDefense);
            
            HitPoints -= actualDamage;
            
            // Notify observers
            NotifyHit(actualDamage);
            
            if (IsDead)
            {
                NotifyDeath();
            }
        }
        
        /// <summary>
        /// Calculates total defense against incoming damage
        /// </summary>
        /// <param name="incomingDamage">The incoming damage</param>
        /// <returns>Total defense value</returns>
        protected virtual int CalculateDefense(int incomingDamage)
        {
            return DefenceItems
                .Where(item => !item.IsBroken)
                .Sum(item => item.Defend(incomingDamage));
        }
        
        /// <summary>
        /// Loots an object from the world
        /// </summary>
        /// <param name="lootable">The object to loot</param>
        public virtual void Loot(ILootable lootable)
        {
            if (lootable == null || IsDead)
                return;
                
            lootable.Loot();
            
            // If it's an item, add it to inventory
            if (lootable is AttackItem attackItem)
            {
                AttackItems.Add(attackItem.Clone());
            }
            else if (lootable is DefenceItem defenseItem)
            {
                DefenceItems.Add(defenseItem.Clone());
            }
        }
        
        /// <summary>
        /// Moves the creature to a new position
        /// </summary>
        /// <param name="newX">New X coordinate</param>
        /// <param name="newY">New Y coordinate</param>
        public virtual void MoveTo(int newX, int newY)
        {
            if (!IsDead)
            {
                X = newX;
                Y = newY;
            }
        }
        
        /// <summary>
        /// Adds an observer to receive notifications
        /// </summary>
        /// <param name="observer">Observer to add</param>
        public void AddObserver(ICreatureObserver observer)
        {
            if (observer != null && !_observers.Contains(observer))
            {
                _observers.Add(observer);
            }
        }
        
        /// <summary>
        /// Removes an observer
        /// </summary>
        /// <param name="observer">Observer to remove</param>
        public void RemoveObserver(ICreatureObserver observer)
        {
            _observers.Remove(observer);
        }
        
        /// <summary>
        /// Notifies observers when creature is hit
        /// </summary>
        /// <param name="damage">Damage taken</param>
        private void NotifyHit(int damage)
        {
            foreach (var observer in _observers.ToList())
            {
                observer.OnCreatureHit(this, damage);
            }
        }
        
        /// <summary>
        /// Notifies observers when creature dies
        /// </summary>
        private void NotifyDeath()
        {
            foreach (var observer in _observers.ToList())
            {
                observer.OnCreatureDeath(this);
            }
        }
        
        /// <summary>
        /// Returns string representation of the creature
        /// </summary>
        /// <returns>String representation</returns>
        public override string ToString()
        {
            return $"{Name} at ({X}, {Y}) - HP: {HitPoints}/{MaxHitPoints}";
        }
    }
}