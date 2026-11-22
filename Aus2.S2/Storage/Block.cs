using Aus2.S2.Records;

namespace Aus2.S2.Storage;

// blok v RAM: hlavička + f miest na záznamy
public sealed class Block<T> where T : class, IRecord<T>
{
    // ValidCount, NextFree, PrevFree po 4 B
    public const int HeaderSize = 12;

    private readonly T?[] _records;

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    public Block(int blockingFactor)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(blockingFactor, 1);
        _records = new T?[blockingFactor];
    }

    public int BlockingFactor => _records.Length;
    public int ValidCount { get; private set; }
    public int NextFree { get; set; } = BlockFile.NoBlock;
    public int PrevFree { get; set; } = BlockFile.NoBlock;

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    public static int SizeInBytes(int blockingFactor) => HeaderSize + blockingFactor * T.Size;

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: vráti platný záznam na pozícii index
    public T GetRecord(int index) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: pridá záznam za posledný platný
    public void Add(T record) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: vráti záznam so zhodným kľúčom alebo null
    public T? FindByKey(T key) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: vyprázdni blok
    public void Clear() => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: zapíše hlavičku a všetkých f miest do bajtov (analýza 3.2)
    public void WriteTo(Span<byte> destination) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: načíta hlavičku a platné záznamy z bajtov
    public void ReadFrom(ReadOnlySpan<byte> source) => throw new NotImplementedException();
}
