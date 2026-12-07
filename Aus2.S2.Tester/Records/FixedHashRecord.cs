using Aus2.S2.Records;

namespace Aus2.S2.Tester.Records;

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-35)
// záznam s ručne zadaným hešom pre príklad z prednášky, test kolízie a heš dlhší ako 64 bitov
public sealed class FixedHashRecord(int key, ulong hash, ulong hashHigh = 0) : IRecord<FixedHashRecord>
{
    public int Key { get; } = key;
    public ulong Hash { get; } = hash;
    public ulong HashHigh { get; } = hashHigh;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-14, AI-35)
    // int kľúč (4 B) + ulong heš (8 B) + ulong horné bity heša (8 B)
    public static int Size => 20;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-35)
    public static int HashBits => 128;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-35)
    // bity 0 až 63 z Hash, 64 až 127 z HashHigh; posun ulong sa berie modulo 64, preto odčítanie
    public int GetHashBit(int index) => index < 64 ? (int)((Hash >> index) & 1) : (int)((HashHigh >> (index - 64)) & 1);

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-14)
    public bool HasSameKey(FixedHashRecord other) => Key == other.Key;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-14, AI-35)
    public void WriteTo(Span<byte> destination)
    {
        BitConverter.TryWriteBytes(destination, Key);
        BitConverter.TryWriteBytes(destination.Slice(4), Hash);
        BitConverter.TryWriteBytes(destination.Slice(12), HashHigh);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-14, AI-35)
    public static FixedHashRecord ReadFrom(ReadOnlySpan<byte> source) =>
        new FixedHashRecord(BitConverter.ToInt32(source), BitConverter.ToUInt64(source.Slice(4)), BitConverter.ToUInt64(source.Slice(12)));

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-13, AI-35)
    public override string ToString() => $"FixedHashRecord: Key={Key}, Hash={Hash}, HashHigh={HashHigh}";
}
