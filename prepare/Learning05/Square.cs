public class Square : Shape
{

    private float _side = 1f;


    public Square() : base() { }
    public Square(float side) : base()
    {
        _side = side;
    }
    public Square(string color, float side) : base(color) 
    { 
        _side = side;
    } 

    public override float GetArea()
    {
        float area = _side * _side;
        return area;
    }

    public void SetSide(float side)
    {
        _side = side;
    }

}