namespace Opdracht_12;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello");
        Console.WriteLine("What are your favorite shows? (type the first name and press enter to start typing the next one)");
        string name1 = Console.ReadLine();
        string name2 = Console.ReadLine();
        string name3 = Console.ReadLine();
        string name4 = Console.ReadLine();
        string name5 = Console.ReadLine();
        
        string[] names = { name1, name2, name3, name4, name5 };

        Console.Clear();
        Thread.Sleep(1000);
        Console.WriteLine("Your favorite shows are:");
        foreach (string name in names)
        {
            Console.WriteLine("-" + name);
        }
        Console.WriteLine("?");
        Console.WriteLine("y/n");
        
        char userChoice = Console.ReadKey().KeyChar;
        if (userChoice == 'y' || userChoice == 'Y')
        {
            Thread.Sleep(500);
            Console.Clear();
            Console.WriteLine("\nreally? those shows SUCK!");
            Console.WriteLine("\nI'd rather watch paint dry!");
        }
        else if (userChoice == 'n' || userChoice == 'N')
        {
            Thread.Sleep(500);
            Console.Clear();
            Console.WriteLine("they better not be, those shows SUCK!");
        }


    }
}