namespace Lap1._2
{
    public class Rectangle : Figure
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        // The area of a rectangle: width * height
        public override double Area()
        {
            return Width * Height;
        }
    }
}
