namespace Aus2.S2.App;

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
// GUI aplikácie POI Manager; všetku prácu so súbormi robí knižnica Aus2.S2 (fasáda PoiDatabase)
internal static class Program
{
    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
    // najprv štartovacie okno s nastavením databázy, potom hlavné okno
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        using StartForm start = new StartForm();
        if (start.ShowDialog() != DialogResult.OK || start.Database == null)
        {
            return;
        }

        Application.Run(new MainForm(start.Database, start.DatabaseDirectory, start.PositionBlockingFactor, start.IdBlockingFactor));
    }
}
