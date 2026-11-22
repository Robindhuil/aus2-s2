using System;
using System.IO;
using Aus2.S2.Records;

namespace Aus2.S2.Storage;

public sealed class Block<T> where T : class, IRecord<T>
{
    public const int HeaderSize = 12;

    private readonly T?[] _records;

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2)
    public Block(int blockingFactor)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(blockingFactor, 1);
        _records = new T?[blockingFactor];
    }

    public int BlockingFactor => _records.Length;
    public int ValidCount { get; private set; }
    public int NextFree { get; set; } = BlockFile.NoBlock;
    public int PrevFree { get; set; } = BlockFile.NoBlock;

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2)
    public static int SizeInBytes(int blockingFactor) => HeaderSize + blockingFactor * T.Size;

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-4)
    public T GetRecord(int index)
    {
        if (index < 0 || index >= ValidCount)
        {
            throw new IndexOutOfRangeException("Index mimo platných záznamov: " + index);
        }
        return _records[index]!;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-4)
    public void Add(T record)
    {
        if (ValidCount >= BlockingFactor)
        {
            throw new InvalidOperationException("Blok je plný!");
        }
        _records[ValidCount] = record;
        ValidCount++;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-4)
    public T? FindByKey(T key)
    {
        for (int i = 0; i < ValidCount; i++)
        {
            if (_records[i] != null && _records[i]!.HasSameKey(key))
            {
                return _records[i];
            }
        }
        return null;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-4)
    public void Clear()
    {
        for (int i = 0; i < BlockingFactor; i++)
        {
            _records[i] = null;
        }
        ValidCount = 0;
        NextFree = BlockFile.NoBlock;
        PrevFree = BlockFile.NoBlock;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-4, AI-5, AI-13)
    public void WriteTo(Span<byte> destination)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(destination.Length, SizeInBytes(BlockingFactor));

        BitConverter.TryWriteBytes(destination, ValidCount);
        BitConverter.TryWriteBytes(destination.Slice(4), NextFree);
        BitConverter.TryWriteBytes(destination.Slice(8), PrevFree);

        int offset = HeaderSize;

        for (int i = 0; i < BlockingFactor; i++)
        {
            if (i < ValidCount)
            {
                _records[i]!.WriteTo(destination.Slice(offset, T.Size));
            }
            else
            {
                destination.Slice(offset, T.Size).Clear();
            }
            offset += T.Size;
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-4, AI-5, AI-13)
    public void ReadFrom(ReadOnlySpan<byte> source)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(source.Length, SizeInBytes(BlockingFactor));

        int validCount = BitConverter.ToInt32(source);
        if (validCount < 0 || validCount > BlockingFactor)
        {
            throw new InvalidDataException("Poškodený blok: ValidCount = " + validCount + ", f = " + BlockingFactor);
        }

        ValidCount = validCount;
        NextFree = BitConverter.ToInt32(source.Slice(4));
        PrevFree = BitConverter.ToInt32(source.Slice(8));

        int offset = HeaderSize;

        for (int i = 0; i < ValidCount; i++)
        {
            _records[i] = T.ReadFrom(source.Slice(offset, T.Size));
            offset += T.Size;
        }

        for (int i = ValidCount; i < BlockingFactor; i++)
        {
            _records[i] = null;
        }
    }
}
