using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRISONBREAK
{
    class Gym
    {
        private Random random = new Random();

        public void VisitGym(Player player)
        {
            Console.Clear();
            Console.WriteLine(@"
 .----------------.  .----------------.  .----------------. 
| .--------------. || .--------------. || .--------------. |
| |    ______    | || |  ____  ____  | || | ____    ____ | |
| |  .' ___  |   | || | |_  _||_  _| | || ||_   \  /   _|| |
| | / .'   \_|   | || |   \ \  / /   | || |  |   \/   |  | |
| | | |    ____  | || |    \ \/ /    | || |  | |\  /| |  | |
| | \ `.___]  _| | || |    _|  |_    | || | _| |_\/_| |_ | |
| |  `._____.'   | || |   |______|   | || ||_____||_____|| |
| |              | || |              | || |              | |
| '--------------' || '--------------' || '--------------' |
 '----------------'  '----------------'  '----------------'                             
");
            Console.WriteLine("Trenujesz mięśnie, pompujesz żelazo...");
            Thread.Sleep(1000);

            int gain = random.Next(1, 3); // +1 lub +2 siły
            player.Strength += gain;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n+{gain} do siły! Twoja aktualna siła to: {player.Strength}");
            Console.ResetColor();

            Console.WriteLine("\n(Wciśnij Enter, by wrócić)");
            Console.ReadLine();
        }
    }
}
