using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using Aus2.S2.Records;
using Aus2.S2.Storage;
using Aus2.S2.Trie;

// tester potrebuje čítať bloky a evidenciu voľných blokov pri úplnej kontrole štruktúry
[assembly: InternalsVisibleTo("Aus2.S2.Tester")]

namespace Aus2.S2;

public sealed class DynamicHashFile<T> : IDisposable where T : class, IRecord<T>
{
    private const int MinDumpBits = 8;

    private readonly BlockFile _file;
    private readonly byte[] _buffer;
    private TrieNode _root;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-50, AI-52)
    // maxSameHash: najviac k záznamov s rovnakým celým hešom, 1 ≤ k ≤ f; null = bez limitu, kolízia skončí výnimkou
    // directBlocks: priame hešovanie s M blokmi vopred, adresa = heš mod M; null = dynamické hešovanie cez trie
    public DynamicHashFile(string path, int blockingFactor, int? maxSameHash = null, int? directBlocks = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(blockingFactor, 1);
        if (maxSameHash != null && (maxSameHash < 1 || maxSameHash > blockingFactor))
        {
            throw new ArgumentOutOfRangeException(nameof(maxSameHash), "Limit rovnakých hešov musí byť od 1 po f = " + blockingFactor);
        }
        BlockingFactor = blockingFactor;
        MaxSameHash = maxSameHash;
        int blockSize = Block<T>.SizeInBytes(blockingFactor);
        _file = new BlockFile(path, blockSize);
        _buffer = new byte[blockSize];
        _root = new ExternalNode(null);

        // Kód vytvorený s pomocou AI
        DirectBlocks = directBlocks;
        if (directBlocks != null)
        {
            Block<T> empty = new Block<T>(blockingFactor);
            for (int i = 0; i < directBlocks; i++)
            {
                WriteBlock(_file.Allocate(), empty);
            }
        }
    }

    public int? DirectBlocks { get; }
    public int BlockingFactor { get; }
    public int? MaxSameHash { get; }
    public long Count { get; private set; }
    public long Reads => _file.Reads;
    public long Writes => _file.Writes;
    public int BlockCount => _file.BlockCount;
    public int FreeCount => _file.FreeCount;
    public int BlockSize => _file.BlockSize;
    public long FileLength => _file.Length;
    public TrieNode Root => _root;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-9, AI-10, AI-13, AI-37, AI-50, AI-52)
    // false: kľúč už v súbore je, alebo je naplnený limit MaxSameHash
    public bool Insert(T record)
    {
        if (DirectBlocks != null)
        {
            return DirectInsert(record);
        }

        var (node, depth) = FindExternal(record);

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

        // záznamy s rovnakým celým hešom majú rovnakú cestu v trie, sú teda všetky v tomto bloku
        if (MaxSameHash != null)
        {
            int sameCount = 0;
            for (int i = 0; i < block.ValidCount; i++)
            {
                if (SameHash(block.GetRecord(i), record))
                {
                    sameCount++;
                }
            }
            if (sameCount >= MaxSameHash)
            {
                return false;
            }
        }

        if (node.RecordCount < BlockingFactor)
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

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-6, AI-7, AI-37)
    public T? Find(T key)
    {
        if (DirectBlocks != null)
        {
            return DirectFind(key);
        }

        var (node, depth) = FindExternal(key);

        if (node.RecordCount == 0)
        {
            return null;
        }

        Block<T> block = ReadBlock(node.BlockIndex);
        return block.FindByKey(key);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-50, AI-52)
    // všetky záznamy s rovnakým celým hešom ako vzor; sú v jednom liste, preto najviac 1 čítanie
    public List<T> FindAll(T probe)
    {
        List<T> result = new List<T>();
        var (node, _) = FindExternal(probe);
        if (node.RecordCount == 0)
        {
            return result;
        }

        Block<T> block = ReadBlock(node.BlockIndex);
        for (int i = 0; i < block.ValidCount; i++)
        {
            // v bloku sú aj záznamy s iným hešom, ktoré majú len rovnaký prefix
            if (SameHash(block.GetRecord(i), probe))
            {
                result.Add(block.GetRecord(i));
            }
        }
        return result;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-50, AI-52)
    // nahradí záznam s rovnakým kľúčom; volajúci nesmie meniť polia, z ktorých sa počíta heš
    // nenájdený: 0 alebo 1 čítanie, 0 zápisov; nájdený: 1 čítanie, 1 zápis
    public bool Update(T record)
    {
        var (node, _) = FindExternal(record);
        if (node.RecordCount == 0)
        {
            return false;
        }

        Block<T> block = ReadBlock(node.BlockIndex);
        if (!block.Replace(record))
        {
            return false;
        }

        WriteBlock(node.BlockIndex, block);
        return true;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-50, AI-52)
    // všetky záznamy po blokoch v poradí v súbore, 1 čítanie na obsadený blok; počas prechodu sa súbor nesmie meniť
    public IEnumerable<T> GetAll()
    {
        for (int index = 0; index < BlockCount; index++)
        {
            // vo voľnom bloku sú na disku zvyšky vymazaných záznamov
            if (IsFree(index))
            {
                continue;
            }

            Block<T> block = ReadBlock(index);
            for (int i = 0; i < block.ValidCount; i++)
            {
                yield return block.GetRecord(i);
            }
        }
    }

    // prepíše voľné bloky prázdnym blokom, aby na disku ostali len platné záznamy a súbor sa dal načítať cez ReadRecords
    // volá sa pri zatvorení; počas operácií sa voľný blok nezapisuje, cena operácií sa nemení
    public void ClearFreeBlocks()
    {
        Block<T> empty = new Block<T>(BlockingFactor);
        for (int index = 0; index < BlockCount; index++)
        {
            if (IsFree(index))
            {
                WriteBlock(index, empty);
            }
        }
    }

    // všetky záznamy zo súboru po blokoch, bez trie a bez evidencie voľných blokov; voľné bloky musia byť prázdne (ClearFreeBlocks)
    public static IEnumerable<T> ReadRecords(string path, int blockingFactor)
    {
        byte[] buffer = new byte[Block<T>.SizeInBytes(blockingFactor)];
        using FileStream stream = File.OpenRead(path);
        if (stream.Length % buffer.Length != 0)
        {
            throw new InvalidDataException("Dĺžka súboru nie je násobkom veľkosti bloku " + buffer.Length + " B, blokovací faktor nesedí so súborom.");
        }
        Block<T> block = new Block<T>(blockingFactor);
        while (stream.Position < stream.Length)
        {
            stream.ReadExactly(buffer);
            block.ReadFrom(buffer);
            for (int i = 0; i < block.ValidCount; i++)
            {
                yield return block.GetRecord(i);
            }
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-16, AI-17, AI-23, AI-37)
    // vymaže záznam s kľúčom a vráti ho; null, ak v súbore nie je. Najviac 2 čítania a 1 zápis
    public T? Delete(T key)
    {
        var (node, _) = FindExternal(key);

        if (node.RecordCount == 0)
        {
            return null;
        }

        Block<T> block = ReadBlock(node.BlockIndex);
        T? removed = block.Remove(key);

        if (removed == null)
        {
            return null;
        }

        MergeAndStore(node, block);
        Count--;
        return removed;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-12, AI-26, AI-37)
    // sekvenčný výpis hlavičky, trie a všetkých blokov súboru; stojí jedno čítanie na každý obsadený blok
    public void Dump(TextWriter output)
    {
        var (internalCount, externalCount, maxDepth) = GetTrieStats();

        output.WriteLine("=== hlavička ===");
        output.WriteLine($"f={BlockingFactor}  záznam={T.Size} B  blok={BlockSize} B  blokov={BlockCount}  voľných={FreeCount}  " +
                         $"záznamov={Count}  hĺbka D={maxDepth}  L={T.HashBits}");
        output.WriteLine($"trie: interných={internalCount}  externých={externalCount}");

        DumpTrie(output, maxDepth);
        DumpBlocks(output, Math.Max(maxDepth, MinDumpBits));
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12, AI-62)
    // počty vrcholov a hĺbka súboru, zásobník namiesto rekurzie
    // zásobník je lineárny zoznam (koniec zoznamu = vrch), iné hotové údajové štruktúry pravidlá predmetu nepovoľujú
    private (int InternalCount, int ExternalCount, int MaxDepth) GetTrieStats()
    {
        int internalCount = 0;
        int externalCount = 0;
        int maxDepth = 0;
        List<(TrieNode Node, int Depth)> stack = new List<(TrieNode Node, int Depth)>();
        stack.Add((_root, 0));

        while (stack.Count > 0)
        {
            var (node, depth) = stack[^1];
            stack.RemoveAt(stack.Count - 1);
            if (node is InternalNode internalNode)
            {
                internalCount++;
                stack.Add((internalNode.Right, depth + 1));
                stack.Add((internalNode.Left, depth + 1));
            }
            else
            {
                externalCount++;
                maxDepth = Math.Max(maxDepth, depth);
            }
        }

        return (internalCount, externalCount, maxDepth);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12, AI-62)
    // trie v preorder: najprv vrchol, potom ľavý a pravý podstrom; zásobník je lineárny zoznam
    private void DumpTrie(TextWriter output, int maxDepth)
    {
        output.WriteLine("=== trie (preorder) ===");
        int width = Math.Max(maxDepth, 1);
        List<(TrieNode Node, string Prefix)> stack = new List<(TrieNode Node, string Prefix)>();
        stack.Add((_root, ""));

        while (stack.Count > 0)
        {
            var (node, prefix) = stack[^1];
            stack.RemoveAt(stack.Count - 1);
            string label = (prefix.Length == 0 ? "ε" : prefix).PadRight(width);

            if (node is InternalNode internalNode)
            {
                output.WriteLine($"{label}  interný");
                stack.Add((internalNode.Right, prefix + "1"));
                stack.Add((internalNode.Left, prefix + "0"));
            }
            else
            {
                ExternalNode external = (ExternalNode)node;
                string blockText = external.BlockIndex == BlockFile.NoBlock ? "žiadny" : external.BlockIndex.ToString();
                output.WriteLine($"{label}  externý  blok={blockText}  počet={external.RecordCount}");
            }
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12, AI-26, AI-27, AI-37)
    // bloky po poradí v súbore, aby bolo vidno aj blok, na ktorý nič neukazuje
    private void DumpBlocks(TextWriter output, int bitsToShow)
    {
        output.WriteLine("=== súbor (bloky po poradí) ===");

        for (int index = 0; index < BlockCount; index++)
        {
            // vo voľnom bloku sú na disku zvyšky starých záznamov, voľný je podľa evidencie v RAM
            if (IsFree(index))
            {
                output.WriteLine($"blok {index} @{(long)index * BlockSize}  voľný");
                continue;
            }

            Block<T> block = ReadBlock(index);
            output.WriteLine($"blok {index} @{(long)index * BlockSize}  platných={block.ValidCount}");

            for (int slot = 0; slot < block.BlockingFactor; slot++)
            {
                if (slot < block.ValidCount)
                {
                    T record = block.GetRecord(slot);
                    output.WriteLine($"   [{slot}] {record}  bity {FormatBits(record, bitsToShow)}");
                }
                else
                {
                    output.WriteLine($"   [{slot}] (neplatný)");
                }
            }
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12, AI-37)
    // bity v poradí, v akom ich číta trie
    private static string FormatBits(T record, int count)
    {
        int shown = Math.Min(count, T.HashBits);
        StringBuilder text = new StringBuilder(shown + 1);
        for (int i = 0; i < shown; i++)
        {
            text.Append(record.GetHashBit(i));
        }
        if (shown < T.HashBits)
        {
            text.Append('…');
        }
        return text.ToString();
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-23)
    internal bool IsFree(int blockIndex) => _file.IsFree(blockIndex);

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-6, AI-37)
    private (ExternalNode Node, int Depth) FindExternal(T record)
    {
        TrieNode current = _root;
        int depth = 0;

        while (current is InternalNode internalNode)
        {
            int bit = record.GetHashBit(depth);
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

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-6, AI-12)
    internal Block<T> ReadBlock(int index)
    {
        _file.ReadBlock(index, _buffer);
        Block<T> block = new Block<T>(BlockingFactor);
        block.ReadFrom(_buffer);
        return block;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-6)
    private void WriteBlock(int index, Block<T> block)
    {
        block.WriteTo(_buffer);
        _file.WriteBlock(index, _buffer);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-37)
    // zhoda celého hešu, všetkých T.HashBits bitov
    private static bool SameHash(T a, T b)
    {
        for (int i = 0; i < T.HashBits; i++)
        {
            if (a.GetHashBit(i) != b.GetHashBit(i))
            {
                return false;
            }
        }
        return true;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-9, AI-10, AI-13, AI-37)
    private void SplitAndInsert(ExternalNode node, int depth, Block<T> fullBlock, T record)
    {
        bool allSameHash = true;
        for (int i = 0; i < fullBlock.ValidCount; i++)
        {
            if (!SameHash(fullBlock.GetRecord(i), record))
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
                int bit = r.GetHashBit(currentDepth);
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

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-16, AI-17, AI-24, AI-25, AI-28)
    // zlúči list s bratom, kým sa to dá, uloží výsledok a uvoľní nepotrebný blok
    // block je blok listu node už bez zmazaného záznamu; node má ešte pôvodný RecordCount
    private void MergeAndStore(ExternalNode node, Block<T> block)
    {
        TrieNode top = node;                             // vrchol, ktorý sa nahradí výsledným listom
        int count = block.ValidCount;                    // počet záznamov vo výslednom liste
        int keptIndex = node.BlockIndex;                 // blok, ktorý listu ostane
        int freedIndex = BlockFile.NoBlock;              // blok na uvoľnenie, vždy najviac jeden
        bool mustWrite = count > 0;                      // či treba block zapísať

        if (count == 0)
        {
            freedIndex = keptIndex;
            keptIndex = BlockFile.NoBlock;
        }

        while (true)
        {
            ExternalNode? sibling = GetExternalSibling(top);
            if (sibling == null || count + sibling.RecordCount > BlockingFactor)
            {
                break;
            }

            if (count > 0 && sibling.RecordCount > 0)
            {
                Block<T> siblingBlock = ReadBlock(sibling.BlockIndex);
                for (int i = 0; i < siblingBlock.ValidCount; i++)
                {
                    block.Add(siblingBlock.GetRecord(i));
                }

                freedIndex = Math.Max(keptIndex, sibling.BlockIndex);
                keptIndex = Math.Min(keptIndex, sibling.BlockIndex);
            }
            else if (count == 0)
            {
                keptIndex = sibling.BlockIndex;
            }

            count += sibling.RecordCount;
            top = top.Parent!;
        }

        // zápis pred zmenou trie: ak zlyhá, trie aj blok brata ostanú nedotknuté
        if (mustWrite)
        {
            WriteBlock(keptIndex, block);
        }

        if (top == node)
        {
            node.RecordCount = count;
            node.BlockIndex = keptIndex;
        }
        else
        {
            ExternalNode merged = new ExternalNode(top.Parent)
            {
                RecordCount = count,
                BlockIndex = keptIndex
            };
            ReplaceNode(top, merged);
        }

        if (freedIndex != BlockFile.NoBlock)
        {
            _file.Free(freedIndex);
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-17, AI-23)
    // brat vrcholu, ak je externý; null pri koreni alebo internom bratovi
    private static ExternalNode? GetExternalSibling(TrieNode node)
    {
        if (node.Parent == null)
        {
            return null;
        }

        TrieNode sibling = node.Parent.Left == node ? node.Parent.Right : node.Parent.Left;
        return sibling as ExternalNode;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-9, AI-10, AI-17)
    private void ReplaceNode(TrieNode oldNode, TrieNode newNode)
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

    // Kód vytvorený s pomocou AI
    // priame hešovanie: kolízia (plný blok) sa rieši otvoreným adresovaním, skúša sa ďalší blok
    private bool DirectInsert(T record)
    {
        for (int attempt = 0; attempt < DirectBlocks; attempt++)
        {
            int index = DirectAddress(record, attempt);
            Block<T> block = ReadBlock(index);
            if (block.FindByKey(record) != null)
            {
                return false;
            }
            if (block.ValidCount < BlockingFactor)
            {
                block.Add(record);
                WriteBlock(index, block);
                Count++;
                return true;
            }
        }
        return false;
    }

    // Kód vytvorený s pomocou AI
    // neplný blok znamená, že ďalej sa už nevkladalo
    private T? DirectFind(T key)
    {
        for (int attempt = 0; attempt < DirectBlocks; attempt++)
        {
            Block<T> block = ReadBlock(DirectAddress(key, attempt));
            T? found = block.FindByKey(key);
            if (found != null || block.ValidCount < BlockingFactor)
            {
                return found;
            }
        }
        return null;
    }

    // Kód vytvorený s pomocou AI
    // heš poskladaný z bitov záznamu, adresa = (heš mod M + pokus) mod M
    private int DirectAddress(T record, int attempt)
    {
        ulong hash = 0;
        for (int i = 0; i < Math.Min(T.HashBits, 64); i++)
        {
            hash |= (ulong)record.GetHashBit(i) << i;
        }
        ulong m = (ulong)DirectBlocks!.Value;
        return (int)((hash % m + (ulong)attempt) % m);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2)
    public void Dispose() => _file.Dispose();
}
