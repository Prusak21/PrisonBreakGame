using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace PRISONBREAK
{
    class Shop
    {
        public class Item
        {
            public string Name { get; set; }
            public int Price { get; set; }

            public Item(string name, int price)
            {
                Name = name;
                Price = price;
            }
        }
        private List<Item> items = new List<Item>();

        public Shop()
        {
            items.Add(new Item("Scyzoryk", 50));
            items.Add(new Item("Mapa kanałów", 70));
            items.Add(new Item("Łom", 100));
            items.Add(new Item("Karty", 200));
            items.Add(new Item("Karta kredytowa", 500));
            items.Add(new Item("Telefon", 1000));
            items.Add(new Item("Klucze", 5000));
        }

        public void EnterShop(Player player)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("[podejrzany typek] Siema, co chcesz kupić?\n");
                Console.WriteLine($"Twój budżet: {Player.Money} zł\n");

                for (int i = 0; i < items.Count; i++)
                {
                    if (!player.Inventory.Contains(items[i]))
                    {
                        Console.WriteLine($"{i + 1}. {items[i].Name} - {items[i].Price} zł");
                    }
                }

                Console.WriteLine("0. Wyjdź ze sklepu");
                Console.Write("\nWybierz numer przedmiotu do zakupu: ");
                string input = Console.ReadLine();

                if (input == "0") break;

                if (int.TryParse(input, out int choice) && choice >= 1 && choice <= items.Count)
                {
                    Item selected = items[choice - 1];

                    if (Player.Money >= selected.Price && !player.Inventory.Contains(selected))
                    {
                        Player.Money -= selected.Price;
                        player.Inventory.Add(selected);
                        Console.WriteLine($"\nKupiłeś: {selected.Name}");
                    }
                    else
                    {
                        Console.WriteLine("\nNie masz wystarczająco pieniędzy!");
                    }
                }
                else
                {
                    Console.WriteLine("Nieprawidłowy wybór.");
                }

                Console.WriteLine("\nWciśnij Enter by kontynuować...");
                Console.ReadLine();
            }
        }
    }
}
