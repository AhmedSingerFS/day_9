using System;

namespace ConsoleApp1
{
    internal partial class Program
    {
        class HelperMax
    {
        public static T MaxElement<T>(T[] arr) where T : IComparable<T>
        {
            if (arr.Length == 0) throw new ArgumentException("Array is empty");
            T max = arr[0];
            foreach (T item in arr)
            {
                if (item.CompareTo(max) > 0)
                    max = item;
            }
            return max;
        }
    }


}
}

    

