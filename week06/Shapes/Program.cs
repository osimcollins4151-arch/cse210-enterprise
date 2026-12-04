class Program
{
    static void Main(string[] args)
    {
        List<Shape> shapes = new()
        {
            new Square("Green", 4),
            new Rectangle("Red", 5, 3),
            new Circle("Blue", 2),
            new Triangle("Yellow", 6, 4)
        };

        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"The {shape.GetColor()} shape has an area of {shape.GetArea():F2}.");
        }
    }
}
