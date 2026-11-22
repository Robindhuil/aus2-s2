using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using Aus2.S2.Records;
using Aus2.S2.Storage;
using Aus2.S2.Trie;

// tester potrebuje čítať bloky a bity pri úplnej kontrole štruktúry
[assembly: InternalsVisibleTo("Aus2.S2.Tester")]

namespace Aus2.S2;

public sealed class DynamicHashFile<T> : IDisposable where T : class, IRecord<T>
{
    public const int HashBits = 64;
    private const int MinDumpBits = 8;

    private readonly BlockFile _file;
    private readonly byte[] _buffer;
    private TrieNode _root;

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2)
    public DynamicHashFile(string path, int blockingFactor)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(blockingFactor, 1);
        BlockingFactor = blockingFactor;
        int blockSize = Block<T>.SizeInBytes(blockingFactor);
        _file = new BlockFile(path, blockSize);
        _buffer = new byte[blockSize];
        _root = new ExternalNode(null);
    }

    public int BlockingFactor { get; }
    public long Count { get; private set; }
    public long Reads => _file.Reads;
    public long Writes => _file.Writes;
    public int BlockCount => _file.BlockCount;
    public int BlockSize => _file.BlockSize;
    public long FileLength => _file.Length;
    public TrieNode Root => _root;

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-9, AI-10, AI-13)
    public bool Insert(T record)
    {
        ulong hash = record.GetHash();
        var (node, depth) = FindExternal(hash);

        if (node.BlockIndex == BlockFile.NoBlock)
        {
            int newIndex = _file.Allocate();
            Block<T> newBlock = new Block<T>(BlockingFactor);
            newBlock.Add(record);
            WriteBlock(newIndex, newBlock);
            node.BlockIndex = newIndex;
            node.RecordCount = 1;
            Count++;
            return true;
        }

        Block<T> block = ReadBlock(node.BlockIndex);

        if (block.FindByKey(record) != null)
        {
            return false;
        }

        if (block.ValidCount < BlockingFactor)
        {
            block.Add(record);
            WriteBlock(node.BlockIndex, block);
            node.RecordCount++;
            Count++;
            return true;
        }

        SplitAndInsert(node, depth, block, record);
        return true;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-6, AI-7)
    public T? Find(T key)
    {
        ulong hash = key.GetHash();
        var (node, depth) = FindExternal(hash);

        if (node.BlockIndex == BlockFile.NoBlock)
        {
            return null;
        }

        Block<T> block = ReadBlock(node.BlockIndex);
        return block.FindByKey(key);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-12)
    // sekvenčný výpis hlavičky, trie a všetkých blokov súboru; stojí BlockCount čítaní
    public void Dump(TextWriter output)
    {
        var (internalCount, externalCount, maxDepth) = GetTrieStats();

        output.WriteLine("=== hlavička ===");
        output.WriteLine($"f={BlockingFactor}  záznam={T.Size} B  blok={BlockSize} B  blokov={BlockCount}  " +
                         $"záznamov={Count}  hĺbka D={maxDepth}  L={HashBits}");
        output.WriteLine($"trie: interných={internalCount}  externých={externalCount}");

        DumpTrie(output, maxDepth);
        DumpBlocks(output, Math.Max(maxDepth, MinDumpBits));
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-12)
    // počty vrcholov a hĺbka súboru, zásobník namiesto rekurzie
    private (int InternalCount, int ExternalCount, int MaxDepth) GetTrieStats()
    {
        int internalCount = 0;
        int externalCount = 0;
        int maxDepth = 0;
        Stack<(TrieNode Node, int Depth)> stack = new Stack<(TrieNode Node, int Depth)>();
        stack.Push((_root, 0));

        while (stack.Count > 0)
        {
            var (node, depth) = stack.Pop();
            if (node is InternalNode internalNode)
            {
                internalCount++;
                stack.Push((internalNode.Right, depth + 1));
                stack.Push((internalNode.Left, depth + 1));
            }
            else
            {
                externalCount++;
                maxDepth = Math.Max(maxDepth, depth);
            }
        }

        return (internalCount, externalCount, maxDepth);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-12)
    // trie v preorder: najprv vrchol, potom ľavý a pravý podstrom
    private void DumpTrie(TextWriter output, int maxDepth)
    {
        output.WriteLine("=== trie (preorder) ===");
        int width = Math.Max(maxDepth, 1);
        Stack<(TrieNode Node, string Prefix)> stack = new Stack<(TrieNode Node, string Prefix)>();
        stack.Push((_root, ""));

        while (stack.Count > 0)
        {
            var (node, prefix) = stack.Pop();
            string label = (prefix.Length == 0 ? "ε" : prefix).PadRight(width);

            if (node is InternalNode internalNode)
            {
                output.WriteLine($"{label}  interný");
                stack.Push((internalNode.Right, prefix + "1"));
                stack.Push((internalNode.Left, prefix + "0"));
            }
            else
            {
                ExternalNode external = (ExternalNode)node;
                string blockText = external.BlockIndex == BlockFile.NoBlock ? "žiadny" : external.BlockIndex.ToString();
                output.WriteLine($"{label}  externý  blok={blockText}  počet={external.RecordCount}");
            }
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-12)
    // bloky po poradí v súbore, aby bolo vidno aj blok, na ktorý nič neukazuje
    private void DumpBlocks(TextWriter output, int bitsToShow)
    {
        output.WriteLine("=== súbor (bloky po poradí) ===");

        for (int index = 0; index < BlockCount; index++)
        {
            Block<T> block = ReadBlock(index);
            output.WriteLine($"blok {index} @{(long)index * BlockSize}  platných={block.ValidCount}  " +
                             $"NextFree={block.NextFree}  PrevFree={block.PrevFree}");

            for (int slot = 0; slot < block.BlockingFactor; slot++)
            {
                if (slot < block.ValidCount)
                {
                    T record = block.GetRecord(slot);
                    output.WriteLine($"   [{slot}] {record}  bity {FormatBits(record.GetHash(), bitsToShow)}");
                }
                else
                {
                    output.WriteLine($"   [{slot}] (neplatný)");
                }
            }
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-12)
    // bity v poradí, v akom ich číta trie
    private static string FormatBits(ulong hash, int count)
    {
        int shown = Math.Min(count, HashBits);
        StringBuilder text = new StringBuilder(shown + 1);
        for (int i = 0; i < shown; i++)
        {
            text.Append(GetBit(hash, i));
        }
        if (shown < HashBits)
        {
            text.Append('…');
        }
        return text.ToString();
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-6, AI-12)
    internal static int GetBit(ulong hash, int index)
    {
        return (int)((hash >> index) & 1);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-6)
    private (ExternalNode Node, int Depth) FindExternal(ulong hash)
    {
        TrieNode current = _root;
        int depth = 0;

        while (current is InternalNode internalNode)
        {
            int bit = GetBit(hash, depth);
            depth++;

            if (bit == 0)
            {
                current = internalNode.Left;
            }
            else
            {
                current = internalNode.Right;
            }
        }

        return ((ExternalNode)current, depth);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-6, AI-12)
    internal Block<T> ReadBlock(int index)
    {
        _file.ReadBlock(index, _buffer);
        Block<T> block = new Block<T>(BlockingFactor);
        block.ReadFrom(_buffer);
        return block;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-6)
    private void WriteBlock(int index, Block<T> block)
    {
        block.WriteTo(_buffer);
        _file.WriteBlock(index, _buffer);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-9, AI-10, AI-13)
    private void SplitAndInsert(ExternalNode node, int depth, Block<T> fullBlock, T record)
    {
        ulong recHash = record.GetHash();
        bool allSameHash = true;
        for (int i = 0; i < fullBlock.ValidCount; i++)
        {
            if (fullBlock.GetRecord(i).GetHash() != recHash)
            {
                allSameHash = false;
                break;
            }
        }

        if (allSameHash)
        {
            throw new InvalidOperationException("Kolízia: záznamy majú rovnaký heš.");
        }

        List<T> allRecords = new List<T>();
        for (int i = 0; i < fullBlock.ValidCount; i++)
        {
            allRecords.Add(fullBlock.GetRecord(i));
        }
        allRecords.Add(record);

        InternalNode topInternal = new InternalNode(node.Parent);
        InternalNode currentInternal = topInternal;
        int currentDepth = depth;

        while (true)
        {
            List<T> leftList = new List<T>();
            List<T> rightList = new List<T>();

            foreach (var r in allRecords)
            {
                int bit = GetBit(r.GetHash(), currentDepth);
                if (bit == 0)
                {
                    leftList.Add(r);
                }
                else
                {
                    rightList.Add(r);
                }
            }

            if (leftList.Count > BlockingFactor)
            {
                ExternalNode emptyRight = new ExternalNode(currentInternal);
                emptyRight.BlockIndex = BlockFile.NoBlock;
                emptyRight.RecordCount = 0;
                currentInternal.Right = emptyRight;

                InternalNode nextInternal = new InternalNode(currentInternal);
                currentInternal.Left = nextInternal;
                currentInternal = nextInternal;
                currentDepth++;
                allRecords = leftList;
            }
            else if (rightList.Count > BlockingFactor)
            {
                ExternalNode emptyLeft = new ExternalNode(currentInternal);
                emptyLeft.BlockIndex = BlockFile.NoBlock;
                emptyLeft.RecordCount = 0;
                currentInternal.Left = emptyLeft;

                InternalNode nextInternal = new InternalNode(currentInternal);
                currentInternal.Right = nextInternal;
                currentInternal = nextInternal;
                currentDepth++;
                allRecords = rightList;
            }
            else
            {
                // najprv nový blok: ak zápis zlyhá, pôvodný blok ostane nedotknutý
                ExternalNode rightNode = new ExternalNode(currentInternal);
                if (rightList.Count > 0)
                {
                    rightNode.BlockIndex = _file.Allocate();
                    Block<T> b = new Block<T>(BlockingFactor);
                    foreach (var r in rightList) b.Add(r);
                    rightNode.RecordCount = rightList.Count;
                    WriteBlock(rightNode.BlockIndex, b);
                }
                else
                {
                    rightNode.BlockIndex = BlockFile.NoBlock;
                    rightNode.RecordCount = 0;
                }

                ExternalNode leftNode = new ExternalNode(currentInternal);
                if (leftList.Count > 0)
                {
                    leftNode.BlockIndex = node.BlockIndex;
                    Block<T> b = new Block<T>(BlockingFactor);
                    foreach (var r in leftList) b.Add(r);
                    leftNode.RecordCount = leftList.Count;
                    WriteBlock(leftNode.BlockIndex, b);
                }
                else
                {
                    leftNode.BlockIndex = BlockFile.NoBlock;
                    leftNode.RecordCount = 0;
                }

                currentInternal.Left = leftNode;
                currentInternal.Right = rightNode;
                break;
            }
        }

        ReplaceNode(node, topInternal);
        Count++;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-9, AI-10)
    private void ReplaceNode(ExternalNode oldNode, InternalNode newNode)
    {
        newNode.Parent = oldNode.Parent;
        if (oldNode.Parent == null)
        {
            _root = newNode;
        }
        else
        {
            if (oldNode.Parent.Left == oldNode)
            {
                oldNode.Parent.Left = newNode;
            }
            else
            {
                oldNode.Parent.Right = newNode;
            }
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2)
    public void Dispose() => _file.Dispose();
}
