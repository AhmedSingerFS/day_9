namespace ConsoleApp1
{
    internal partial class Program
    {
        class Utility
        {
            public static double CalcPerimeter(double length, double width)
            {
                return 2 * (length + width);
            }




            public static double CelsiusToFahrenheit(double celsius)
            {
                return (celsius * 9 / 5) + 32;
            }
            public static double FahrenheitToCelsius(double fahrenheit)
            {
                return (fahrenheit - 32) * 5 / 9;
            }

            public static void Swap(ref Rectangle r1, ref Rectangle r2)
            {
                Rectangle temp = r1;
                r1 = r2;
                r2 = temp;
            }
        }

    }

    
}
