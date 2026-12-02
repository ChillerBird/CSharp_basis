namespace Opdracht_14;

class Program
{
    static void Main(string[] args)
    {
        int[,] tabel = { { 10, 20 }, { 30, 40 }, { 50, 60 } };
        Console.WriteLine(tabel[2, 1]);
        Console.WriteLine(tabel[0, 0] + tabel[1, 1]);
        // output is 60, 50 
    }
}