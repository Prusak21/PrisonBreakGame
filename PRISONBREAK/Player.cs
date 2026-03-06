using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static PRISONBREAK.Shop;

namespace PRISONBREAK
{
    class Player
    {
        public static int Trust;
        public static int Suspicion;
        public static int Money;
        public int Strength;
        public List<Item> Inventory { get; set; } = new List<Item>();
        public List<string> Friends;
        public Player()
        {  
            Trust = 0;
            Suspicion = 0;
            Strength = 1;
            Money = 20;
            Friends = new List<string>();
            Friends.Add("Lincoln Borrows");
        }

        public void ShowStats()
        {
            Console.WriteLine("=== STATYSTYKI ===");
            Console.WriteLine($"Zaufanie: {Trust}");
            Console.WriteLine($"Poziom podejrzenia: {Suspicion}");
            Console.WriteLine($"Siła: {Strength}");
            Console.WriteLine($"Kasa: {Money}");
            Console.WriteLine("Ekwipunek: ");
            foreach (var item in Inventory)
            {
                Console.WriteLine(item.Name);
            }
            Console.WriteLine("Przyjaciele: ");
            foreach (var friend in Friends)
            {
                Console.WriteLine(friend);
            }
        }
    }
}
