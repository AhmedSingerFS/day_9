using System;

namespace ConsoleApp1
{
    internal partial class Program
    {
        class Helper
        {

            public static T Max<T>(T a, T b) where T : IComparable<T>
            {
                return a.CompareTo(b) > 0 ? a : b;
            }



            public static T[] ReverseArray<T>(T[] arr)
            {
                T[] reversed = new T[arr.Length];
                for (int i = 0; i < arr.Length; i++)
                {
                    reversed[i] = arr[arr.Length - 1 - i];
                }
                return reversed;
            }


        }

    }

    
}
