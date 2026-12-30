using PolymorphismAssignment;
using System;
using System.Collections.Generic;
using System.Text;

namespace PolymorphismAssignment
{
    // Define an interface named IQuittable
    // Interfaces specify a contract that implementing classes must follow
    interface IQuittable
    {
        // Method signature for Quit()
        // Any class implementing this interface must provide its own definition for Quit()
        void Quit();
    }
}


