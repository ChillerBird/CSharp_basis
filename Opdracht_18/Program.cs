namespace Opdracht_18;

using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Klant> klanten = Klant.Initialiseer();
        
        foreach (Klant k in klanten){
            Console.WriteLine(k);
        }
    }
    
} 


