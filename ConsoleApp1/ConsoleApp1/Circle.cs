using System;

namespace ConsoleApp1
{
    internal partial class Program
    {
        struct Circle
        {
            public double Radius { get; set; }
            public string Color { get; set; }

            public Circle(double radius, string color)
            {
                Radius = radius;
                Color = color;
            }
            public override string ToString() => $"Radius: {Radius}, Color: {Color}";
        }


        class CircleClass
        {
            public double Radius { get; set; }
            public string Color { get; set; }

            public CircleClass(double radius, string color)
            {
                Radius = radius;
                Color = color;
            }

            public override string ToString() => $"Radius: {Radius}, Color: {Color}";

            public override bool Equals(object obj)
            {
                if (obj is CircleClass other)
                    return this.Radius == other.Radius && this.Color == other.Color;
                return false;
            }

            public override int GetHashCode() => HashCode.Combine(Radius, Color);
        }
    }

    
}
