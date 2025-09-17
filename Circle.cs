namespace Lap1._2
{
    public class Circle : Figure
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        // The area of a circle: ? * r^2
        public override double Area()
        {
            return Math.PI * Radius * Radius;
        }
    }
}
