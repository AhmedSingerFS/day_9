using System;

namespace ConsoleApp1
{
    internal partial class Program
    {
        class Employee
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public double Salary { get; set; }

            public override string ToString()
            {
                return $"{Id}, {Name}, {Salary}";
            } 
            public override bool Equals(object obj)
            {
                if (obj is Employee other)
                {
                    return this.Id == other.Id &&
                           this.Name == other.Name &&
                           this.Salary == other.Salary;
                }
                return false;
            }

           
            public override int GetHashCode()
            {
                return HashCode.Combine(Id, Name, Salary);
            }
        }

        class Helper2<T>
        {
            
            
            public static int SearchArray(T[] arr, T value)
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    if (value.Equals(arr[i]))
                        return i;
                }
                return -1;
            }

            public static void ReplaceArray(T[] arr, T oldValue, T newValue)
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    if (arr[i].Equals(oldValue))
                    {
                        arr[i] = newValue;
                    }
                }
            }
        }

    }

    
}
