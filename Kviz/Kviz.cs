using System;
using System.IO;

namespace Kviz
{
    class Kviz
    {
        public Otazka[] Otazky;

        public void NactiZeSouboru(string cesta)
        {
            string[] radky = File.ReadAllLines(cesta);
            int pocetOtazek = radky.Length / 2;
            Otazky = new Otazka[pocetOtazek];
            for (int i = 0; i < pocetOtazek; i++)
            {
                string otazka = radky[i * 2];
                string odpoved = radky[i * 2 + 1];
                Otazky[i] = new Otazka(otazka, odpoved);
            }
        }

        public void Spustit()
        {
            int body = 0;
            Statistiky statistiky = new Statistiky();
            foreach (var ot in Otazky)
            {
                Console.Clear();
                Console.WriteLine("Máš 15 sekund na odpovìï! (Pro pøeskoèení otázky napiš 'skip' a stiskni Enter)");
                Console.WriteLine(ot.Text);
                Console.Write("Odpovìï: ");
                string odpoved = "";
                DateTime start = DateTime.Now;
                bool casVyprsel = false;
                double casOdpovedi = 0;
                while ((DateTime.Now - start).TotalSeconds < 15)
                {
                    if (Console.KeyAvailable)
                    {
                        var key = Console.ReadKey(true);
                        if (key.Key == ConsoleKey.Enter)
                            break;
                        if (key.Key == ConsoleKey.Backspace && odpoved.Length > 0)
                        {
                            odpoved = odpoved.Substring(0, odpoved.Length - 1);
                            Console.Write("\b \b");
                        }
                        else if (key.Key != ConsoleKey.Backspace)
                        {
                            odpoved += key.KeyChar;
                            Console.Write(key.KeyChar);
                        }
                    }
                }
                casOdpovedi = (DateTime.Now - start).TotalSeconds;
                if (casOdpovedi >= 15)
                {
                    casVyprsel = true;
                }
                Console.WriteLine();
                if (casVyprsel)
                {
                    Console.WriteLine("Èas vypršel! Bod nezískáváš.");
                    statistiky.PridatPreskoceno();
                }
                else if (odpoved.ToLower() == "skip")
                {
                    Console.WriteLine("Otázka pøeskoèena.");
                    statistiky.PridatPreskoceno();
                }
                else if (odpoved == ot.Odpoved)
                {
                    Console.WriteLine("Správnì!");
                    body++;
                    statistiky.PridatSpravne(casOdpovedi);
                }
                else
                {
                    Console.WriteLine("Špatnì! Správná odpovìï: " + ot.Odpoved);
                    statistiky.PridatSpatne(casOdpovedi);
                }
                Console.WriteLine("Pokraèuj stiskem libovolné klávesy...");
                while (Console.KeyAvailable) Console.ReadKey(true);
                Console.ReadKey(true);
            }
            Console.Clear();
            statistiky.VypisStatistiky(body, Otazky.Length);
        }
    }
}