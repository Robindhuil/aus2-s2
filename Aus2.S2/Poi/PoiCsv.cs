using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Aus2.S2.Poi;

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-58, AI-60)
// uloženie všetkých bodov do CSV a ich načítanie; CSV je trvalé úložisko dát, trie sa neukladá
public static class PoiCsv
{
    public const string Header = "id;name;description;lat;lon;created_at;updated_at";
    private const string DateFormat = "yyyy-MM-dd HH:mm:ss";

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-58, AI-60)
    // zápis do dočasného súboru a premenovanie: pri chybe ostane pôvodný súbor celý; body sa čítajú po blokoch
    public static void Save(PoiDatabase db, string path)
    {
        string tmp = path + ".tmp";
        using (StreamWriter writer = new StreamWriter(tmp, false, Encoding.UTF8))
        {
            writer.WriteLine(Header);
            foreach (PoiRecord p in db.GetAll())
            {
                // názov ani opis nemôžu obsahovať ; ani koniec riadku, kontroluje to fasáda
                string line = string.Join(';',
                    p.Id.ToString(CultureInfo.InvariantCulture),
                    p.Name,
                    p.Description,
                    Coordinates.Format(p.Lat),
                    Coordinates.Format(p.Lon),
                    p.CreatedAt.ToString(DateFormat, CultureInfo.InvariantCulture),
                    p.UpdatedAt.ToString(DateFormat, CultureInfo.InvariantCulture));
                writer.WriteLine(line);
            }
        }
        File.Move(tmp, path, overwrite: true);
        db.MarkSaved();
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-58, AI-60)
    // načíta body do prázdnej databázy s pôvodným id a dátumami; vráti chyby „Riadok n: dôvod“, dobré riadky sa vložia
    // číta sa po riadkoch, celý súbor sa do pamäte nenačíta; iná hlavička odmietne celý súbor
    public static List<string> Load(PoiDatabase db, string path)
    {
        if (db.Count != 0)
        {
            throw new InvalidOperationException("Databáza nie je prázdna.");
        }

        List<string> errors = new List<string>();
        using StreamReader reader = new StreamReader(path, Encoding.UTF8);

        string? header = reader.ReadLine();
        if (header != Header)
        {
            throw new InvalidDataException("Neplatná hlavička CSV súboru.");
        }

        // číslo riadku v súbore, hlavička je riadok 1
        int lineNum = 1;
        string? line;
        while ((line = reader.ReadLine()) != null)
        {
            lineNum++;
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] parts = line.Split(';');
            if (parts.Length != 7)
            {
                errors.Add($"Riadok {lineNum}: nesprávny počet polí ({parts.Length})");
                continue;
            }

            if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id))
            {
                errors.Add($"Riadok {lineNum}: neplatné id '{parts[0]}'");
                continue;
            }

            double lat;
            try
            {
                lat = Coordinates.Parse(parts[3]);
            }
            catch (Exception ex) when (ex is FormatException || ex is OverflowException)
            {
                errors.Add($"Riadok {lineNum}: neplatná zemepisná šírka '{parts[3]}'");
                continue;
            }

            double lon;
            try
            {
                lon = Coordinates.Parse(parts[4]);
            }
            catch (Exception ex) when (ex is FormatException || ex is OverflowException)
            {
                errors.Add($"Riadok {lineNum}: neplatná zemepisná dĺžka '{parts[4]}'");
                continue;
            }

            if (!DateTime.TryParseExact(parts[5], DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime createdAt))
            {
                errors.Add($"Riadok {lineNum}: neplatný dátum vytvorenia '{parts[5]}'");
                continue;
            }

            if (!DateTime.TryParseExact(parts[6], DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime updatedAt))
            {
                errors.Add($"Riadok {lineNum}: neplatný dátum úpravy '{parts[6]}'");
                continue;
            }

            string? importError = db.Import(id, parts[1], parts[2], lat, lon, createdAt, updatedAt);
            if (importError != null)
            {
                errors.Add($"Riadok {lineNum}: {importError}");
            }
        }

        // obsah databázy teraz zodpovedá súboru
        db.MarkSaved();
        return errors;
    }
}
