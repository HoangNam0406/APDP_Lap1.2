namespace Lap1._2
{
    public class Triangle : Figure
    {
        public double Base { get; set; }
        public double Height { get; set; }

        public Triangle(double @base, double height)
        {
            Base = @base;
            Height = height;
        }

        // The area of a triangle: (base * height) / 2
        public override double Area()
        {
            return (Base * Height) / 2;
        }
    }
}
