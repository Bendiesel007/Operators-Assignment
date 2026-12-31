using OperatorsAssignment;
using System;
using System.Collections.Generic;
using System.Text;

namespace OperatorsAssignment
{
    /// Represents an employee with Id, FirstName, and LastName.
    public class Employee
    {
        // Auto-implemented properties for employee details
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // Overload the == operator to compare employees by Id
        public static bool operator ==(Employee e1, Employee e2)
        {
            // Handle null cases to avoid NullReferenceException
            if (ReferenceEquals(e1, e2))
                return true; // Same reference or both null

            if (ReferenceEquals(e1, null) || ReferenceEquals(e2, null))
                return false; // One is null, the other is not

            return e1.Id == e2.Id; // Compare Id values
        }

        // Overload the != operator (must be paired with ==)
        public static bool operator !=(Employee e1, Employee e2)
        {
            return !(e1 == e2); // Negate the == result
        }

        // Override Equals for consistency with == operator
        public override bool Equals(object obj)
        {
            if (obj is Employee other)
                return this.Id == other.Id;
            return false;
        }

        // Override GetHashCode for consistency with Equals
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}


