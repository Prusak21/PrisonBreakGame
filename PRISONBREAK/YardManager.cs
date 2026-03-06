using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static PRISONBREAK.DayOptions;
using static PRISONBREAK.Shop;

namespace PRISONBREAK
{
    class YardManager
    {
        private Dictionary<int, YardEvent> events = new Dictionary<int, YardEvent>();
        private Random random = new Random();
        private List<Item> items = new List<Item>();
        public YardManager()
        {
            SetupEvents();
        }
        public static void WriteColored(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }
        private void SetupEvents()
        {
            events[1] = new YardEvent("Spotykasz starego więźnia, który proponuje ci papierosa.", (Player) =>
            {
                WriteColored("Przyjmujesz papierosa. Nawiązujesz kontakt. (+1 trust)", ConsoleColor.Green);
                Player.Trust += 1;
            });

            events[2] = new YardEvent("Zauważasz szarpaninę między dwoma więźniami.", (Player) =>
            {
                WriteColored("Ignorujesz zamieszanie. (+1 suspicion) (strażnik cię obserwuje).", ConsoleColor.Green);
                Player.Suspicion += 1;
            });

            events[3] = new YardEvent("Strażnik woła cię na bok...", (Player) =>
            {
                WriteColored("Rozmawiacie o twoim zachowaniu. Nic się nie dzieje, ale czujesz się niepewnie.", ConsoleColor.Green);
            });
            if(Player.Trust >= 0)
            {
                events[4] = new YardEvent("Podchodzi do ciebie dziwnie wyglądający czarnoskóry mężczyzna", (Player) =>
                {
                    Console.WriteLine("Cześć Micheal, znam twojego brata i jest spoko ziomkiem. Mów mi Benjamin Franklin. Gdybyś czegoś potrzebował to zagadaj ;)");
                    Player.Friends.Add("Benjamin Franklin");
                });
            }
            events[5] = new YardEvent("Grupa więźniów zaprasza cię do ćwiczeń fizycznych.", (Player) =>
            {
                Console.WriteLine("1. Dołącz\n2. Odmów");
                Console.Write("Wybór: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.WriteLine("Zyskujesz trochę respektu. (+1 trust)");
                    Player.Trust += 1;
                }
                else
                {
                    Console.WriteLine("Zaczynają cię podejrzewać o coś. (+1 suspicion)");
                    Player.Suspicion += 1;
                }
            });
            events[6] = new YardEvent("Na ziemi zauważasz małą paczkę zawiniętą w gazetę.", (Player) =>
            {
                Console.WriteLine("1. Podnieść i sprawdzić\n2. Zostawić");
                Console.Write("Wybór: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Random rnd = new Random();
                    if (rnd.Next(2) == 0)
                    {
                        Console.WriteLine("W paczce znajdujesz 50$.");
                        Player.Money += 50;
                    }
                    else
                    {
                        Console.WriteLine("W paczce była zakazana substancja. Strażnik to zauważył.(+2 suspicion)");
                        Player.Suspicion += 2;
                    }
                }
                else
                {
                    Console.WriteLine("Ignorujesz paczkę.");
                }
            });
            events[7] = new YardEvent("Nowy więzień zagaduje cię o plan ucieczki.", (Player) =>
            {
                Console.WriteLine("1. Powiedzieć, że nic nie wiesz\n2. Skłamać i mówić, że coś planujesz\n3. Uciec od rozmowy");
                Console.Write("Wybór: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.WriteLine("Uśmiecha się i odchodzi. Neutralny wynik.");
                }
                else if (choice == "2")
                {
                    Console.WriteLine("Ufasz mu za bardzo. On donosi strażnikowi. (+3 suspicion)");
                    Player.Suspicion += 3;
                }
                else
                {
                    Console.WriteLine("Zachowałeś się dziwnie. (+1 suspicion)");
                    Player.Suspicion += 1;
                }
            });
            events[8] = new YardEvent("Więzień rzuca ci jabłko z uśmiechem. Co robisz?", (Player) =>
            {
                Console.WriteLine("1. Przyjmujesz\n2. Ignorujesz\n3. Oskarżasz o próbę podtrucia");
                string choice = Console.ReadLine();
                if (choice == "1")
                {
                    WriteColored("Zyskujesz zaufanie. (+1 Trust)", ConsoleColor.Green);
                    Player.Trust += 1;
                }
                else if (choice == "3")
                {
                    WriteColored("Robisz scenę, strażnik podnosi alert. (+2 Suspicion)", ConsoleColor.Red);
                    Player.Suspicion += 2;
                }
            });

            events[9] = new YardEvent("Znalazłeś papierosa na ziemi.", (Player) =>
            {
                Console.WriteLine("1. Schowaj\n2. Oddaj strażnikowi");
                string choice = Console.ReadLine();
                if (choice == "1")
                {
                    WriteColored("Zyskałeś coś do handlu, ale ktoś cię zauważył. (+1 Suspicion)", ConsoleColor.Red);
                    Player.Suspicion += 1;
                    Player.Inventory.Add(new Item("Papieros",200));
                }
                else
                {
                    WriteColored("Strażnik ci dziękuje. (-1 Suspicion)", ConsoleColor.Green);
                    Player.Suspicion -= 1;
                }
            });

            events[10] = new YardEvent("Dwóch więźniów bije się w rogu spacerniaka.", (Player) =>
            {
                Console.WriteLine("1. Ignoruj\n2. Wołaj strażnika\n3. Podejdź bliżej");
                string choice = Console.ReadLine();
                if (choice == "2")
                {
                    WriteColored("Strażnik zauważa twoją lojalność. (-2 Suspicion)", ConsoleColor.Green);
                    Player.Suspicion -= 2;
                }
                else if (choice == "3")
                {
                    WriteColored("Zostajesz przypadkiem uderzony. (+1 Suspicion)", ConsoleColor.Red);
                    Player.Suspicion += 1;
                }
            });

            events[11] = new YardEvent("Zauważasz strażnika przy bramie – wygląda zmęczony.", (Player) =>
            {
                Console.WriteLine("1. Podlizujesz się\n2. Nic nie robisz");
                string choice = Console.ReadLine();
                if (choice == "1")
                {
                    WriteColored("Strażnik zapamiętał twoje słowa i dał ci kase (+60)", ConsoleColor.Green);
                    Player.Money += 60;
                }
            });

            events[12] = new YardEvent("Więzień mówi: 'Mam pomysł jak stąd uciec...'", (Player) =>
            {
                Console.WriteLine("1. Słuchasz\n2. Odrzucasz\n3. Zgłaszasz go");
                string choice = Console.ReadLine();
                if (choice == "1")
                {
                    WriteColored("Wiesz coś więcej. (+1 Trust)", ConsoleColor.Green);
                    Player.Trust += 1;
                }
                else if (choice == "3")
                {
                    WriteColored("Zyskujesz sympatię strażników. (-2 Suspicion), ale wrogów wśród więźniów. (-5 Trust)", ConsoleColor.Green);
                    Player.Trust -= 5;
                    Player.Suspicion -= 2;
                }
            });

       
            events[13] = new YardEvent("Na ławce leży paczka po cichu przesunięta przez innego więźnia.", (Player) =>
            {
                Console.WriteLine("1. Zabierz\n2. Omiń");
                string choice = Console.ReadLine();
                if (choice == "1")
                {
                    WriteColored("To lewa kasa. (+50$)", ConsoleColor.Green);
                    Player.Money += 50;
                }
            });

            events[14] = new YardEvent("Mały tłum gromadzi się wokół kogoś rapującego na murze.", (Player) =>
            {
                Console.WriteLine("1. Dołącz\n2. Śmiej się z nich");
                string choice = Console.ReadLine();
                if (choice == "1")
                {
                    WriteColored("Zyskujesz respekt. (+1 Trust)", ConsoleColor.Green);
                    Player.Trust += 1;
                }
                else
                {
                    WriteColored("Ktoś cię zauważył. (+1 Suspicion)", ConsoleColor.Red);
                    Player.Suspicion += 1;
                }
            });

            events[15] = new YardEvent("Masz szansę przemówić do nowego więźnia.", (Player) =>
            {
                Console.WriteLine("1. Pomóż mu\n2. Ignoruj");
                string choice = Console.ReadLine();
                if (choice == "1")
                {
                    WriteColored("Zyskujesz jego wdzięczność. (+1 Trust)", ConsoleColor.Green);
                    Player.Trust += 1;
                }
            });

            events[16] = new YardEvent("Strażnik patrzy na ciebie podejrzliwie.", (Player) =>
            {
                Console.WriteLine("1. Uśmiechasz się\n2. Spuszczasz wzrok");
                string choice = Console.ReadLine();
                if (choice == "1")
                {
                    WriteColored("Strażnik się uspokaja. (-1 Suspicion)", ConsoleColor.Green);
                    Player.Suspicion -= 1;
                }
            });

            events[17] = new YardEvent("Znalazłeś monetę pod ławką.", (Player) =>
            {
                WriteColored("Zyskujesz 10$. (+10$)", ConsoleColor.Green);
                Player.Money += 10;
            });

            events[18] = new YardEvent("Więzień zaczepia cię i chce papierosa.", (Player) =>
            {
                Console.WriteLine("1. Daj\n2. Odmów");
                string choice = Console.ReadLine();
                if (choice == "1" && Player.Inventory.Any(i => i.Name == "Papieros"))
                {
                    WriteColored("Zyskujesz jego zaufanie. (+1 Trust)", ConsoleColor.Green);
                    Player.Inventory.Remove(Player.Inventory.First(i => i.Name == "Papieros"));
                    Player.Trust += 1;
                }
                else if(!Player.Inventory.Any(i => i.Name == "Papieros"))
                {
                    WriteColored("Robisz sobie wroga bo nie masz papierosa biedaku. (-1 Trust)", ConsoleColor.Red);
                    Player.Trust -= 1;
                }
                else
                {
                    WriteColored("Robisz sobie wroga, bądź bardziej hojny. (-1 Trust)", ConsoleColor.Red);
                    Player.Trust -= 2;
                }
            });

            events[19] = new YardEvent("Możesz podsłuchać rozmowę dwóch strażników.", (Player) =>
            {
                Console.WriteLine("1. Podsłuchuj\n2. Zignoruj");
                string choice = Console.ReadLine();
                if (choice == "1")
                {
                    WriteColored("Zostałeś złapany, ale wyciągnąłeś cenne informacje i przekazałeś kolegom (+2 Suspicion)(+2 Trust)", ConsoleColor.Red);
                    Player.Trust += 2;
                    Player.Suspicion += 2;
                }
              
            });

            events[20] = new YardEvent("Ktoś ukradł twoje skarpetki z prania...", (Player) =>
            {
                WriteColored("Czujesz się upokorzony. (-1 Trust)", ConsoleColor.Red);
                Player.Trust -= 1;
            });

            events[21] = new YardEvent("Wypadła ci kartka planu ucieczki!", (Player) =>
            {
                Console.WriteLine("1. Biegniesz po nią\n2. Udajesz, że nie twoja");
                string choice = Console.ReadLine();
                if (choice == "1")
                {
                    WriteColored("Strażnik ją widzi. (+3 Suspicion)", ConsoleColor.Red);
                    Player.Suspicion += 3;
                }
                else
                {
                    WriteColored("Unikasz kłopotów. Nic się nie dzieje.", ConsoleColor.Green);
                }
            });

            events[22] = new YardEvent("Inny więzień proponuje ci hazard.", (Player) =>
            {
                Console.WriteLine("1. Graj za 20$\n2. Odrzuć");
                string choice = Console.ReadLine();
                if (choice == "1" && Player.Money >= 20)
                {
                    Player.Money -= 20;
                    if (new Random().Next(2) == 0)
                    {
                        WriteColored("Wygrałeś! (+40$)", ConsoleColor.Green);
                        Player.Money += 40;
                    }
                    else
                    {
                        WriteColored("Przegrałeś. (-20$)", ConsoleColor.Red);
                    }
                }
                else
                {
                    WriteColored("Odrzucasz grę.", ConsoleColor.Green);
                }
            });

            events[23] = new YardEvent("Sucre uśmiecha się i mówi: 'Chcesz coś przemycić?'", (Player) =>
            {
                Console.WriteLine("1. Tak\n2. Nie\n3. A co?");
                string choice = Console.ReadLine();

                if (choice == "3" && Player.Trust > 5)
                {
                    WriteColored("Sucre: 'Cukierki'. (Zostajecie znajomymi)", ConsoleColor.Green);
                    Player.Friends.Add("Fernando Sucre");
                    Player.Trust += 1;
                }
                else if (choice == "1")
                {
                    WriteColored("Zostałeś przyłapany przez strażnika. (+2 Suspicion)", ConsoleColor.Red);
                    Player.Suspicion += 2;
                }
                else if (choice == "3" && Player.Trust < 5)
                {
                    WriteColored("Sucre: A co cię to obchodzi", ConsoleColor.Red);
                }
            });

            events[24] = new YardEvent("Kierownik więzienia patrzy na ciebie z daleka. Skinął głową.", (Player) =>
            {
                Console.WriteLine("1. Odpowiadasz skinieniem\n2. Ignorujesz\n3. Idziesz pogadać");
                string choice = Console.ReadLine();

                if (choice == "3")
                {
                    WriteColored("Kierownik więzienia: 'Widziałem jak bronisz młodszych. Można ci ufać.' (+1 Trust)", ConsoleColor.Green);
                    Player.Trust += 1;
                    Player.Friends.Add("Kierownik więzienia");
                }
                else if (choice == "2")
                {
                    WriteColored("Kierownik odwraca się z niechęcią. (-1 Trust)", ConsoleColor.Red);
                    Player.Trust -= 1;
                }
            });

            events[25] = new YardEvent("T-Bag zaczepia cię: 'Ty, laleczko, co tu robisz?'", (Player) =>
            {
                Console.WriteLine("1. Odchodzisz\n2. Odpowiadasz: 'Twoją starą'\n3. Udajesz idiotę");
                string choice = Console.ReadLine();

                if (choice == "3")
                {
                    WriteColored("T-Bag chichocze: 'Masz jaja, chłopcze'. (+1 Trust, zaprzyjaźniasz się)", ConsoleColor.Green);
                    Player.Trust += 1;
                    Player.Friends.Add("T-Bag");
                }
                else
                {
                    WriteColored("Robi się dziwnie. (-1 Trust)", ConsoleColor.Red);
                    Player.Trust -= 1;
                }
            });

            events[26] = new YardEvent("C-Note oferuje ci info o strażnikach za 30$.", (Player) =>
            {
                Console.WriteLine("1. Płacisz\n2. Odmowa\n3. Proponujesz 20$");
                string choice = Console.ReadLine();

                if (choice == "1" && Player.Money >= 30)
                {
                    Player.Money -= 30;
                    WriteColored("Zyskujesz notatkę o zmianach w patrolach.", ConsoleColor.Green);
                    Player.Inventory.Add(new Item("Plan zmiany strażników",400));
   
                    Player.Friends.Add("C-Note");
                }
                else if (choice == "3" && Player.Money >= 20)
                {
                    Player.Money -= 20;
                    WriteColored("C-Note kiwa głową. 'Masz  dziś szczęście'.", ConsoleColor.Green);
                    Player.Inventory.Add(new Item("Szkic korytarza",200));
                }
                else
                {
                    WriteColored("C-Note: 'Nie zawracaj mi gitary'.", ConsoleColor.Red);
                }
            });

            events[27] = new YardEvent("Znajdujesz metalowy drut pod murem.", (Player) =>
            {
                Console.WriteLine("1. Chowasz\n2. Dajesz strażnikowi");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    WriteColored("Zyskałeś drut – może się przydać. (+item)", ConsoleColor.Green);
                    Player.Inventory.Add(new Item("Drut",200));
                }
                else
                {
                    WriteColored("Strażnik podziękował. (-1 Suspicion)", ConsoleColor.Green);
                    Player.Suspicion -= 1;
                }
            });

