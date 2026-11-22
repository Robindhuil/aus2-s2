using System;
using System.IO;

namespace Aus2.S2.Storage;

public sealed class BlockFile : IDisposable
{
    public const int NoBlock = -1;

    private readonly FileStream _stream;

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2)
    public BlockFile(string path, int blockSize)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(blockSize, 1);
        BlockSize = blockSize;
        _stream = new FileStream(path, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None, bufferSize: 0);
    }

    public int BlockSize { get; }
    public int BlockCount { get; private set; }
    public long Reads { get; private set; }
    public long Writes { get; private set; }
    public long Length => _stream.Length;

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-6, AI-7, AI-13)
    public void ReadBlock(int index, Span<byte> buffer)
    {
        CheckAccess(index, buffer.Length);

        long position = (long)index * BlockSize;
        _stream.Seek(position, SeekOrigin.Begin);
        _stream.ReadExactly(buffer);
        Reads++;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-6, AI-7, AI-13)
    public void WriteBlock(int index, ReadOnlySpan<byte> buffer)
    {
        CheckAccess(index, buffer.Length);

        long position = (long)index * BlockSize;
        _stream.Seek(position, SeekOrigin.Begin);
        _stream.Write(buffer);
        _stream.Flush();

        Writes++;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-13)
    // blok musí byť alokovaný a buffer musí mať presne veľkosť bloku
    private void CheckAccess(int index, int bufferLength)
    {
        if (index < 0 || index >= BlockCount)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "Blok " + index + " nie je alokovaný, blokov je " + BlockCount);
        }
        if (bufferLength != BlockSize)
        {
            throw new ArgumentException("Buffer má " + bufferLength + " B, blok má " + BlockSize + " B");
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-6)
    public int Allocate()
    {
        int newIndex = BlockCount;
        BlockCount++;
        return newIndex;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-6, AI-13)
    // TODO (2. časť): uvoľní blok alebo skráti súbor
    public void Free(int index) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2)
    public void Dispose() => _stream.Dispose();
}
