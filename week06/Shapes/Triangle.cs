class Triangle : Shape
{
    private readonly double _baseSide;
    private readonly double _height;

    public Triangle(string color, double baseSide, double height)
        : base(color)
    {
        _baseSide = baseSide;
        _height = height;
    }

    public override double GetArea()
    {
        return 0.5 * _baseSide * _height;
    }
}