using GameFramework2D.Core.Interfaces;
using GameFramework2D.Core.Patterns;

namespace GameFramework2D.Core.Models
{
    /// <summary>
    /// Warrior creature - strong melee fighter
    /// </summary>
    public class Warrior : Creature
    {
        /// <summary>
        /// Attack strategy for this warrior
        /// </summary>
        public IAttackStrategy AttackStrategy { get; set; }
        
        /// <summary>
        /// Gets the base attack power for warriors
        /// </summary>
        protected override int BaseAttackPower => 8;
        
        /// <summary>
        /// Initializes a new instance of the Warrior class
        /// </summary>
        /// <param name="name">Name of the warrior</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        public Warrior(string name, int x, int y) : base(name, x, y, 100)
        {
            AttackStrategy = new MeleeAttackStrategy();
        }
        
        /// <summary>
        /// Calculates damage using strategy pattern
        /// </summary>
        /// <param name="target">Target creature</param>
        /// <returns>Damage amount</returns>
        protected override int CalculateDamage(ICreature target)
        {
            int distance = Math.Abs(X - target.X) + Math.Abs(Y - target.Y);
            return AttackStrategy.Execute(AttackPower, distance);
        }
    }
    
    /// <summary>
    /// Archer creature - ranged fighter
    /// </summary>
    public class Archer : Creature
    {
        /// <summary>
        /// Attack strategy for this archer
        /// </summary>
        public IAttackStrategy AttackStrategy { get; set; }
        
        /// <summary>
        /// Gets the base attack power for archers
        /// </summary>
        protected override int BaseAttackPower => 6;
        
        /// <summary>
        /// Initializes a new instance of the Archer class
        /// </summary>
        /// <param name="name">Name of the archer</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        public Archer(string name, int x, int y) : base(name, x, y, 80)
        {
            AttackStrategy = new RangedAttackStrategy();
        }
        
        /// <summary>
        /// Calculates damage using strategy pattern
        /// </summary>
        /// <param name="target">Target creature</param>
        /// <returns>Damage amount</returns>
        protected override int CalculateDamage(ICreature target)
        {
            int distance = Math.Abs(X - target.X) + Math.Abs(Y - target.Y);
            return AttackStrategy.Execute(AttackPower, distance);
        }
    }
    
    /// <summary>
    /// Mage creature - magical fighter
    /// </summary>
    public class Mage : Creature
    {
        /// <summary>
        /// Attack strategy for this mage
        /// </summary>
        public IAttackStrategy AttackStrategy { get; set; }
        
        /// <summary>
        /// Mana points for casting spells
        /// </summary>
        public int ManaPoints { get; protected set; }
        
        /// <summary>
        /// Maximum mana points
        /// </summary>
        public int MaxManaPoints { get; protected set; }
        
        /// <summary>
        /// Gets the base attack power for mages
        /// </summary>
        protected override int BaseAttackPower => 10;
        
        /// <summary>
        /// Initializes a new instance of the Mage class
        /// </summary>
        /// <param name="name">Name of the mage</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        public Mage(string name, int x, int y) : base(name, x, y, 60)
        {
            AttackStrategy = new MagicAttackStrategy();
            MaxManaPoints = 50;
            ManaPoints = MaxManaPoints;
        }
        
        /// <summary>
        /// Calculates damage using strategy pattern and mana
        /// </summary>
        /// <param name="target">Target creature</param>
        /// <returns>Damage amount</returns>
        protected override int CalculateDamage(ICreature target)
        {
            if (ManaPoints < 5)
                return BaseAttackPower / 2; // Reduced damage without mana
                
            int distance = Math.Abs(X - target.X) + Math.Abs(Y - target.Y);
            return AttackStrategy.Execute(AttackPower, distance);
        }
        
        /// <summary>
        /// Executes attack and consumes mana
        /// </summary>
        /// <param name="target">Target creature</param>
        /// <param name="damage">Damage to deal</param>
        protected override void ExecuteAttack(ICreature target, int damage)
        {
            base.ExecuteAttack(target, damage);
            ManaPoints = Math.Max(0, ManaPoints - 5); // Consume mana
        }
        
        /// <summary>
        /// Restores mana points
        /// </summary>
        /// <param name="amount">Amount to restore</param>
        public void RestoreMana(int amount)
        {
            ManaPoints = Math.Min(MaxManaPoints, ManaPoints + amount);
        }
    }
    
    /// <summary>
    /// Elite warrior with enhanced abilities
    /// </summary>
    public class EliteWarrior : Warrior
    {
        /// <summary>
        /// Gets the enhanced base attack power
        /// </summary>
        protected override int BaseAttackPower => 12;
        
        /// <summary>
        /// Initializes a new instance of the EliteWarrior class
        /// </summary>
        /// <param name="name">Name of the elite warrior</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        public EliteWarrior(string name, int x, int y) : base(name, x, y)
        {
            HitPoints = 150;
            MaxHitPoints = 150;
        }
    }
    
    /// <summary>
    /// Ranger master with enhanced archery skills
    /// </summary>
    public class RangerMaster : Archer
    {
        /// <summary>
        /// Gets the enhanced base attack power
        /// </summary>
        protected override int BaseAttackPower => 10;
        
        /// <summary>
        /// Initializes a new instance of the RangerMaster class
        /// </summary>
        /// <param name="name">Name of the ranger master</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        public RangerMaster(string name, int x, int y) : base(name, x, y)
        {
            HitPoints = 120;
            MaxHitPoints = 120;
        }
    }
    
    /// <summary>
    /// Archmage with powerful magic abilities
    /// </summary>
    public class Archmage : Mage
    {
        /// <summary>
        /// Gets the enhanced base attack power
        /// </summary>
        protected override int BaseAttackPower => 15;
        
        /// <summary>
        /// Initializes a new instance of the Archmage class
        /// </summary>
        /// <param name="name">Name of the archmage</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        public Archmage(string name, int x, int y) : base(name, x, y)
        {
            HitPoints = 100;
            MaxHitPoints = 100;
            MaxManaPoints = 100;
            ManaPoints = MaxManaPoints;
        }
    }
    
    /// <summary>
    /// Dragon - powerful magical creature
    /// </summary>
    public class Dragon : Creature
    {
        /// <summary>
        /// Fire breath range
        /// </summary>
        public int BreathRange { get; private set; } = 5;
        
        /// <summary>
        /// Gets the base attack power for dragons
        /// </summary>
        protected override int BaseAttackPower => 20;
        
        /// <summary>
        /// Initializes a new instance of the Dragon class
        /// </summary>
        /// <param name="name">Name of the dragon</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        public Dragon(string name, int x, int y) : base(name, x, y, 200)
        {
        }
        
        /// <summary>
        /// Checks if dragon can attack (has longer range)
        /// </summary>
        /// <param name="target">Target to check</param>
        /// <returns>True if target is in range</returns>
        protected override bool CanAttack(ICreature target)
        {
            int distance = Math.Abs(X - target.X) + Math.Abs(Y - target.Y);
            return distance <= BreathRange;
        }
        
        /// <summary>
        /// Dragon fire breath attack
        /// </summary>
        /// <param name="target">Target creature</param>
        /// <returns>Damage amount</returns>
        protected override int CalculateDamage(ICreature target)
        {
            // Dragons do consistent fire damage regardless of distance
            return AttackPower;
        }
    }
}