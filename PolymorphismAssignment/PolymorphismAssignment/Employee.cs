using System;
using System.Collections.Generic;
using System.Text;

namespace PolymorphismAssignment
{
    // Define the Employee class that implements the IQuittable interface
    public class Employee : Person, IQuittable
    {
        // Property to store the employee's name
        public string Name { get; set; }

        // Constructor to initialize the employee's name
        public Employee(string name)
        {
            Name = name;
        }

        // Implementation of the Quit() method from IQuittable
        // This method will execute when Quit() is called on an Employee object
        public void Quit()
        {
            Console.WriteLine($"{Name} has decided to quit the job. Goodbye!");
        }
        public override void SayName()
        {
            throw new NotImplementedException();
        }
    }
}


