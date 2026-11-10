public abstract class Shape
{
    private string _color = "N/A";

    public Shape(){}
    public Shape(string color)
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

    public abstract float GetArea();

}