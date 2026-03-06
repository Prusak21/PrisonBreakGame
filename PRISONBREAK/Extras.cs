using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRISONBREAK
{
    class Extras
    {
        public static void WriteLineSlow(string text, int delay = 30)
        {
            foreach (char c in text)
            {
                Console.Write(c);
                Thread.Sleep(delay);
                Console.Beep(800, 10);
            }
            Console.WriteLine();
        }
        public static void PressEnter()
        {
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("Naciśnij Enter, aby kontynuować...");
            Console.ResetColor();
            Console.ReadLine();
            Console.Clear();
        }
        public static bool CheckForExit()
        {
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("Naciśnij dowolny klawisz, aby kontynuować... (lub 'P' aby wyjść)");
            Console.ResetColor();
            var key = Console.ReadKey(true); 

            if (key.Key == ConsoleKey.P)
            {
                Console.WriteLine("Wychodzisz z tej aktywności...");
                return true;
            }

            return false;
        }
    }
}
