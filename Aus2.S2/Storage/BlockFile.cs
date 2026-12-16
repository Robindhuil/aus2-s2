using System;
using System.IO;
using System.Numerics;

namespace Aus2.S2.Storage;

public sealed class BlockFile : IDisposable
{
    public const int NoBlock = -1;

    private readonly FileStream _stream;

    // evidencia voľných blokov v RAM: bit (index % 64) v prvku (index / 64) je 1, ak je blok voľný
    private readonly List<ulong> _freeBits = new List<ulong>();

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2)
    // open: otvorí existujúci súbor, počet blokov sa zistí z jeho dĺžky
    public BlockFile(string path, int blockSize, bool open = false)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(blockSize, 1);
        BlockSize = blockSize;
        _stream = new FileStream(path, open ? FileMode.Open : FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None, bufferSize: 0);
        BlockCount = (int)(_stream.Length / blockSize);
    }

    public int BlockSize { get; }
    public int BlockCount { get; private set; }
    public int FreeCount { get; private set; }
    public long Reads { get; private set; }
    public long Writes { get; private set; }
    public long Length => _stream.Length;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-6, AI-7, AI-13)
    public void ReadBlock(int index, Span<byte> buffer)
    {
        CheckAccess(index, buffer.Length);

        long position = (long)index * BlockSize;
        _stream.Seek(position, SeekOrigin.Begin);
        _stream.ReadExactly(buffer);
        Reads++;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-6, AI-7, AI-13)
    public void WriteBlock(int index, ReadOnlySpan<byte> buffer)
    {
        CheckAccess(index, buffer.Length);

        long position = (long)index * BlockSize;
        _stream.Seek(position, SeekOrigin.Begin);
        _stream.Write(buffer);
        _stream.Flush();

        Writes++;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-13)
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

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-6, AI-17, AI-20, AI-21)
    public int Allocate()
    {
        if (FreeCount > 0)
        {
            for (int i = 0; i < _freeBits.Count; i++)
            {
                if (_freeBits[i] == 0)
                {
                    continue;
                }

                int bit = BitOperations.TrailingZeroCount(_freeBits[i]);
                int foundIndex = i * 64 + bit;
                SetFree(foundIndex, false);
                FreeCount--;
                return foundIndex;
            }
        }

        int newIndex = BlockCount;
        BlockCount++;
        return newIndex;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-6, AI-13, AI-17, AI-20, AI-21)
    // uvoľní blok; blok na konci skráti súbor. Nestojí žiadny blokový prenos
    public void Free(int index)
    {
        if (index < 0 || index >= BlockCount || IsFree(index))
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        if (index != BlockCount - 1)
        {
            SetFree(index, true);
            FreeCount++;
            return;
        }

        BlockCount--;

        while (BlockCount > 0 && IsFree(BlockCount - 1))
        {
            SetFree(BlockCount - 1, false);
            FreeCount--;
            BlockCount--;
        }

        _stream.SetLength((long)BlockCount * BlockSize);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-17, AI-20, AI-21)
    // index za koncom _freeBits znamená, že blok voľný nie je
    public bool IsFree(int index)
    {
        int wordIndex = index / 64;
        if (wordIndex >= _freeBits.Count)
        {
            return false;
        }
        return (_freeBits[wordIndex] & (1UL << (index % 64))) != 0;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-17, AI-20, AI-21)
    // nastaví alebo zruší bit bloku, podľa potreby predĺži _freeBits
    private void SetFree(int index, bool free)
    {
        int wordIndex = index / 64;
        while (_freeBits.Count <= wordIndex)
        {
            _freeBits.Add(0);
        }

        ulong mask = 1UL << (index % 64);
        if (free)
        {
            _freeBits[wordIndex] |= mask;
        }
        else
        {
            _freeBits[wordIndex] &= ~mask;
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2)
    public void Dispose() => _stream.Dispose();
}