            events[28] = new YardEvent("Złamałeś obcas klapka...", (Player) =>
            {
                WriteColored("Przez reszte dnia jesteś wyśmiewany. (-1 Trust)", ConsoleColor.Red);
                Player.Trust -= 1;
            });

            events[29] = new YardEvent("Zauważasz świeżo wyrwane kafelki przy wejściu do kuchni.", (Player) =>
            {
                Console.WriteLine("1. Ignoruj\n2. Zgłoś\n3. Zapamiętaj miejsce");
                string choice = Console.ReadLine();

                if (choice == "3")
                {
                    WriteColored("To może być droga ucieczki. (+info)", ConsoleColor.Green);
                    Player.Inventory.Add(new Item("Plan miejsca pod kuchnią",0));
                }
                else if (choice == "2") 
                    {
                    WriteColored("Kierownik to docenia (-1 suspicion)", ConsoleColor.Green);
                    Player.Suspicion -= 1;
                }
            });

            events[30] = new YardEvent("Nowy więzień pyta: 'Z kim tu najlepiej trzymać?'", (Player) =>
            {
                Console.WriteLine("1. Ze strażnikami\n2. Z Sucre\n3. Z nikim");
                string choice = Console.ReadLine();

                if (choice == "2" && Player.Friends.Contains("Fernando Sucre"))
                {
                    WriteColored("Sucre cię docenia. (+1 Trust)", ConsoleColor.Green);
                    Player.Trust += 1;
                }
            });

