namespace Kviz
{
    class Otazka
    {
        public string Text { get; set; }
        public string Odpoved { get; set; }

        public Otazka(string text, string odpoved)
        {
            Text = text;
            Odpoved = odpoved;
        }
    }
}