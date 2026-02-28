namespace ConsoleApp1
{
    internal partial class Program
    {
        struct Rectangle
        {
            public double Length { get; set; }
            public double Width { get; set; }

            public Rectangle(double length, double width)
            {
                Length = length;
                Width = width;
            }

            public override string ToString()
            {
                return $"Length = {Length}, Width = {Width}";
            }
        }
         
            
        
    }

    
}
