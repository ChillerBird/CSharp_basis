namespace Opdracht_17;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, User\ngive me a number and i will count for you");
        
        try
        {
            int user_choice = int.Parse(Console.ReadLine());
            Console.Clear();
            
            int[] user_array = new int[user_choice];
            
            for (int i = 0; i < user_choice; i++)
            {
                user_array[i] = i + 1;
                Console.WriteLine(user_array[i]);
            }
            
        }
        catch (FormatException)
        {
            Console.WriteLine("that is NOT a number.");
            
        }
        catch (OverflowException)
        {
            Console.WriteLine("you entered a number that's outside of range number.");
        }
    }
}