using System.Globalization;
using Aus2.S2.Poi;

namespace Aus2.S2.App;

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
// čítanie vstupov z formulárov, jednotný výpis hodnôt a hlásenie chýb
internal static class Input
{
    public const string DateFormat = "yyyy-MM-dd HH:mm:ss";

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
    // súradnica orezaná na 5 desatinných miest; čiarku zo slovenskej klávesnice zmení na bodku
    public static bool TryReadCoordinate(TextBox box, string field, out double value)
    {
        try
        {
            value = Coordinates.Parse(box.Text.Trim().Replace(',', '.'));
            return true;
        }
        catch (Exception e) when (e is FormatException or OverflowException)
        {
            value = 0;
            Warn(box, field + ": zadaj číslo s desatinnou bodkou, napr. 49.22315.");
            return false;
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
    public static bool TryReadId(TextBox box, out int id)
    {
        if (int.TryParse(box.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out id) && id > 0)
        {
            return true;
        }

        Warn(box, "Id: zadaj kladné celé číslo.");
        return false;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
    public static string Coord(double value) => Coordinates.Format(value);

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
    public static string Date(DateTime value) => value.ToString(DateFormat, CultureInfo.InvariantCulture);

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
    // chyby vstupu alebo súboru sa ukážu používateľovi; ostatné výnimky sú chyby programu a nemajú sa skryť
    public static bool IsUserError(Exception e) =>
        e is ArgumentException or InvalidOperationException or InvalidDataException or IOException
            or UnauthorizedAccessException or FormatException or OverflowException;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
    public static void Error(IWin32Window? owner, string message) =>
        MessageBox.Show(owner, message, "POI Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
    public static void Info(IWin32Window? owner, string message) =>
        MessageBox.Show(owner, message, "POI Manager", MessageBoxButtons.OK, MessageBoxIcon.Information);

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
    // výsledok načítania CSV: počet bodov a prvých 10 chybných riadkov
    public static void ShowLoadErrors(IWin32Window? owner, long loaded, List<string> errors)
    {
        const int Shown = 10;
        string list = string.Join(Environment.NewLine, errors.Take(Shown));
        string more = errors.Count > Shown ? Environment.NewLine + "… a ďalších " + (errors.Count - Shown) : "";
        MessageBox.Show(owner,
            "Načítaných " + loaded + " bodov, preskočených " + errors.Count + " riadkov:" + Environment.NewLine + list + more,
            "Načítanie CSV", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
    // dočasné hlásenie v kostre, kým operácia nie je napísaná
    public static void Todo(IWin32Window? owner, string what) =>
        MessageBox.Show(owner, what + ": zatiaľ nie je napísané (TODO).", "POI Manager", MessageBoxButtons.OK, MessageBoxIcon.Information);

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
    private static void Warn(TextBox box, string message)
    {
        MessageBox.Show(box.FindForm(), message, "Neplatný vstup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        box.Focus();
        box.SelectAll();
    }
}
