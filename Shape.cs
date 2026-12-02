using System;
using System.Globalization;

public abstract class Shape : IComparable<Shape>
{
    public string Name;

    protected Shape(string shapeName)
    {
        Name = shapeName;
    }

    public abstract double Area();

    public void Print()
    {
        string area = Area().ToString("F2", CultureInfo.InvariantCulture);
        Console.WriteLine($"{Name}: {area}");
    }

    public int CompareTo(Shape? other)
    {
        if (other is null)
        {
            return 1;
        }

        return Area().CompareTo(other.Area());
    }
}