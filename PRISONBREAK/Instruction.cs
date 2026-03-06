using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRISONBREAK
{
    class Instruction
    {
        public static void ShowInstruction()
        {
            Console.WriteLine(@"
-------[=== INSTRUKCJA ===]-------
|Cel: ucieknij z bratem w 30dni  
|Zaufanie: Im większy poziom zaufania tym łatwiej będzie ci przekonywać ludzi i zdobywać nowych przyjaciół.
|Poziom podejrzenia: Większy poziom podejrzenia powoduje większy dozór strażników. Każdego dnia zwiększa się on (większy niż 10 -> game over)
|Każdego dnia będziesz miał możliwości akcji. Zbieraj pieniądze i przedmioty -> bez nich nie uciekniesz.
|PAMIĘTAJ jesteś w więzieniu, spodziewaj się niespodziewanego ;)
-------[=== POWODZENIA ===]-------
");
            Extras.PressEnter();
        }
    }
}
