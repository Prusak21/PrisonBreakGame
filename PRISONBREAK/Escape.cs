using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRISONBREAK
{
    class Escape
    {
        private Random random = new Random();

        public void Start(Player player)
        {
            Console.Clear();
            Console.WriteLine("Czas na ostateczną próbę ucieczki przez korytarze...");

          
            int itemBonus = player.Inventory.Count;          
            int friendBonus = player.Friends.Count * 2;    
            int helpScore = itemBonus + friendBonus;

    
            int stages = 10;
            if (helpScore > 12) stages = 7;
            else if (helpScore > 8) stages = 8;
            else if (helpScore > 4) stages = 9;

 
            double timeLimit = 2.1; 
            if (helpScore < 4) timeLimit = 2.9;
            else if (helpScore < 8) timeLimit = 2.4;

            Console.WriteLine($"\nEtapów: {stages}, Czas na reakcję: {timeLimit:0.0}s");
            Console.WriteLine("(Wciśnij Enter, by zacząć)");
            Console.ReadLine();

            for (int i = 1; i <= stages; i++)
            {
                Console.Clear();
                Console.WriteLine($"Etap {i}/{stages}: Nasłuchujesz kroków...");

                Thread.Sleep(random.Next(800, 1500));

                char requiredKey = (char)random.Next('A', 'Z' + 1);
                Console.WriteLine($"\n▶️ Naciśnij szybko klawisz: [{requiredKey}]");

                DateTime startTime = DateTime.Now;
                bool success = false;

                while ((DateTime.Now - startTime).TotalSeconds < timeLimit)
                {
                    if (Console.KeyAvailable)
                    {
                        var pressed = Console.ReadKey(true).KeyChar;
                        if (char.ToUpper(pressed) == requiredKey)
                        {
                            WriteColored("Udało się! Ruszasz dalej...\n", ConsoleColor.Green);
                            success = true;
                            break;
                        }
                        else
                        {
                            WriteColored("\nSpóźniłeś się lub pomyliłeś. Alarm został wszczęty!", ConsoleColor.Red);
                            Thread.Sleep(2000);
                            Endings.Death(player);
                            break;
                        }
                    }
                }

                if (!success)
                {
                    WriteColored("\nSpóźniłeś się lub pomyliłeś. Alarm został wszczęty!", ConsoleColor.Red);
                    Endings.Death(player);
                    return;
                }

                Thread.Sleep(1000);
            }

            Endings.WinEscape(player);
        }


        private void WriteColored(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }
    }
}
