namespace Opdracht_5;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Voer de breedte in:");
        double breedte = double.Parse(Console.ReadLine());

        Console.WriteLine("Voer de hoogte in:");
        double hoogte = double.Parse(Console.ReadLine());

        double oppervlakte = breedte * hoogte;

        Console.WriteLine($"De oppervlakte is: {oppervlakte:F2}");
    }
}