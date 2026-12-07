using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Individual shape tests
        Square testSquare = new Square("Red", 4);
        Console.WriteLine($"Test Square -> Color: {testSquare.GetColor()}, Area: {testSquare.GetArea()}");

        Rectangle testRectangle = new Rectangle("Blue", 5, 3);
        Console.WriteLine($"Test Rectangle -> Color: {testRectangle.GetColor()}, Area: {testRectangle.GetArea()}");

        Circle testCircle = new Circle("Yellow", 2.5);
        Console.WriteLine($"Test Circle -> Color: {testCircle.GetColor()}, Area: {testCircle.GetArea():F2}");

        Console.WriteLine("\n--- List of Shapes ---");

        // Build List<Shape>
        List<Shape> shapes = new List<Shape>
        {
            new Square("Green", 6),
            new Rectangle("Purple", 8, 4),
            new Circle("Orange", 3)
        };

        // Iterate and display color and area
        foreach (Shape shape in shapes)
        {
            string color = shape.GetColor();
            double area = shape.GetArea();
            Console.WriteLine($"Color: {color} | Area: {area:F2}");
        }
    }
}