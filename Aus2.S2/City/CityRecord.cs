using System;
using Aus2.S2.Records;

namespace Aus2.S2.City;

// mesto s reťazcovým kľúčom (názov)
// v bajtoch: [dĺžka 1 B + Name 20 znakov · 2 B][Population 4 B] = 45 B
public sealed class CityRecord : IRecord<CityRecord>
{
    public const int MaxNameLength = 20;
    private const int NameSize = 1 + MaxNameLength * sizeof(char);
    private const ulong FnvOffsetBasis = 14695981039346656037UL;
    private const ulong FnvPrime = 1099511628211UL;

    // heš názvu sa počíta raz v konštruktore a na disk sa neukladá
    private readonly ulong _hash;

    public CityRecord(string name, int population)
    {
        Name = FixedText.Check(name, MaxNameLength, nameof(name));
        Population = population;
        _hash = Fnv1a(Name);
    }

    public string Name { get; }
    public int Population { get; }

    public static int Size => NameSize + sizeof(int);

    public static int HashBits => 64;

    public int GetHashBit(int index) => (int)((_hash >> index) & 1);

    public bool HasSameKey(CityRecord other) => string.Equals(Name, other.Name, StringComparison.Ordinal);

    public void WriteTo(Span<byte> destination)
    {
        FixedText.Write(destination.Slice(0, NameSize), Name);
        BitConverter.TryWriteBytes(destination.Slice(NameSize), Population);
    }

    public static CityRecord ReadFrom(ReadOnlySpan<byte> source)
    {
        string name = FixedText.Read(source.Slice(0, NameSize), MaxNameLength);
        int population = BitConverter.ToInt32(source.Slice(NameSize));
        return new CityRecord(name, population);
    }

    public override string ToString() => $"CityRecord: Name={Name}, Population={Population}";

    // FNV-1a 64-bit nad oboma bajtmi každého znaku; string.GetHashCode() sa mení pri každom spustení programu
    private static ulong Fnv1a(string text)
    {
        ulong hash = FnvOffsetBasis;
        foreach (char c in text)
        {
            hash = (hash ^ (byte)c) * FnvPrime;
            hash = (hash ^ (byte)(c >> 8)) * FnvPrime;
        }
        return hash;
    }
}
