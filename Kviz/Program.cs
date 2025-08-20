/*  Kevin Barreto
    3.C
    PVA - Kvíz
*/


using System;

namespace Kviz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Kviz kviz = new Kviz();
            kviz.NactiZeSouboru("otazky.txt");
            kviz.Spustit();
        }
    }
}
