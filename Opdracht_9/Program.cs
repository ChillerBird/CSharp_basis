namespace drankmaten;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Greetings, welcome to my bar.");
        Thread.Sleep(1000);
        Console.WriteLine("you want a beer don't you?");
        Thread.Sleep(500);
        Console.WriteLine("what size do you want?");
        Console.WriteLine("1 = small");
        Console.WriteLine("2 = medium");
        Console.WriteLine("3 = large");
        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1:
                Console.WriteLine("A small beer costs € 2,00");
                break;
            case 2:
                Console.WriteLine("A medium beer costs € 2,50");
                break;
            case 3:
                Console.WriteLine("A large beer costs € 3,00");
                break;
        }

    }
}