using Aus2.S2.Records;

namespace Aus2.S2.Tester.Records;

// Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
// testovací záznam s unikátnym celočíselným kľúčom
public sealed class IntRecord(int key, int value) : IRecord<IntRecord>
{
    public int Key { get; } = key;
    public int Value { get; } = value;

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: veľkosť záznamu v bajtoch
    public static int Size => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: bity z kľúča (analýza 3.4)
    public ulong GetHash() => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO
    public bool HasSameKey(IntRecord other) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO
    public void WriteTo(Span<byte> destination) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO
    public static IntRecord ReadFrom(ReadOnlySpan<byte> source) => throw new NotImplementedException();
}
