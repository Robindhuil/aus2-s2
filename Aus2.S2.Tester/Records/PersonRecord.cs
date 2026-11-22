using Aus2.S2.Records;

namespace Aus2.S2.Tester.Records;

// Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
// testovací záznam s reťazcovým kľúčom a reťazcami pevnej maximálnej dĺžky
public sealed class PersonRecord(string id, string name, int age) : IRecord<PersonRecord>
{
    public const int MaxIdLength = 10;
    public const int MaxNameLength = 20;

    public string Id { get; } = id;
    public string Name { get; } = name;
    public int Age { get; } = age;

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: veľkosť záznamu v bajtoch vrátane dĺžok reťazcov
    public static int Size => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: vlastný deterministický hash, nie string.GetHashCode()
    public ulong GetHash() => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO
    public bool HasSameKey(PersonRecord other) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO
    public void WriteTo(Span<byte> destination) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO
    public static PersonRecord ReadFrom(ReadOnlySpan<byte> source) => throw new NotImplementedException();
}
