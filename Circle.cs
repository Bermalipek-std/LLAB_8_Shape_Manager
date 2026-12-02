
public class Circle : Shape
{
    public double R;

    public Circle(double radius) : base("Circle")
    {
        R = radius;
    }

    public override double Area()
    {
        return Math.PI * R * R;
    }
}