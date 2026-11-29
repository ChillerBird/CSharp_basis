using System.ComponentModel.Design;

namespace geluksgetal;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Yo bro raad mijn geluksgetal");
        char guess = Console.ReadKey().KeyChar;

        if (guess == '5')
        {
            Console.WriteLine();
            Console.WriteLine("hell yea bro dat is m'n geluksgetal!");
        }
        else if (guess != '5')
                
        {
            Console.WriteLine();
            Console.WriteLine("nah bro dat is NIET m'n geluksgetal!");
        }
        
    }
}