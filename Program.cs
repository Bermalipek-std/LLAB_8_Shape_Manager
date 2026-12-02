using System;

Shape[] shapes =
{
    new Rect(3, 4),
    new Circle(1),
    new Rect(2, 2)
};

foreach (Shape shape in shapes)
{
    shape.Print();
}

foreach (Shape shape in shapes)
{
    if (shape is IResizable resizable)
    {
        resizable.Scale(2);
    }
}

Console.WriteLine("*************************************************************\n\nAfter scaling:");

foreach (Shape shape in shapes)
{
    shape.Print();
}

Array.Sort(shapes);

Console.WriteLine("*************************************************************\n\nSorted by area:");

foreach (Shape shape in shapes)
{
    shape.Print();
}