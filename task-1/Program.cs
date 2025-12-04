using Task_1;

class Program
{
    static void Main(string[] args)
    {
        Rectangel rect = new Rectangel
        {
            Length = 10,
            Breadth = 5
        };

        Console.WriteLine(rect.ShowDetails());
        Console.WriteLine("Area: " + rect.GetArea());
        Console.WriteLine("Perimeter: " + rect.GetPerimeter());
    }
}