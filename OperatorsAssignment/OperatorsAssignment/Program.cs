using System;

namespace OperatorsAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create first employee object and assign values
            Employee emp1 = new Employee
            {
                Id = 101,
                FirstName = "Alice",
                LastName = "Johnson"
            };

            // Create second employee object and assign values
            Employee emp2 = new Employee
            {
                Id = 101, // Same Id as emp1 to test equality
                FirstName = "Bob",
                LastName = "Smith"
            };

            // Compare employees using overloaded == operator
            Console.WriteLine("Comparing emp1 and emp2 using == operator:");
            if (emp1 == emp2)
                Console.WriteLine("Employees are equal (same Id).");
            else
                Console.WriteLine("Employees are NOT equal.");

            // Compare employees using overloaded != operator
            Console.WriteLine("\nComparing emp1 and emp2 using != operator:");
            if (emp1 != emp2)
                Console.WriteLine("Employees are NOT equal.");
            else
                Console.WriteLine("Employees are equal (same Id).");

            // Pause console so output is visible in Visual Studio
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}

