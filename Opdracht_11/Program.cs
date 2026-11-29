namespace Opdracht_11;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        Thread.Sleep(500);
        Console.WriteLine("welcome to the art gallery");
        
        bool running = true;
        
        while (running)
        {
            Thread.Sleep(1000);
            Console.WriteLine("chose which art you want to be displayed \n1 = cake \n2 = bird\n3 = castle\n4 = exit");
            char choice = Console.ReadKey().KeyChar;
            
            switch (choice)
            {
                case '1':
                    Console.Clear();
                    Thread.Sleep(500);
                    Console.WriteLine("\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣠⣤⣞⠋⠉⠀⠀⠀⠀\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⡏⠀⠋⠘⡇⠀⠀⠀⠀⠀\n⠀⠀⠀⠀⠀⠀⠀⣠⡴⢿⡻⠦⠤⢞⣉⡷⢦⣀⠀⠀\n⠀⠀⠀⠀⢀⡴⠚⠁⠀⠀⣧⡤⠤⠾⠀⠀⣀⣈⣷⣦\n⠀⢀⡴⠞⣁⣀⣀⣠⡤⠤⠤⠶⠒⠛⠉⠉⠉⠀⠀⢸\n⡾⠛⠛⠉⠉⠉⠁⠀⠀⠀⠀⠀⢀⣠⣄⡀⣴⠖⠢⣼\n⡇⣠⣤⡀⢠⠴⠲⠤⠴⠋⢹⡆⡟⠀⣸⣇⣇⣤⡤⣼\n⡿⠁⠀⣇⣼⣀⣠⡤⠴⠶⠞⠧⠟⠉⠉⠉⠀⠀⠀⢸\n⡟⠛⠉⠉⠀⠀⠀⠀⠀⢀⣀⣠⣤⡤⠴⠖⠒⠚⠛⠉\n⣧⡤⠤⠴⠶⠒⠛⠉⠉⠉⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀");
                    break;
                case '2':
                    Console.Clear();
                    Thread.Sleep(500);
                    Console.WriteLine("\n              _.----._\r\n            ,'.::.--..:._\r\n           /::/_,-<o)::;_`-._\r\n          ::::::::`-';'`,--`-`\r\n          ;::;'|::::,','\r\n        ,'::/  ;:::/, :.\r\n       /,':/  /::;' \\ ':\\\r\n      :'.:: ,-''   . `.::\\\r\n      \\.:;':.    `    :: .:\r\n      (;' ;;;       .::' :|\r\n       \\,:;;      \\ `::.\\.\\\r\n       `);'        '::'  `:\r\n        \\.  `        `'  .:      _,'\r\n         `.: ..  -. ' :. :/  _.-' _.-\r\n           >;._.:._.;,-=_(.-'  __ `._\r\n         ,;'  _..-((((''  .,-''  `-._\r\n      _,'<.-''  _..``'.'`-'`.        `\r\n  _.-((((_..--''       \\ \\ `.`.\r\n-'  _.``'               \\      `");
                    break;
                case '3':
                    Console.Clear();
                    Thread.Sleep(500);
                    Console.WriteLine("\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣠⣾⣷⣄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣠⣾⣿⣿⣿⣿⣷⡄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀\n⠀⢰⣆⣰⣀⣶⣀⣶⠀⠀⠀⢀⣉⣉⣉⣉⣉⣉⡉⠀⠀⠀⣶⣀⣶⣀⣆⣰⡆⠀\n⠀⢸⣿⣿⣿⣿⣿⣿⠀⠀⠀⢸⣿⣿⠋⠙⣿⣿⡇⠀⠀⠀⣿⣿⣿⣿⣿⣿⡇⠀\n⠀⠘⢿⣿⣿⣿⣿⠟⠀⠀⠀⢸⣿⣿⣄⣠⣿⣿⡇⠀⠀⠀⠻⣿⣿⣿⣿⡿⠃⠀\n⠀⠀⢠⣤⣤⣤⣤⠀⠀⠀⠀⢸⣿⣿⣿⣿⣿⣿⡇⠀⠀⠀⠀⣤⣤⣤⣤⡄⠀⠀\n⠀⠀⢸⠘⣿⣿⣿⠀⠀⠀⠀⠸⠿⠿⠿⠿⠿⠿⠇⠀⠀⠀⠀⣿⣿⣿⠃⡇⠀⠀\n⠀⠀⢸⣴⣿⣿⣿⠀⠀⣶⢀⣆⢰⡆⢰⡆⢰⡆⣰⡀⣶⠀⠀⣿⣿⣿⣦⡇⠀⠀\n⠀⠀⢸⣿⣿⡟⢻⠀⣿⡟⠙⢿⣿⣿⠛⠛⣿⣿⡿⠋⢻⣿⠀⡟⢻⣿⣿⡇⠀⠀\n⠀⠀⢸⣿⣿⣇⣸⠀⣿⣇⣀⣸⣿⣿⣀⣀⣿⣿⣇⣀⣸⣿⠀⣇⣸⣿⣿⡇⠀⠀\n⠀⠀⢸⠙⣿⣿⣿⠀⣿⣿⣿⣿⣿⡿⠟⠻⢿⣿⣿⣿⣿⣿⠀⣿⣿⣿⠋⡇⠀⠀\n⠀⠀⢸⣠⣿⣿⣿⠀⣿⣿⣿⣿⣿⠀⠀⠀⠀⣿⣿⣿⣿⣿⠀⣿⣿⣿⣄⡇⠀⠀\n⠀⠀⢸⣿⣿⣿⣿⠀⣿⣿⣿⣿⣿⠀⠀⠀⠀⣿⣿⣿⣿⣿⠀⣿⣿⣿⣿⡇⠀⠀\n⠀⠀⠈⠉⠉⠉⠉⠀⠉⠉⠉⠉⠉⠀⠀⠀⠀⠉⠉⠉⠉⠉⠀⠉⠉⠉⠉⠁⠀⠀");
                    break;
                case '4':
                    Console.Clear();
                    Thread.Sleep(500);
                    Console.WriteLine("\nOk, see you soon!");
                    running = false;
                    break;
                default:
                    Console.Clear();
                    Console.WriteLine(choice);
                    Thread.Sleep(500);
                    Console.WriteLine("\nwrong choice, press 1, 2, 3, or 4");
                    break;
            }
        }
    }
}

// did you know C♯ and D♭ are the same note?