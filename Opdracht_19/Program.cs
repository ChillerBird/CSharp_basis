namespace Opdracht_19;

using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        List<Klant> klanten = Klant.Initialiseer();
        
        var gesorteerd = klanten.OrderBy(k => k.naam);
        
        Console.WriteLine("Dit zijn de klanten gesorteerd op naam:");
        foreach (Klant klant in gesorteerd)
        {
            Console.WriteLine(klant.naam);
        }

        Console.WriteLine("\nDit zijn alle klanten met telefoonnummers die begginen met 0612345");
        var telefoon_gesorteerd = klanten.Where(k => k.telefoonnummer.StartsWith("0612345"));
        foreach (Klant k in telefoon_gesorteerd)
        {
            Console.WriteLine($"{k.naam} : {k.telefoonnummer}");
        }

        int Totaal_klanten = klanten.Count();
        Console.WriteLine($"\nTotaal aantal klanten = {Totaal_klanten}");

        Klant eerste_klant = gesorteerd.First();
        Console.WriteLine("De eerste klant op ABC volgorde is " + eerste_klant.naam);
    }
    
}