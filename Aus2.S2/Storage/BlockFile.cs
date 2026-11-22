namespace Aus2.S2.Storage;

// binárny súbor ako rad rovnako veľkých blokov, počíta blokové prenosy
public sealed class BlockFile : IDisposable
{
    public const int NoBlock = -1;

    private readonly FileStream _stream;

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    public BlockFile(string path, int blockSize)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(blockSize, 1);
        BlockSize = blockSize;
        // CreateNew: kým nie je hotové opätovné otvorenie, existujúci súbor sa neprepíše
        _stream = new FileStream(path, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None, bufferSize: 0);
    }

    public int BlockSize { get; }
    public int BlockCount { get; private set; }
    public long Reads { get; private set; }
    public long Writes { get; private set; }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: prečíta celý blok do buffera a zvýši Reads
    public void ReadBlock(int index, Span<byte> buffer) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: zapíše celý blok z buffera a zvýši Writes
    public void WriteBlock(int index, ReadOnlySpan<byte> buffer) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: vráti index voľného bloku, inak nového na konci súboru (analýza 3.3)
    public int Allocate() => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO (2. časť): uvoľní blok alebo skráti súbor
    public void Free(int index) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    public void Dispose() => _stream.Dispose();
}
