using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRISONBREAK
{
    class FightClub
    {
        private Random random = new Random();

        public void StartFight(Player player)
        {
            Console.Clear();
            WriteColored(@"
/\  ___\ /\ \   /\  ___\   /\ \_\ \   /\__  _\ /\  ___\   /\ \       /\ \/\ \   /\  == \   
\ \  __\ \ \ \  \ \ \__ \  \ \  __ \  \/_/\ \/ \ \ \____  \ \ \____  \ \ \_\ \  \ \  __<   
 \ \_\    \ \_\  \ \_____\  \ \_\ \_\    \ \_\  \ \_____\  \ \_____\  \ \_____\  \ \_____\ 
  \/_/     \/_/   \/_____/   \/_/\/_/     \/_/   \/_____/   \/_____/   \/_____/   \/_____/ 
                                                                                           
", ConsoleColor.Red);
            WriteColored("ROZPOCZĘCIE WALKI",ConsoleColor.Red);
            Console.WriteLine("Zasady: Wygraj, a dostaniesz kasę. Przegrasz – tracisz cały ekwipunek.\n(Wciśnij Enter, by zacząć)");
            Console.ReadLine();

            int playerHp = 50 + (player.Strength * 2);
            int enemyHp = random.Next(35, 100);
            string enemyName = GetRandomEnemyName();

            Console.WriteLine($"Twój przeciwnik: {enemyName} (HP: {enemyHp})");
            Thread.Sleep(1000);
            while (playerHp > 0 && enemyHp > 0)
            {
                Console.Clear();
                Console.WriteLine($"Walka z {enemyName}");
                Console.WriteLine($"Twoje HP: {playerHp} | HP przeciwnika: {enemyHp}");
                Console.WriteLine("1. Atak\n2. Unik (zmniejsza obrażenia)");

                string input = Console.ReadLine();
                int playerDamage = (input == "1") ? random.Next(8, 16) + (player.Strength * 1) : random.Next(3, 8) + player.Strength;
                int enemyDamage = (input == "2") ? random.Next(4, 10) : random.Next(7, 14);

                enemyHp -= playerDamage;
                playerHp -= enemyDamage;

                WriteColored($"Zadajesz {playerDamage} obrażeń!", ConsoleColor.Green);
                WriteColored($"{enemyName} zadaje ci {enemyDamage} obrażeń!", ConsoleColor.Red);

                Thread.Sleep(1000);
            }

            Console.Clear();

            if (playerHp > enemyHp && enemyHp <= 0)
            {
                int reward = random.Next(40, 100);
                Player.Money += reward;
                WriteColored($"WYGRAŁEŚ! Zdobywasz {reward}$!", ConsoleColor.Green);
            }
            else
            {
                WriteColored("Przegrałeś... tracisz cały ekwipunek!", ConsoleColor.Red);
                player.Inventory.Clear();
            }

            Console.WriteLine("\n(Wciśnij Enter, by wrócić)");
            Console.ReadLine();
        }

        private string GetRandomEnemyName()
        {
            string[] names = { "Butcher Bill", "Pazur", "Koleś z Trójki", "Zły Władek", "Goryl", "Sztywny Kamil" };
            return names[random.Next(names.Length)];
        }

        private void WriteColored(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }
    }
}
