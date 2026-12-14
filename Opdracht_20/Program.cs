namespace Opdracht_20;

using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        List<double> numbers = new List<double>();

        Console.WriteLine("Welcome to your C# wrapped!");

        Console.WriteLine("Give me a few numbers between 1 and 10 and type stop when you're done: ");
        
        while (true)
        {
            string input = Console.ReadLine();

            if (input == "stop")
            {
                break;
            }

            if (double.Parse(input) > 10 || double.Parse(input) < 1)
            {
                Console.WriteLine("The number is too large or too low, Give me numbers between 1 and 10");
            }
            if (double.Parse(input) >= 1 && double.Parse(input) <= 10)
            {
                double converted_input = double.Parse(input);
                numbers.Add(converted_input);
            }
        }

        Console.Clear();
        Console.WriteLine("Thank you, your C# wrapped is being processed...");
        Console.WriteLine("Loading...");
        Thread.Sleep(2000);
        Console.WriteLine("Loading finished! thank you for the patience :)");
        Thread.Sleep(500);
        
        Console.WriteLine("These are the numbers you typed:\n" +  string.Join(", ", numbers));
        Thread.Sleep(1000);
        
        double numbers_lowest =  numbers.Min();
        double numbers_highest = numbers.Max();

        Console.WriteLine($"This was the lowest number: {numbers_lowest}");
        Thread.Sleep(1000);
        Console.WriteLine($"This was the highest number: {numbers_highest}");
        Thread.Sleep(1000);

        var passing_numbers = numbers.Where(number => number >= 5.5);
        Console.WriteLine("These are the passing numbers (numbers higher than 5.5):\n" +   string.Join(", ", passing_numbers));
        Thread.Sleep(1000);


        Console.WriteLine("These are all your numbers from highest to lowest:");
        foreach (double number in numbers.OrderByDescending(n => n))
        {
            Thread.Sleep(300);
            Console.WriteLine(number);
        }

        Console.WriteLine("Wow, ur C# wrapped SUCKS");
    }
}