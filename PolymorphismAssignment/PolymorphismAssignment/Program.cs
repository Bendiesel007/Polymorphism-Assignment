using PolymorphismAssignment;
using System;

// Main program class
class Program
{
    static void Main(string[] args)
    {
        // Create an Employee object
        Employee emp = new Employee("Bill Duke");

        // Demonstrate polymorphism:
        // Assign the Employee object to a variable of type IQuittable
        // This works because Employee implements IQuittable
        IQuittable quittableEmp = emp;

        // Call the Quit() method using the interface reference
        // The Employee's implementation of Quit() will be executed
        quittableEmp.Quit();

        // Pause the console so the user can see the output before the program ends
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}

