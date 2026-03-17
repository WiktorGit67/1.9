using System;

class Piosenka
{
    // Pola
    public string tytul;
    public string wykonawca;
    public string album;
    public int rokWydania;
    public string gatunek;
    public double czasTrwania; // w minutach

    private int ocena;

    // Konstruktor
    public Piosenka(string tytul, string wykonawca, string album, int rokWydania, string gatunek, double czasTrwania)
    {
        this.tytul = tytul;
        this.wykonawca = wykonawca;
        this.album = album;
        this.rokWydania = rokWydania;
        this.gatunek = gatunek;
        this.czasTrwania = czasTrwania;

        ocena = 0;
    }

    // Metody

    public void Odtworz()
    {
        Console.WriteLine("Odtwarzanie piosenki: " + tytul + " - " + wykonawca);
    }

    public void DodajDoPlaylisty()
    {
        Console.WriteLine("Piosenka '" + tytul + "' zostala dodana do playlisty.");
    }

    public void Ocen(int liczbaGwiazdek)
    {
        ocena = liczbaGwiazdek;
        Console.WriteLine("Piosenka oceniona na: " + ocena + " gwiazdek.");
    }

    public void PodzielSie()
    {
        Console.WriteLine("Udostepniono piosenke znajomym.");
    }
}