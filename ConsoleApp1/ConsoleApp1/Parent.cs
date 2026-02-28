using System;

namespace ConsoleApp1
{
    internal partial class Program
    {
        class Parent
        {
            public virtual double Salary
            {
                get { return 5000; }
            }
        }
        class Child : Parent
        {
            public sealed override double Salary
            {
                get { return 50000; }
            }

            public void DisplaySalary()
            {
                Console.WriteLine($"Salary = {Salary}");
            }
        }

    }

    
}
