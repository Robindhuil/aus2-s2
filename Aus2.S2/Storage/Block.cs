using System;
using System.IO;
using Aus2.S2.Records;

namespace Aus2.S2.Storage;

public sealed class Block<T> where T : class, IRecord<T>
{
    // v hlavičke bloku je len ValidCount
    public const int HeaderSize = sizeof(int);

    private readonly T?[] _records;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2)
    public Block(int blockingFactor)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(blockingFactor, 1);
        _records = new T?[blockingFactor];
    }

    public int BlockingFactor => _records.Length;
    public int ValidCount { get; private set; }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2)
    public static int SizeInBytes(int blockingFactor) => HeaderSize + blockingFactor * T.Size;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-4)
    public T GetRecord(int index)
    {
        if (index < 0 || index >= ValidCount)
        {
            throw new IndexOutOfRangeException("Index mimo platných záznamov: " + index);
        }
        return _records[index]!;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-4)
    public void Add(T record)
    {
        if (ValidCount >= BlockingFactor)
        {
            throw new InvalidOperationException("Blok je plný!");
        }
        _records[ValidCount] = record;
        ValidCount++;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-4)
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

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-17, AI-18, AI-19)
    // odoberie záznam s kľúčom a vráti ho; null, ak v bloku nie je
    public T? Remove(T key)
    {
        for (int i = 0; i < ValidCount; i++)
        {
            if (_records[i] != null && _records[i]!.HasSameKey(key))
            {
                T removed = _records[i]!;
                _records[i] = _records[ValidCount - 1];
                _records[ValidCount - 1] = null;
                ValidCount--;
                return removed;
            }
        }
        return null;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-50)
    // nahradí záznam s rovnakým kľúčom; false, ak v bloku nie je
    public bool Replace(T record)
    {
        for (int i = 0; i < ValidCount; i++)
        {
            if (_records[i] != null && _records[i]!.HasSameKey(record))
            {
                _records[i] = record;
                return true;
            }
        }
        return false;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-4, AI-5, AI-13, AI-27)
    public void WriteTo(Span<byte> destination)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(destination.Length, SizeInBytes(BlockingFactor));

        BitConverter.TryWriteBytes(destination, ValidCount);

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

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-4, AI-5, AI-13, AI-27)
    public void ReadFrom(ReadOnlySpan<byte> source)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(source.Length, SizeInBytes(BlockingFactor));

        int validCount = BitConverter.ToInt32(source);
        if (validCount < 0 || validCount > BlockingFactor)
        {
            throw new InvalidDataException("Poškodený blok: ValidCount = " + validCount + ", f = " + BlockingFactor);
        }

        ValidCount = validCount;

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
