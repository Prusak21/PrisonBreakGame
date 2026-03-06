using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRISONBREAK
{
    class Endings
    {
       
 
        public static void Death(Player player)
        {
            Console.Clear();
            Console.WriteLine(@"
|=======PRZEGRAŁEŚ=======|
|========ZGINĄŁEŚ=======|
");
           
            player.ShowStats();
            Console.WriteLine("Dziękujemy za grę!");
            Console.WriteLine("Naciśnij Enter, aby wyjść...");
            Console.ReadLine();
            Environment.Exit(0);

        }
        public static void WinKeys(Player player)
        {
            Console.Clear();
            Console.WriteLine(@"
|===========WYGRAŁEŚ===========|
|===OCHRONIARZ CIĘ WYPUŚCIŁ====|
");
           
            player.ShowStats();
            Console.WriteLine("Dziękujemy za grę!");
            Console.WriteLine("Naciśnij Enter, aby wyjść...");
            Console.ReadLine();
            Environment.Exit(0);
        }
        public static void WinEscape(Player player)
        {
            Console.Clear();
            Console.WriteLine(@"
|===========WYGRAŁEŚ===========|
");
            
            player.ShowStats();
            Console.WriteLine("Dziękujemy za grę!");
            Console.WriteLine("Naciśnij Enter, aby wyjść...");
            Console.ReadLine();
            Environment.Exit(0);
        }
        public static void TimePassed(Player player)
        {
            Console.Clear();
            Console.WriteLine(@"
|=======PRZEGRAŁEŚ=======|
|=====MINELO 30 DNI======|
");
            player.ShowStats();
            Console.WriteLine("Dziękujemy za grę!");
            Console.WriteLine("Naciśnij Enter, aby wyjść...");
            Console.ReadLine();
            Environment.Exit(0);

        }
    }
}
