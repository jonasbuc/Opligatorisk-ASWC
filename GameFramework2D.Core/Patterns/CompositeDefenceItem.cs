using GameFramework2D.Core.Models;

namespace GameFramework2D.Core.Patterns
{
    /// <summary>
    /// Composite defense item that combines multiple defense items (Composite Pattern)
    /// </summary>
    public class CompositeDefenceItem : DefenceItem
    {
        private readonly List<DefenceItem> _components = new();
        
        /// <summary>
        /// Gets the list of component defense items
        /// </summary>
        public IReadOnlyList<DefenceItem> Components => _components.AsReadOnly();
        
        /// <summary>
        /// Initializes a new instance of the CompositeDefenceItem class
        /// </summary>
        /// <param name="name">Name of the composite item</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        public CompositeDefenceItem(string name, int x, int y)
            : base(name, x, y, 0, "composite", 1)
        {
        }
        
        /// <summary>
        /// Adds a defense item to the composite
        /// </summary>
        /// <param name="item">Defense item to add</param>
        public void AddComponent(DefenceItem item)
        {
            if (item != null && !_components.Contains(item))
            {
                _components.Add(item);
                UpdateCompositeStats();
            }
        }
        
        /// <summary>
        /// Removes a defense item from the composite
        /// </summary>
        /// <param name="item">Defense item to remove</param>
        /// <returns>True if item was removed</returns>
        public bool RemoveComponent(DefenceItem item)
        {
            bool removed = _components.Remove(item);
            if (removed)
            {
                UpdateCompositeStats();
            }
            return removed;
        }
        
        /// <summary>
        /// Clears all components from the composite
        /// </summary>
        public void ClearComponents()
        {
            _components.Clear();
            UpdateCompositeStats();
        }
        
        /// <summary>
        /// Calculates total defense from all components
        /// </summary>
        /// <param name="incomingDamage">Incoming damage</param>
        /// <returns>Total defense reduction</returns>
        public override int Defend(int incomingDamage)
        {
            if (IsBroken || incomingDamage <= 0)
                return 0;
                
            int totalDefense = 0;
            foreach (var component in _components.Where(c => !c.IsBroken))
            {
                totalDefense += component.Defend(incomingDamage);
            }
            
            // Reduce composite durability based on usage
            if (totalDefense > 0)
            {
                CurrentDurability = Math.Max(0, CurrentDurability - 1);
            }
            
            return totalDefense;
        }
        
        /// <summary>
        /// Updates the composite's stats based on components
        /// </summary>
        private void UpdateCompositeStats()
        {
            if (!_components.Any())
            {
                DefensePower = 0;
                Durability = 1;
                CurrentDurability = 1;
                return;
            }
            
            // Combine defense power (with diminishing returns)
            int totalDefense = _components.Sum(c => c.DefensePower);
            DefensePower = (int)(totalDefense * 0.8); // 20% penalty for combining
            
            // Use average durability
            Durability = (int)_components.Average(c => c.Durability);
            CurrentDurability = (int)_components.Average(c => c.CurrentDurability);
            
            // Update defense type
            DefenseType = string.Join("+", _components.Select(c => c.DefenseType).Distinct());
        }
        
        /// <summary>
        /// Repairs all components in the composite
        /// </summary>
        public new void Repair()
        {
            base.Repair();
            foreach (var component in _components)
            {
                component.Repair();
            }
        }
        
        /// <summary>
        /// Gets the number of active (non-broken) components
        /// </summary>
        public int ActiveComponentCount => _components.Count(c => !c.IsBroken);
        
        /// <summary>
        /// Creates a copy of this composite defense item
        /// </summary>
        /// <returns>A new CompositeDefenceItem with copied components</returns>
        public override DefenceItem Clone()
        {
            var clone = new CompositeDefenceItem(Name, Position.X, Position.Y);
            foreach (var component in _components)
            {
                clone.AddComponent(component.Clone());
            }
            return clone;
        }
        
        /// <summary>
        /// Returns string representation including component count
        /// </summary>
        /// <returns>String representation</returns>
        public override string ToString()
        {
            return $"{base.ToString()} (Components: {_components.Count}, Active: {ActiveComponentCount})";
        }
    }
}