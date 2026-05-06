using System;
using System.Collections.Generic;
using System.Text;

namespace RaamatukoguSamrjakov
{
    public class StartPage
    {
        public static void Main()
        {
            List<RaamatukoguObjekt> objektid = new List<RaamatukoguObjekt>()
            {
                new Raamat("1984", 1949, "George Orwell"),
                new Ajakiri("Tehnikamaailm", 2023, 5),
                new Film("Inception", 2010, 148),
                new AudioRaamat("Atomic Habits", 2018, 5.5),
                new ERaamat("Clean Code", 2008, 2.3)
            };

            while (true)
            {
                Console.WriteLine("\n=== MENÜÜ ===");
                Console.WriteLine("1. Kuva kõik objektid");
                Console.WriteLine("2. Laenuta objekt");
                Console.WriteLine("3. Tagasta objekt");
                Console.WriteLine("4. Kuva ainult saadaval");
                Console.WriteLine("0. Välju");

                Console.Write("Valik: ");
                string valik = Console.ReadLine();

                switch (valik)
                {
                    case "1":
                        KuvaKoik(objektid);
                        break;

                    case "2":
                        TeeTehing(objektid, true);
                        break;

                    case "3":
                        TeeTehing(objektid, false);
                        break;

                    case "4":
                        KuvaSaadaval(objektid);
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Vale valik!");
                        break;
                }
            }
        }

        static void KuvaKoik(List<RaamatukoguObjekt> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                Console.Write($"{i + 1}. ");
                list[i].KuvaInfo();
            }
        }

        static void KuvaSaadaval(List<RaamatukoguObjekt> list)
        {
            foreach (var obj in list)
            {
                if (!obj.KasLaenutatud())
                    obj.KuvaInfo();
            }
        }

        static void TeeTehing(List<RaamatukoguObjekt> list, bool laenuta)
        {
            Console.Write("Sisesta objekti number: ");

            if (int.TryParse(Console.ReadLine(), out int index) &&
                index > 0 && index <= list.Count)
            {
                if (laenuta)
                    list[index - 1].Laenuta();
                else
                    list[index - 1].Tagasta();
            }
            else
            {
                Console.WriteLine("Vale sisend!");
            }
        }
    }
}