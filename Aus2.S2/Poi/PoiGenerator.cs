using System;
using System.Collections.Generic;

namespace Aus2.S2.Poi;

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-58, AI-60)
// naplnenie databázy náhodnými bodmi v SR cez operáciu 2
public static class PoiGenerator
{
    // najviac 10 znakov (dĺžka názvu)
    private static readonly string[] Names =
    {
        "Kaviareň", "Hrad", "Lekáreň", "Pumpa", "Kostol", "Pekáreň",
        "Vyhliadka", "Koliba", "Múzeum", "Zastávka", "Prameň", "Chata"
    };

    // najviac 12 znakov (dĺžka opisu)
    private static readonly string[] Descriptions =
    {
        "", "otvorené", "parkovisko", "bezbariérové", "cez víkend", "vstup voľný", "výhľad"
    };

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-58, AI-60)
    // vloží presne count bodov na mriežke 0,00001 v ohraničení SR (ako v S1); asi 10 % pribudne na polohu, kde je
    // zatiaľ jeden bod, aby vznikli polohy s dvoma bodmi; rovnaký seed dá rovnaké polohy, názvy a opisy
    public static int Generate(PoiDatabase db, int count, int seed)
    {
        Random rnd = new Random(seed);
        // polohy z tohto behu, na ktorých je zatiaľ jeden bod
        List<(double Lat, double Lon)> singlePositions = new List<(double Lat, double Lon)>();
        int added = 0;

        while (added < count)
        {
            double lat;
            double lon;
            int reusedIndex = -1;
            if (singlePositions.Count > 0 && rnd.Next(10) == 0)
            {
                reusedIndex = rnd.Next(singlePositions.Count);
                lat = singlePositions[reusedIndex].Lat;
                lon = singlePositions[reusedIndex].Lon;
            }
            else
            {
                lat = rnd.Next(4773000, 4961001) / 100000.0;
                lon = rnd.Next(1683000, 2257001) / 100000.0;
            }

            string name = Names[rnd.Next(Names.Length)];
            string description = Descriptions[rnd.Next(Descriptions.Length)];

            // null: náhodná nová poloha je už plná (veľmi zriedkavé), skúsi sa iná
            if (db.Add(name, description, lat, lon) == null)
            {
                continue;
            }

            added++;
            if (reusedIndex < 0)
            {
                singlePositions.Add((lat, lon));
            }
            else
            {
                // poloha má teraz 2 body; výmena s posledným prvkom namiesto posúvania zoznamu
                singlePositions[reusedIndex] = singlePositions[^1];
                singlePositions.RemoveAt(singlePositions.Count - 1);
            }
        }

        return added;
    }
}
