using System;
using System.Collections.Generic;
using System.IO;
using Aus2.S2.City;

namespace Aus2.S2.Poi;

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-55, AI-57)
// fasáda aplikácie POI Manager: operácie 1 až 5 nad dvoma hešovacími súbormi, GUI volá len túto triedu
// súbor P (podľa polohy) má celé body, súbor I (podľa id) má id a polohu ako odkaz do P
public sealed class PoiDatabase : IDisposable
{
    public const string PositionFileName = "poi-poloha.bin";
    public const string IdFileName = "poi-id.bin";
    public const string CityFileName = "mesta.bin";

    // na jednej polohe môžu byť najviac 2 body (zadanie)
    private const int MaxPerPosition = 2;

    // shortcut: blokovací faktor súboru miest je pevný, štartovacie okno zadáva len faktory súborov bodov
    private const int CityBlockingFactor = 3;

    // znaky, ktoré by pokazili riadok CSV
    private static readonly char[] ForbiddenChars = { ';', '\n', '\r' };

    private readonly DynamicHashFile<PoiRecord> _byPosition;
    private readonly DynamicHashFile<PoiIdRecord> _byId;
    // samostatný hešovací súbor miest s reťazcovým kľúčom, s bodmi POI nesúvisí
    private readonly DynamicHashFile<CityRecord> _cities;
    private int _nextId = 1;
    private bool _disposed;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-55, AI-57)
    // nová prázdna databáza v priečinku, staré súbory databázy sa zmažú; súbor P potrebuje f ≥ 2
    public PoiDatabase(string directory, int positionBlockingFactor, int idBlockingFactor)
    {
        if (positionBlockingFactor < MaxPerPosition)
        {
            throw new ArgumentException("Blokovací faktor súboru podľa polohy musí byť aspoň " + MaxPerPosition + ".");
        }
        if (idBlockingFactor < 1)
        {
            throw new ArgumentException("Blokovací faktor súboru podľa id musí byť aspoň 1.");
        }

        Directory.CreateDirectory(directory);
        string posPath = Path.Combine(directory, PositionFileName);
        string idPath = Path.Combine(directory, IdFileName);
        string cityPath = Path.Combine(directory, CityFileName);
        if (File.Exists(posPath)) File.Delete(posPath);
        if (File.Exists(idPath)) File.Delete(idPath);
        if (File.Exists(cityPath)) File.Delete(cityPath);

        _byPosition = new DynamicHashFile<PoiRecord>(posPath, positionBlockingFactor, MaxPerPosition);
        try
        {
            _byId = new DynamicHashFile<PoiIdRecord>(idPath, idBlockingFactor);
            _cities = new DynamicHashFile<CityRecord>(cityPath, CityBlockingFactor);
        }
        catch
        {
            // už otvorené súbory by ostali zamknuté; _byId je null, ak zlyhal on sám
            _byPosition.Dispose();
            _byId?.Dispose();
            throw;
        }
    }

    public long Count => _byPosition.Count;
    public int NextId => _nextId;
    public long PositionReads => _byPosition.Reads;
    public long PositionWrites => _byPosition.Writes;
    public long IdReads => _byId.Reads;
    public long IdWrites => _byId.Writes;
    public long CityReads => _cities.Reads;
    public long CityWrites => _cities.Writes;
    public bool HasUnsavedChanges { get; private set; }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-55, AI-57)
    // operácia 1: všetky body na polohe (0 až 2), najviac 1 čítanie
    public List<PoiRecord> FindByPosition(double lat, double lon)
    {
        return _byPosition.FindAll(PoiRecord.ForPosition(lat, lon));
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-55, AI-57, AI-62)
    // operácia 2: null, ak sú na polohe už 2 body (1 čítanie, id sa nespotrebuje); chybný vstup = ArgumentException
    // najprv P, kde sa overí limit na polohe, potom I; ak zlyhá I, vloženie do P sa vráti
    public PoiRecord? Add(string name, string description, double lat, double lon)
    {
        CheckTexts(name, description);
        CheckPosition(lat, lon);

        DateTime now = DateTime.Now;
        PoiRecord record = new PoiRecord(_nextId, name, description, lat, lon, now, now);

        if (!_byPosition.Insert(record))
        {
            return null;
        }

        bool insertedById;
        try
        {
            insertedById = _byId.Insert(new PoiIdRecord(record.Id, record.Lat, record.Lon));
        }
        catch
        {
            _byPosition.Delete(record);
            throw;
        }

        // nové id v súbore I byť nemôže; ak predsa je, súbory by sa rozišli, preto sa vloženie do P vráti
        if (!insertedById)
        {
            _byPosition.Delete(record);
            throw new InvalidDataException("Id " + record.Id + " už je v súbore podľa id, bod sa nevložil.");
        }

        _nextId++;
        HasUnsavedChanges = true;
        return record;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-55, AI-57)
    // operácia 3: bod vybraný z výsledku operácie 1 dostane nový názov a opis; id, poloha a dátum vytvorenia ostanú
    // súbor I sa nemení, lebo id ani poloha sa nemenia
    public PoiRecord Update(PoiRecord selected, string name, string description)
    {
        CheckTexts(name, description);

        PoiRecord updated = new PoiRecord(selected.Id, name, description, selected.Lat, selected.Lon, selected.CreatedAt, DateTime.Now);
        if (!_byPosition.Update(updated))
        {
            throw new InvalidOperationException("Bod sa v súbore nenašiel.");
        }

        HasUnsavedChanges = true;
        return updated;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-55, AI-57)
    // operácia 4: súbor I dá polohu, súbor P celý bod; nájdený bod stojí 2 čítania
    public PoiRecord? FindById(int id)
    {
        PoiIdRecord? idRecord = _byId.Find(IdKey(id));
        if (idRecord == null)
        {
            return null;
        }

        return _byPosition.Find(PoiRecord.ForKey(id, idRecord.Lat, idRecord.Lon)) ?? throw Inconsistent(id);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-55, AI-57)
    // operácia 5: súbor I vráti polohu, podľa nej sa bod vymaže zo súboru P; vráti vymazaný bod alebo null
    public PoiRecord? Delete(int id)
    {
        PoiIdRecord? idRecord = _byId.Delete(IdKey(id));
        if (idRecord == null)
        {
            return null;
        }

        PoiRecord deleted = _byPosition.Delete(PoiRecord.ForKey(id, idRecord.Lat, idRecord.Lon)) ?? throw Inconsistent(id);
        HasUnsavedChanges = true;
        return deleted;
    }

    // mesto do súboru miest; false, ak mesto s týmto názvom už existuje
    // mestá nie sú v CSV, preto sa HasUnsavedChanges nemení
    public bool AddCity(string name, int population)
    {
        CheckCityName(name);
        if (population < 0)
        {
            throw new ArgumentException("Počet obyvateľov nesmie byť záporný.");
        }
        return _cities.Insert(new CityRecord(name, population));
    }

    // mesto podľa názvu; vzor má len kľúč, počet obyvateľov nerozhoduje
    public CityRecord? FindCity(string name)
    {
        CheckCityName(name);
        return _cities.Find(new CityRecord(name, 0));
    }

    // nový počet obyvateľov; názov je kľúč a heš, preto sa meniť nedá; false, ak mesto neexistuje
    public bool UpdateCity(string name, int population)
    {
        CheckCityName(name);
        if (population < 0)
        {
            throw new ArgumentException("Počet obyvateľov nesmie byť záporný.");
        }
        return _cities.Update(new CityRecord(name, population));
    }

    // vymaže mesto a vráti ho; null, ak neexistuje
    public CityRecord? DeleteCity(string name)
    {
        CheckCityName(name);
        return _cities.Delete(new CityRecord(name, 0));
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-55, AI-57, AI-58)
    // bod z CSV s pôvodným id a dátumami; null = vložený, inak dôvod odmietnutia pre zoznam chýb
    // polia sa kontrolujú pred vytvorením záznamu, aby chyba mala slovenskú správu bez dodatku o parametri
    // najprv I (odhalí duplicitné id), potom P (limit 2 bodov na polohe); pri odmietnutí v P sa zápis do I vráti
    public string? Import(int id, string name, string description, double lat, double lon, DateTime createdAt, DateTime updatedAt)
    {
        try
        {
            CheckTexts(name, description);
            CheckPosition(lat, lon);
        }
        catch (ArgumentException e)
        {
            return e.Message;
        }
        if (id < 1)
        {
            return "Id musí byť kladné.";
        }

        PoiRecord record = new PoiRecord(id, name, description, lat, lon, createdAt, updatedAt);

        if (!_byId.Insert(new PoiIdRecord(record.Id, record.Lat, record.Lon)))
        {
            return "Duplicitné id.";
        }

        try
        {
            if (!_byPosition.Insert(record))
            {
                _byId.Delete(IdKey(record.Id));
                return "Na polohe sú už 2 body.";
            }
        }
        catch
        {
            _byId.Delete(IdKey(record.Id));
            throw;
        }

        _nextId = Math.Max(_nextId, record.Id + 1);
        HasUnsavedChanges = true;
        return null;
    }

    // body zo súboru podľa polohy (napr. z predchádzajúceho behu) ako pri načítaní CSV: s pôvodným id a dátumami,
    // trie vznikne znova vkladaním; súbor musí mať rovnaký blokovací faktor ako súbor P tejto databázy
    public List<string> ImportBin(string path)
    {
        List<string> errors = new List<string>();
        foreach (PoiRecord p in DynamicHashFile<PoiRecord>.ReadRecords(path, _byPosition.BlockingFactor))
        {
            string? error = Import(p.Id, p.Name, p.Description, p.Lat, p.Lon, p.CreatedAt, p.UpdatedAt);
            if (error != null)
            {
                errors.Add("Bod " + p.Id + ": " + error);
            }
        }
        return errors;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-55)
    // všetky body pre CSV, 1 čítanie na obsadený blok súboru P
    public IEnumerable<PoiRecord> GetAll() => _byPosition.GetAll();

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-55)
    public void DumpPositionFile(TextWriter output) => _byPosition.Dump(output);

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-55)
    public void DumpIdFile(TextWriter output) => _byId.Dump(output);

    public void DumpCityFile(TextWriter output) => _cities.Dump(output);

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-55)
    // volá sa po uložení do CSV
    public void MarkSaved() => HasUnsavedChanges = false;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-55)
    // súbor P ostane na disku bez vymazaných bodov, aby sa dal znova načítať (ImportBin)
    // druhé volanie nič nerobí: GUI volá Dispose aj na databázu, ktorú už zatvorilo neúspešné načítanie CSV
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;
        try
        {
            _byPosition.ClearFreeBlocks();
        }
        finally
        {
            _byPosition.Dispose();
            _byId.Dispose();
            _cities.Dispose();
        }
    }

    // správy idú priamo do GUI, preto výnimka bez názvu parametra
    private static void CheckCityName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Názov mesta je povinný.");
        }
        if (name.Length > CityRecord.MaxNameLength)
        {
            throw new ArgumentException("Názov mesta môže mať najviac " + CityRecord.MaxNameLength + " znakov.");
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-57)
    // vzor pre súbor I: rozhoduje len id
    private static PoiIdRecord IdKey(int id) => new PoiIdRecord(id, 0, 0);

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-57)
    private static InvalidDataException Inconsistent(int id) =>
        new InvalidDataException("Súbory databázy si nezodpovedajú: id " + id + " je v súbore podľa id, ale nie v súbore podľa polohy.");

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-55, AI-57)
    // správy idú priamo do GUI, preto výnimka bez názvu parametra (inak .NET pridá „(Parameter 'name')“)
    private static void CheckTexts(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Názov je povinný.");
        }
        if (name.Length > PoiRecord.MaxNameLength)
        {
            throw new ArgumentException("Názov môže mať najviac " + PoiRecord.MaxNameLength + " znakov.");
        }
        if (description == null || description.Length > PoiRecord.MaxDescriptionLength)
        {
            throw new ArgumentException("Opis môže mať najviac " + PoiRecord.MaxDescriptionLength + " znakov.");
        }
        if (name.IndexOfAny(ForbiddenChars) >= 0 || description.IndexOfAny(ForbiddenChars) >= 0)
        {
            throw new ArgumentException("Názov ani opis nesmú obsahovať ; ani koniec riadku.");
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-55, AI-57)
    // hraničné hodnoty platia; NaN nesplní žiadne porovnanie, preto podmienka v tvare „nie je v rozsahu“
    private static void CheckPosition(double lat, double lon)
    {
        if (!(lat >= -90 && lat <= 90))
        {
            throw new ArgumentException("Zemepisná šírka musí byť od -90 do 90.");
        }
        if (!(lon >= -180 && lon <= 180))
        {
            throw new ArgumentException("Zemepisná dĺžka musí byť od -180 do 180.");
        }
    }
}
