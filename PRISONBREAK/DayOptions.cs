using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRISONBREAK
{
    class DayOptions
    {

        public class DailyOption
        {
            public string Key { get; set; }         
            public string Description { get; set; } 
            public Action Action { get; set; }     

            public DailyOption(string key, string description, Action action)
            {
                Key = key;
                Description = description;
                Action = action;
            }
        }
        private Action gymVisitCallback;

        public void RegisterGymVisitCallback(Action callback)
        {
            gymVisitCallback = callback;
        }
        public List<DailyOption> dailyOptions = new List<DailyOption>();
        YardManager yard = new YardManager();
        private Action? onVisitYard;

        public void RegisterYardVisitCallback(Action callback)
        {
            onVisitYard = callback;
        }



        public void SetupDailyOptions(int day, Player player, bool hasVisitedYard, bool hasUsedGym)
        {
     
            dailyOptions.Clear();
            if (!hasVisitedYard)
            {
                dailyOptions.Add(new DailyOption("1", "Wyjście na spacerniak", () =>
                {
                    yard.TriggerYardEvent(day, player, onVisitYard!);
                }));
            }


            dailyOptions.Add(new DailyOption("2", "Zagraj w karty", () =>
            {
                War war = new War();
                war.Play();
            }));
           
            dailyOptions.Add(new DailyOption("3", "Zobacz statystyki", () =>
            {
                player.ShowStats();
                Extras.PressEnter();
            }));
            dailyOptions.Add(new DailyOption("4", "Zobacz instrukcje", () =>
            {
                Instruction.ShowInstruction();
            }));
            dailyOptions.Add(new DailyOption("5", "Odwiedź sklep", () =>
            {
                Shop shop = new Shop();
                shop.EnterShop(player);
            }));
            dailyOptions.Add(new DailyOption("6", "Idź Spać", () =>
            {
                EndDay();
            }));
            dailyOptions.Add(new DailyOption("7", "Weź udział w walce", () =>
            {
                var fight = new FightClub();
                fight.StartFight(player);
            }));
            if (!hasUsedGym)
            {

                dailyOptions.Add(new DailyOption("8", "Idź na siłownię", () =>
            {
                var gym = new Gym();
                gym.VisitGym(player);
                gymVisitCallback?.Invoke();
            }));
            }
            if (day >= 25)
            {
                dailyOptions.Add(new DailyOption("1000", "Uciekaj", () =>
                {
                    var escape = new Escape();
                    escape.Start(player);
                }));
            }
            if (Player.Suspicion > 6)
            {
                dailyOptions.Add(new DailyOption("99", "Poświęć dzień by pomóc strażnikom", () =>
                {
                    Console.WriteLine("Strażnicy zaczynają ci ufać (-3 do poziomu podejrzenia)");

                    Player.Suspicion -= 3;
                    Extras.PressEnter();
                    EndDay();
                   
                }));
            }
         
            if (player.Inventory.Any(item => item.Name == "Klucze"))
            {
                dailyOptions.Add(new DailyOption("100", "WYGRAJ GRĘ AUTOMATYCZNIE", () =>
                {
                    Endings.WinKeys(player);

                }));
            }
        }

        public void EndDay()
        {

            Console.WriteLine("Kończysz dzień...");
            Game.endDay = true;
        }

        public void ShowDailyMenu()
        {
        
            foreach (var option in dailyOptions)
            {
                Console.WriteLine($"{option.Key}. {option.Description}");
            }

            Console.Write("\nTwój wybór: ");
            string input = Console.ReadLine().Trim().ToUpper();

            var selected = dailyOptions.FirstOrDefault(o => o.Key == input);
            if (selected != null)
            {

                selected.Action.Invoke(); 
                                          
                if (selected.Description.Contains("1"))
                {
                    dailyOptions.Remove(selected);
                }
            }
            else
            {
                Console.WriteLine("Nieprawidłowa opcja.");
            }
          
        }


    }
}
