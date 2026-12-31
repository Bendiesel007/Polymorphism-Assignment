using System;
using System.Collections.Generic;
using System.Text;

namespace PolymorphismAssignment
{
    // Abstract class definition
    // An abstract class cannot be instantiated directly.
    // It can contain abstract methods (without implementation) and regular methods.
    public abstract class Person
    {
        // Auto-implemented properties for first name and last name
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // Abstract method declaration
        // This method must be implemented by any non-abstract derived class.
        public abstract void SayName();
    }
}
