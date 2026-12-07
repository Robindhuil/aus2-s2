using System;
using Aus2.S2.Records;

namespace Aus2.S2.Tester.Records;

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2)
public sealed class IntRecord(int key, int value) : IRecord<IntRecord>
{
    public int Key { get; } = key;
    public int Value { get; } = value;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-4)
    public static int Size => 8;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-35)
    // heš sú bity kľúča; dva rôzne int sa líšia niekde v týchto 32 bitoch
    public static int HashBits => 32;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-35)
    public int GetHashBit(int index) => (Key >> index) & 1;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-4)
    public bool HasSameKey(IntRecord other)
    {
        if (other == null)
        {
            return false;
        }
        return this.Key == other.Key;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-4, AI-13)
    public void WriteTo(Span<byte> destination)
    {
        BitConverter.TryWriteBytes(destination, Key);
        BitConverter.TryWriteBytes(destination.Slice(4), Value);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-4, AI-13)
    public static IntRecord ReadFrom(ReadOnlySpan<byte> source)
    {
        int k = BitConverter.ToInt32(source);
        int v = BitConverter.ToInt32(source.Slice(4));

        return new IntRecord(k, v);
    }

    public override string ToString()
    {
        return "IntRecord: Key=" + Key + ", Value=" + Value;
    }
}
