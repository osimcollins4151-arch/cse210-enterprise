abstract class Shape
{
    private string _color;

    protected Shape(string color)
    {
        _color = color;
    }

    public string GetColor()
    {
        return _color;
    }

    public void SetColor(string color)
    {
        _color = color;
    }

    public virtual double GetArea()
    {
        throw new NotSupportedException("A derived shape must provide its area calculation.");
    }
}
