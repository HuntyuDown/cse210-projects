using System;
using System.Security.Cryptography;

class Program
{
    static void Main(string[] args)
    {
        // Square squ = new Square("red",5f);
        // Console.WriteLine(squ.GetArea());
        // Console.WriteLine(squ.GetColor());

        // Square squ1 = new Square(6f);
        // Console.WriteLine(squ1.GetArea());
        // squ1.SetColor("Blue");
        // Console.WriteLine(squ1.GetColor());

        // Rectangle rec = new Rectangle("red",5f,6f);
        // Console.WriteLine(rec.GetArea());
        // Console.WriteLine(rec.GetColor());

        // Circle cer = new Circle("Green",1f);
        // Console.WriteLine(cer.GetArea());
        // Console.WriteLine(cer.GetColor());

        List<Shape> shapes = new List<Shape>();
        shapes.Add(new Square("red", 2));
        shapes.Add(new Rectangle("blue", 2 , 6));
        shapes.Add(new Circle("Green", 10f));

        foreach(Shape poly in shapes)
        {
            Console.WriteLine(poly.GetColor());
            Console.WriteLine(poly.GetArea());

        }
    }
}