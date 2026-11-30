using Aus2.S2.Records;

namespace Aus2.S2.Tester.Records;

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12)
// záznam so zámerne zlým hešom (len 3 bity), aby v teste vznikali kolízie
public sealed class BadHashRecord(int key, int value) : IRecord<BadHashRecord>
{
    public int Key { get; } = key;
    public int Value { get; } = value;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12)
    public static int Size => 8;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12)
    public ulong GetHash() => (ulong)(Key & 7);

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12)
    public bool HasSameKey(BadHashRecord other) => Key == other.Key;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12)
    public void WriteTo(Span<byte> destination)
    {
        BitConverter.TryWriteBytes(destination, Key);
        BitConverter.TryWriteBytes(destination[4..], Value);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12)
    public static BadHashRecord ReadFrom(ReadOnlySpan<byte> source) =>
        new BadHashRecord(BitConverter.ToInt32(source), BitConverter.ToInt32(source[4..]));

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12)
    public override string ToString() => $"BadHashRecord: Key={Key}, Value={Value}";
}
