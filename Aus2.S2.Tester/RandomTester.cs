using Aus2.S2.Records;

namespace Aus2.S2.Tester;

// generátor náhodných operácií nad hešovacím súborom, porovnáva ho s referenčným zoznamom
public sealed class RandomTester<T> where T : class, IRecord<T>
{
    private readonly DynamicHashFile<T> _file;
    private readonly Func<Random, T> _newRecord;
    private readonly Random _rnd;
    private readonly List<T> _reference = new List<T>();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    public RandomTester(DynamicHashFile<T> file, Func<Random, T> newRecord, int seed)
    {
        _file = file;
        _newRecord = newRecord;
        _rnd = new Random(seed);
    }

    public int ReferenceCount => _reference.Count;

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: náhodne strieda operácie a priebežne volá CheckAll (analýza 7)
    public void Run(int operations) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: nový záznam sa musí vložiť
    private void InsertNew() => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: existujúci kľúč sa nesmie vložiť druhýkrát
    private void InsertDuplicate() => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: vložený záznam sa musí nájsť so všetkými poľami
    private void FindExisting() => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: neexistujúci kľúč sa nesmie nájsť
    private void FindMissing() => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: úplná kontrola invariantov trie a blokov (analýza 7)
    private void CheckAll() => throw new NotImplementedException();
}
