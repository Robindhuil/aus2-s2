using Aus2.S2.Records;

namespace Aus2.S2.Tester.Records;

// Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
// záznam s ručne zadaným hešom pre príklad z prednášky a test kolízie
public sealed class FixedHashRecord(int key, ulong hash) : IRecord<FixedHashRecord>
{
    public int Key { get; } = key;
    public ulong Hash { get; } = hash;

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: veľkosť záznamu v bajtoch
    public static int Size => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    public ulong GetHash() => Hash;

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO
    public bool HasSameKey(FixedHashRecord other) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO
    public void WriteTo(Span<byte> destination) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO
    public static FixedHashRecord ReadFrom(ReadOnlySpan<byte> source) => throw new NotImplementedException();
}
