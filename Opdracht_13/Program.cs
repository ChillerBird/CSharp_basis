namespace Opdracht_13;

class Program
{
    static void Main(string[] args)
    {
        {
            Console.WriteLine("Gimme 5 numbers plz");
        }
        
        int[] numbers = new int[5];
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.WriteLine("gimme number " + (i + 1) + " :");

            bool validNumber = false;

            while (!validNumber)
            {
                try
                {
                    numbers[i] = int.Parse(Console.ReadLine());
                    validNumber = true;
                }
                catch (FormatException)
                {
                    Console.WriteLine($"nah bro thats not a valid number\ngive me number{i + 1}");
                }
            }
        }

        Console.WriteLine("\nThese are the numbers:");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.WriteLine($"number {i+1}: {numbers[i]}");
        }
      
    }
}