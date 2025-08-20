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
            foreach (var ot in Otazky)
            {
                Console.Clear();
                Console.WriteLine("Máš 15 sekund na odpovìï!");
                Console.WriteLine(ot.Text);
                Console.Write("Odpovìï: ");
                string odpoved = "";
                DateTime start = DateTime.Now;
                bool casVyprsel = false;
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
                if ((DateTime.Now - start).TotalSeconds >= 15)
                {
                    casVyprsel = true;
                }
                Console.WriteLine();
                if (casVyprsel)
                {
                    Console.WriteLine("Èas vypršel! Bod nezískáváš.");
                }
                else if (odpoved == ot.Odpoved)
                {
                    Console.WriteLine("Správnì!");
                    body++;
                }
                else
                {
                    Console.WriteLine("Špatnì! Správná odpovìï: " + ot.Odpoved);
                }
                Console.WriteLine("Pokraèuj stiskem libovolné klávesy...");
                Console.ReadKey(true);
            }
            Console.Clear();
            Console.WriteLine($"Konec kvízu! Získal jsi {body} bodù z {Otazky.Length}.");
        }
    }
}