using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace PRISONBREAK
{
    class Game
    {
        private bool hasVisitedYard = false;
        private bool hasUsedGym = false;
        DayOptions opcje = new DayOptions();
        GuardControl guardControl = new GuardControl();
        public static bool endDay;
        public void Start()
        {
            Console.WriteLine(@"
 _______           _                          ______                         __       
|_   __ \         (_)                        |_   _ \                       [  |  _   
  | |__) |_ .--.  __   .--.   .--.   _ .--.    | |_) | _ .--.  .---.  ,--.   | | / ]  
  |  ___/[ `/'`\][  | ( (`\]/ .'`\ \[ `.-. |   |  __'.[ `/'`\]/ /__\\`'_\ :  | '' <   
 _| |_    | |     | |  `'.'.| \__. | | | | |  _| |__) || |    | \__.,// | |, | |`\ \  
|_____|  [___]   [___][\__) )'.__.' [___||__]|_______/[___]    '.__.'\'-;__/[__|  \_]
");

            Console.WriteLine("Witaj graczu. Czeka na ciebie niezapomniana przygoda w której wcielisz się w postać Micheala Scofielda. Wczuj się " +
                "w historię, zbieraj przyjaciół i przedmioty, buduj zaufanie i co najważniejsze NIE DAJ SIĘ ZŁAPAĆ.");
            Extras.PressEnter();
            Extras.WriteLineSlow($"Witaj Michealu. Twój brat został niesłusznie skazany na karę śmierci i trafił do " +
                $"więzienia w Fox River. Celowo dajesz się tutaj wsadzić by go stąd wydostać. Masz na to tylko 30dni inaczej Lincoln " +
                $"zostanie stracony.");
            Extras.PressEnter();


        }

        public void RunDays(Player player)
        {
            int totalDays = 30;


            for (int day = 1; day <= totalDays; day++)
            {
                bool hasVisitedYard = false;
                bool hasUsedGym = false; 
                endDay = false;

                if (guardControl.CheckForInspection(player))
                {
                    continue;
                }
                if (day >= 31)
                {
                    Endings.TimePassed(player);
                }
                opcje.RegisterYardVisitCallback(() => hasVisitedYard = true);
                opcje.RegisterGymVisitCallback(() => hasUsedGym = true);
                while (!endDay)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Extras.WriteLineSlow($"--- DZIEŃ {day} ---\n", 40);
                    Console.ResetColor();
                    Console.WriteLine("Co dzisiaj robisz?");
                    opcje.SetupDailyOptions(day, player, hasVisitedYard, hasUsedGym); 
                    opcje.ShowDailyMenu();
                }

                Player.Suspicion++;
            }



        }
    }
}
