class Program
{
    static void Main(string[] args)
    {
        Piosenka piosenka1 = new Piosenka(
            "Blinding Lights",
            "The Weeknd",
            "After Hours",
            2020,
            "Pop",
            3.20
        );

        piosenka1.Odtworz();
        piosenka1.DodajDoPlaylisty();
        piosenka1.Ocen(5);
        piosenka1.PodzielSie();
    }
}