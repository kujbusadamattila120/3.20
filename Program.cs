using ConLeaderBoard.Models;

namespace ConLeaderBoard
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LeaderBoard flipper = new LeaderBoard(12);

            flipper.AddResult("Kiss Béla", 145);
            flipper.AddResult("Mákos Álmos", 167);
            flipper.AddResult("Tépett Béla", 34);

            flipper.AddResult("Szabó Éva", 145);
            flipper.AddResult("Best Ádám", 210);
            //flipper.AddResult("Tépett Béla", 134);
            flipper.AddResult("Marok Csilla", 145);
            flipper.AddResult("Nagy Márta", 210);
            flipper.AddResult("Sas Péter", 98);

            flipper.AddResult("1", 105);
            flipper.AddResult("2", 105);
            flipper.AddResult("3", 105);
            flipper.AddResult("4", 105);
            flipper.AddResult("5", 105);

            foreach (var item in flipper.GetBoard())
            {
                Console.WriteLine(item);
            }

            
            bool vege_van = false;
            while (!vege_van)
            { 
                Console.WriteLine("Adja meg a kivánt számot: ");
                Console.WriteLine("[1]Egy elem törlése(név szerint): ");
                Console.WriteLine("[2]Egy elem felvétele(név,pontszám): ");
                Console.WriteLine("[3]Egész törlése: ");
                Console.WriteLine();
            
                switch(Console.ReadLine())
                {
                         case "1":
                            Console.WriteLine("[1]Egy elem törlése(név szerint): ");
                            string nev = Console.ReadLine();
                            flipper.RemoveResults(nev);
                            foreach (var item in flipper.GetBoard())
                            {
                                Console.WriteLine(item);
                            }
                            break;
                        case "2":
                            Console.WriteLine("[2]Írja be a nevét: ");
                        string nev_megadasa = Console.ReadLine();
                            Console.WriteLine("Írja be a ponstszámát: ");
                            int pontszam = int.Parse(Console.ReadLine());
                            flipper.AddResult(nev_megadasa,pontszam);
                            foreach (var item in flipper.GetBoard())
                            {
                                Console.WriteLine(item);
                            }
                        break;
                        case "3":
                            Console.WriteLine("[3]Egész törlése: ");
                            flipper.Reset();
                            break;
                        case "4":



                            break;
                        vege_van = true;
                            break;
                         default:
                            Console.WriteLine("Hibás bemenet, próbálja újra!");
                            break;

                }



                }
                
        }

    }
}