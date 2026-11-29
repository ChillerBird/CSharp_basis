namespace opdracht_6;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome");
        Console.WriteLine("What's your birth year cuh?");
        string born_year = Console.ReadLine();
        
        int age = DateTime.Now.Year - int.Parse(born_year);
        
        Console.WriteLine($"nahh twin ur like {age} years old uh u baby");
        
    }
}