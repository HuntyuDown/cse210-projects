public class Circle : Shape
{

    private float _side = 1f;


    public Circle() : base() { }
    public Circle(float side) : base()
    {
        _side = side;
    }
    public Circle(string color, float side) : base(color) 
    { 
        _side = side;
    } 

    public override float GetArea()
    {
        float area = _side * _side * 3.14f;
        return area;
    }

    public void SetSide(float side)
    {
        _side = side;
    }

}