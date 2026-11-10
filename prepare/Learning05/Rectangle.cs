public class Rectangle : Shape
{

    private float _side1 = 1f;
    private float _side2 = 1f;


    public Rectangle() : base() { }
    public Rectangle(float side1, float side2) : base()
    {
        _side1 = side1;
        _side2 = side2;
    }
    public Rectangle(string color, float side1, float side2) : base(color) 
    { 
        _side1 = side1;
        _side2 = side2;

    } 

    public override float GetArea()
    {
        float area = _side1 * _side2;
        return area;
    }

    public void SetSide(float side1, float side2)
    {
        _side1 = side1;
        _side2 = side2;
    }

}