            events[31] = new YardEvent("Ktoś puszcza ci oko zza muru.", (Player) =>
            {
                Console.WriteLine("1. Odwzajemniasz\n2. Udajesz, że nie widzisz");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    WriteColored("Zyskujesz nowego kontaktowego więźnia. (+1 Trust)", ConsoleColor.Green);
                    Player.Trust += 1;
                }
            });

            events[32] = new YardEvent("Dostrzegasz otwarty właz techniczny w rogu placu.", (Player) =>
            {
                Console.WriteLine("1. Sprawdzasz\n2. Ignorujesz");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    WriteColored("To prowadzi do tuneli... (+info)", ConsoleColor.Green);
                    Player.Inventory.Add(new Item("Wejście do tunelu",0));
                }
            });

            events[33] = new YardEvent("Strażnik pyta: 'Masz coś do zgłoszenia?'", (Player) =>
            {
                Console.WriteLine("1. Donosisz na kogoś\n2. Milczysz");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    WriteColored("Strażnik cię docenia, ale więźniowie nie. (-2 Trust, -2 Suspicion)", ConsoleColor.Green);
                    Player.Trust -= 2;
                    Player.Suspicion -= 2;
                }
            });

        }

        public void TriggerYardEvent(int day, Player Player, Action markAsVisited)
        {
            markAsVisited(); 
            Console.Clear();
            Console.WriteLine("--- Spacerniak ---\n");
            
            var selected = events[random.Next(1, events.Count)];
            Console.WriteLine(selected.Description);
            Console.WriteLine("\n(Wciśnij Enter, by kontynuować)");
            Console.ReadLine();

            selected.OnEvent(Player);

            Console.WriteLine("\n(Wciśnij Enter, by wrócić)");
            Console.ReadLine();
        }
    }
}
