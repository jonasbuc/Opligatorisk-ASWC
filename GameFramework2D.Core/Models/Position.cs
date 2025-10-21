namespace GameFramework2D.Core.Models
{
    /// <summary>
    /// Represents a position in 2D space with operator overloading support
    /// </summary>
    public struct Position
    {
        /// <summary>
        /// X coordinate
        /// </summary>
        public int X { get; set; }
        
        /// <summary>
        /// Y coordinate
        /// </summary>
        public int Y { get; set; }
        
        /// <summary>
        /// Initializes a new instance of the Position struct
        /// </summary>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        public Position(int x, int y)
        {
            X = x;
            Y = y;
        }
        
        /// <summary>
        /// Adds two positions together
        /// </summary>
        /// <param name="left">First position</param>
        /// <param name="right">Second position</param>
        /// <returns>Sum of the two positions</returns>
        public static Position operator +(Position left, Position right)
        {
            return new Position(left.X + right.X, left.Y + right.Y);
        }
        
        /// <summary>
        /// Subtracts one position from another
        /// </summary>
        /// <param name="left">First position</param>
        /// <param name="right">Second position</param>
        /// <returns>Difference between the two positions</returns>
        public static Position operator -(Position left, Position right)
        {
            return new Position(left.X - right.X, left.Y - right.Y);
        }
        
        /// <summary>
        /// Checks if two positions are equal
        /// </summary>
        /// <param name="left">First position</param>
        /// <param name="right">Second position</param>
        /// <returns>True if positions are equal</returns>
        public static bool operator ==(Position left, Position right)
        {
            return left.X == right.X && left.Y == right.Y;
        }
        
        /// <summary>
        /// Checks if two positions are not equal
        /// </summary>
        /// <param name="left">First position</param>
        /// <param name="right">Second position</param>
        /// <returns>True if positions are not equal</returns>
        public static bool operator !=(Position left, Position right)
        {
            return !(left == right);
        }
        
        /// <summary>
        /// Calculates the Manhattan distance between two positions
        /// </summary>
        /// <param name="other">Other position</param>
        /// <returns>Manhattan distance</returns>
        public int DistanceTo(Position other)
        {
            return Math.Abs(X - other.X) + Math.Abs(Y - other.Y);
        }
        
        /// <summary>
        /// Returns string representation of the position
        /// </summary>
        /// <returns>String representation</returns>
        public override string ToString()
        {
            return $"({X}, {Y})";
        }
        
        /// <summary>
        /// Determines whether the specified object is equal to the current object
        /// </summary>
        /// <param name="obj">Object to compare</param>
        /// <returns>True if objects are equal</returns>
        public override bool Equals(object? obj)
        {
            if (obj is Position position)
            {
                return this == position;
            }
            return false;
        }
        
        /// <summary>
        /// Returns the hash code for this instance
        /// </summary>
        /// <returns>Hash code</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }
    }
}