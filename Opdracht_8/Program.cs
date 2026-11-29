namespace geluksword;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("hallo, raad het gelukswoord");
        string invoer = Console.ReadLine();
        invoer = invoer.ToUpper();

        if (invoer == "LUCKY")
        {
            Console.WriteLine("Nice, LUCKY is het woord!");
        }
        else
        {
            Console.WriteLine("Fout, dat is niet het woord!");
        }
        
    }
}