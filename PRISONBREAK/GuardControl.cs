using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRISONBREAK
{
    class GuardControl
    {
     
            private Random rnd = new Random();

            public bool CheckForInspection(Player player)
            {
                Console.Clear();
                Console.WriteLine("Rozpoczyna się poranny obchód strażników...");

              
                int suspicion = Player.Suspicion;
                int chance = Math.Min(80, suspicion * 10);  

                int roll = rnd.Next(1, 101);  
                Thread.Sleep(1000);

                if (roll <= chance)
                {
                    Console.WriteLine("Strażnik podejrzewa cię o coś...");
                    Thread.Sleep(1000);

                    Console.WriteLine("O twoim losie zadecyduje rzut monetą...");
                    Thread.Sleep(1000);

                    string coin = rnd.Next(2) == 0 ? "Reszka" : "Orzeł";
                    Console.WriteLine($"Wypadło: {coin}");

                    if (coin == "Reszka")
                    {
                        Console.WriteLine("Zostałeś zamknięty w izolatce! Ten dzień przepada.");
                        Thread.Sleep(1500);
                        return true; 
                    }
                    else
                    {
                        Console.WriteLine("Udało ci się uniknąć izolatki.");
                        Thread.Sleep(2000);
                        return false;
                    }
                }
                else
                {
                    Console.WriteLine("Dziś cisza. Żadnych kontroli.");
                    Thread.Sleep(2000);
                    return false;
                }
            }
        }

    
}
