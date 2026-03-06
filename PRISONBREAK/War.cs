using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRISONBREAK
{
    class War
    {
        public void Play()
        {
            Random rnd = new Random();
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(@"
.------..------..------..------..------..------.
|C.--. ||A.--. ||S.--. ||I.--. ||N.--. ||O.--. |
| :/\: || (\/) || :/\: || (\/) || :(): || :/\: |
| :\/: || :\/: || :\/: || :\/: || ()() || :\/: |
| '--'C|| '--'A|| '--'S|| '--'I|| '--'N|| '--'O|
`------'`------'`------'`------'`------'`------'
");
            Console.ResetColor();
            Console.WriteLine("[T-Bag] Witaj Michealu chcesz zagrać w wojnę na jedno rozdanie? (Wyższa karta wygrywa a joker sprawia że przegrywasz)");
            bool wanna = Extras.CheckForExit();
            while (wanna == false)
            {
                int playerCard = rnd.Next(1, 16);
                int rivalCard = rnd.Next(1, 16);
                Console.WriteLine($"Ile kasy chcesz obstawić? Twój budżet to: {Player.Money}");
                int betAmount;
                bool parsed = int.TryParse(Console.ReadLine(), out betAmount);

                if (!parsed || betAmount < 0)
                {
                    Console.WriteLine("Nieprawidłowa kwota.");
                    continue;
                }

                if (betAmount > Player.Money && betAmount != 0)
                {
                    Console.WriteLine("Nie masz tyle pieniędzy by zagrać.");
                }
                else if (betAmount <= Player.Money)
                {
                    Extras.WriteLineSlow($"Twoja karta to: {GetCardName(playerCard)}", 30);
                    Thread.Sleep(300);
                    Extras.WriteLineSlow($"Karta przeciwnika to: {GetCardName(rivalCard)}", 30);

                    if ((playerCard > rivalCard && playerCard != 15) || rivalCard == 15)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"WYGRAŁEŚ {betAmount}!");
                        Console.ResetColor();
                        Player.Money += betAmount;
                    }
                    else if ((playerCard < rivalCard && rivalCard != 15) || playerCard == 15)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"PRZEGRAŁEŚ {betAmount}.");
                        Console.ResetColor();
                        Player.Money -= betAmount;
                    }
                    else
                    {
                        Console.WriteLine("REMIS.");
                    }
                }

                if (Player.Money <= 0)
                {
                    Console.WriteLine("Nie masz już pieniędzy. Koniec gry.");
                    wanna = true;
                }

                Console.Write("\nZagrać jeszcze raz? (T/N): ");
                string again = Console.ReadLine().Trim().ToUpper();
                if (again != "T")
                {
                    wanna = true;
                }
              
      
            }
            Console.WriteLine("Wychodzisz z gry w karty. Wracasz do codziennych aktywności...");
            Thread.Sleep(1000);
        }

        public static string GetCardName(int number)
        {
            return number switch
            {
                >= 1 and <= 10 => number.ToString(),
                11 => "J",
                12 => "Q",
                13 => "K",
                14 => "A",
                15 => "Joker",
            };
        }
    }
}
