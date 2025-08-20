namespace Kviz
{
    class Statistiky
    {
        public int Spravne { get; private set; }
        public int Spatne { get; private set; }
        public int Preskoceno { get; private set; }
        public double CelkovyCas { get; private set; }
        public int Odpovedeno { get; private set; }

        public void PridatSpravne(double cas)
        {
            Spravne++;
            CelkovyCas += cas;
            Odpovedeno++;
        }

        public void PridatSpatne(double cas)
        {
            Spatne++;
            CelkovyCas += cas;
            Odpovedeno++;
        }

        public void PridatPreskoceno()
        {
            Preskoceno++;
        }

        public void VypisStatistiky(int body, int celkemOtazek)
        {
            System.Console.WriteLine($"Konec kvízu! Získal jsi {body} bodù z {celkemOtazek}.");
            System.Console.WriteLine($"Statistiky:");
            System.Console.WriteLine($"Správnì: {Spravne}");
            System.Console.WriteLine($"Špatnì: {Spatne}");
            System.Console.WriteLine($"Pøeskoèeno: {Preskoceno}");
            if (Odpovedeno > 0)
            {
                double prumer = CelkovyCas / Odpovedeno;
                System.Console.WriteLine($"Prùmìrná doba odpovìdi: {prumer:F1} s");
            }
            else
            {
                System.Console.WriteLine("Prùmìrná doba odpovìdi: -");
            }
        }
    }
}
