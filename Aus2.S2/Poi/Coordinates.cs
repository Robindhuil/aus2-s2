using System;
using System.Globalization;

namespace Aus2.S2.Poi;

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-55)
// GPS súradnice v desatinných stupňoch s presnosťou na 5 desatinných miest (odpoveď na fóre: hodnota sa oreže)
public static class Coordinates
{
    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-53, AI-55)
    // text s desatinnou bodkou → súradnica orezaná k nule na 5 miest; orezáva sa v decimal, v double by
    // x * 100000 mohlo dať 4812344,999… a orezanie by vrátilo o 0,00001 menej
    public static double Parse(string text)
    {
        decimal value = decimal.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
        long k = (long)decimal.Truncate(value * 100000m);
        return k / 100000.0;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-53, AI-55)
    // zarovná na mriežku 0,00001 a nahradí -0.0 hodnotou 0.0 (rovnajú sa, ale majú iné bity, a teda iný heš);
    // opakované volanie hodnotu nezmení
    public static double Normalize(double value)
    {
        double r = Math.Round(value * 100000) / 100000;
        return r == 0 ? 0.0 : r;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-55)
    // výpis s 5 desatinnými miestami, desatinná bodka, bez označenia stupňov
    public static string Format(double value)
    {
        return value.ToString("F5", CultureInfo.InvariantCulture);
    }
}
