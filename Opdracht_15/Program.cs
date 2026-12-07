namespace Opdracht_15;
class Program
{
    public static int Optellen(int number1, int number2)
    {
        return number1 + number2;
    }
    
    static void Main(string[] args)
    {
        Console.WriteLine("give me number 1:");
        int number1 = int.Parse(Console.ReadLine());
        Console.WriteLine("give me number 2:");
        int number2 = int.Parse(Console.ReadLine());
        
        Console.WriteLine("the answer is " + Optellen(number1, number2));
    }
}