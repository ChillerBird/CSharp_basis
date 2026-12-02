namespace Opdracht_3;

class Program
{
    static void Main(string[] args)
    {
        string invoer = "42";
        int getal = int.Parse(invoer);
        int resultaat = getal * 2;
        Console.WriteLine("Het dubbele is: " + resultaat);
        Console.ReadLine();
        
        // de output is 84 omdat "42" (die veranderd is naar int) x 2 is 84 
    }
}