using Aus2.S2.Records;
using Aus2.S2.Storage;
using Aus2.S2.Trie;

namespace Aus2.S2.Tester;

// Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-12)
public sealed class CheckFailedException(string message) : Exception(message);

// generátor náhodných operácií nad hešovacím súborom, porovnáva ho s referenčným zoznamom
public sealed class RandomTester<T> where T : class, IRecord<T>
{
    private const int LastOpsCount = 20;
    private const int MaxKeyAttempts = 1000;

    private readonly DynamicHashFile<T> _file;
    private readonly Func<Random, T> _newRecord;
    private readonly int _seed;
    private readonly Random _rnd;
    private readonly List<T> _reference = new List<T>();
    // rovnaký heš môže mať viac kľúčov, preto zoznam
    private readonly Dictionary<ulong, List<T>> _byHash = new Dictionary<ulong, List<T>>();
    private readonly Queue<string> _lastOps = new Queue<string>();
    private readonly byte[] _bytesA = new byte[T.Size];
    private readonly byte[] _bytesB = new byte[T.Size];
    private int _op;

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-12)
    public RandomTester(DynamicHashFile<T> file, Func<Random, T> newRecord, int seed)
    {
        _file = file;
        _newRecord = newRecord;
        _seed = seed;
        _rnd = new Random(seed);
    }

    public int ReferenceCount => _reference.Count;
    public int RejectedCollisions { get; private set; }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-12)
    // náhodne strieda operácie a každých checkEvery operácií skontroluje celú štruktúru
    public void Run(int operations, int checkEvery = 500)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(checkEvery, 1);

        try
        {
            for (_op = 0; _op < operations; _op++)
            {
                int roll = _rnd.Next(100);
                if (_reference.Count == 0 || roll < 50)
                    InsertNew();
                else if (roll < 65)
                    InsertDuplicate();
                else if (roll < 90)
                    FindExisting();
                else
                    FindMissing();

                Require(_file.Count == _reference.Count, $"Count je {_file.Count}, má byť {_reference.Count}");
                if ((_op + 1) % checkEvery == 0)
                    CheckAll();
            }
            CheckAll();
        }
        catch (CheckFailedException e)
        {
            throw new CheckFailedException(Describe(e.Message));
        }
        catch (Exception e)
        {
            throw new CheckFailedException(Describe(e.ToString()));
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-12)
    // nový záznam sa musí vložiť; pri f záznamoch s rovnakým hešom sa musí odmietnuť ako kolízia
    private void InsertNew()
    {
        T? record = NewUnusedRecord();
        if (record == null)
            return;

        ulong hash = record.GetHash();
        bool expectCollision = _byHash.TryGetValue(hash, out List<T>? sameHash)
                               && sameHash.Count >= _file.BlockingFactor;
        Log($"Insert {record}" + (expectCollision ? " (očakávaná kolízia)" : ""));

        long reads = _file.Reads;
        long writes = _file.Writes;
        bool inserted;
        try
        {
            inserted = _file.Insert(record);
        }
        catch (InvalidOperationException) when (expectCollision)
        {
            RejectedCollisions++;
            Require(_file.Reads - reads == 1, "kolízia: má byť presne 1 čítanie");
            Require(_file.Writes == writes, "kolízia nesmie nič zapísať");
            Require(_file.Count == _reference.Count, "kolízia nesmie zmeniť Count");
            Require(_file.Find(record) == null, "odmietnutý záznam sa nesmie nájsť");
            return;
        }

        Require(!expectCollision, "kolízia sa neodmietla výnimkou");
        Require(inserted, "nový záznam sa nevložil");

        long r = _file.Reads - reads;
        long w = _file.Writes - writes;
        Require((r == 0 && w == 1) || (r == 1 && (w == 1 || w == 2)), $"vloženie urobilo {r} čítaní a {w} zápisov");

        _reference.Add(record);
        if (sameHash == null)
        {
            sameHash = new List<T>();
            _byHash[hash] = sameHash;
        }
        sameHash.Add(record);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-12)
    // existujúci kľúč sa nesmie vložiť druhýkrát
    private void InsertDuplicate()
    {
        T record = _reference[_rnd.Next(_reference.Count)];
        Log($"Insert duplicita {record}");

        long reads = _file.Reads;
        long writes = _file.Writes;
        Require(!_file.Insert(record), "duplicitný kľúč sa vložil");
        Require(_file.Reads - reads == 1, "duplicita: má byť presne 1 čítanie");
        Require(_file.Writes == writes, "duplicita nesmie nič zapísať");
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-12)
    // vložený záznam sa musí nájsť so všetkými poľami
    private void FindExisting()
    {
        T record = _reference[_rnd.Next(_reference.Count)];
        Log($"Find {record}");

        long reads = _file.Reads;
        long writes = _file.Writes;
        T? found = _file.Find(record);
        Require(found != null, "vložený záznam sa nenašiel");
        Require(SameData(found!, record), $"nájdený záznam {found} sa líši od {record}");
        Require(_file.Reads - reads == 1, "hľadanie existujúceho: má byť presne 1 čítanie");
        Require(_file.Writes == writes, "hľadanie nesmie nič zapísať");
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-12)
    // neexistujúci kľúč sa nesmie nájsť
    private void FindMissing()
    {
        T? record = NewUnusedRecord();
        if (record == null)
            return;
        Log($"Find neexistujúci {record}");

        long reads = _file.Reads;
        long writes = _file.Writes;
        Require(_file.Find(record) == null, "našiel sa neexistujúci záznam");
        Require(_file.Reads - reads <= 1, "hľadanie: najviac 1 čítanie");
        Require(_file.Writes == writes, "hľadanie nesmie nič zapísať");
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-12)
    // úplná kontrola trie, blokov a veľkosti súboru, zásobník namiesto rekurzie
    private void CheckAll()
    {
        Require(_file.Root.Parent == null, "koreň má otca");

        HashSet<int> usedBlocks = new HashSet<int>();
        HashSet<object> seenRecords = new HashSet<object>(ReferenceEqualityComparer.Instance);
        Stack<(TrieNode Node, int Depth, ulong Path)> stack = new Stack<(TrieNode Node, int Depth, ulong Path)>();
        stack.Push((_file.Root, 0, 0UL));

        while (stack.Count > 0)
        {
            var (node, depth, path) = stack.Pop();

            if (node is InternalNode internalNode)
            {
                Require(depth < DynamicHashFile<T>.HashBits, "interný vrchol v hĺbke L");
                Require(internalNode.Left != null && internalNode.Right != null, "internému vrcholu chýba syn");
                Require(internalNode.Left!.Parent == internalNode, "ľavý syn má zlého otca");
                Require(internalNode.Right!.Parent == internalNode, "pravý syn má zlého otca");
                stack.Push((internalNode.Left, depth + 1, path));
                stack.Push((internalNode.Right, depth + 1, path | (1UL << depth)));
            }
            else
            {
                CheckExternal((ExternalNode)node, depth, path, usedBlocks, seenRecords);
            }
        }

        Require(seenRecords.Count == _reference.Count, $"v súbore je {seenRecords.Count} záznamov, má byť {_reference.Count}");
        Require(_file.Count == _reference.Count, $"Count je {_file.Count}, má byť {_reference.Count}");
        Require(usedBlocks.Count == _file.BlockCount, $"použitých blokov {usedBlocks.Count}, v súbore {_file.BlockCount}");
        Require(_file.FileLength == (long)_file.BlockCount * _file.BlockSize, $"dĺžka súboru {_file.FileLength} nesedí");
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-12)
    private void CheckExternal(ExternalNode node, int depth, ulong path, HashSet<int> usedBlocks, HashSet<object> seenRecords)
    {
        if (node.RecordCount == 0)
        {
            Require(node.BlockIndex == BlockFile.NoBlock, "prázdny externý vrchol má blok");
            return;
        }

        Require(node.BlockIndex != BlockFile.NoBlock, "neprázdny externý vrchol nemá blok");
        Require(node.RecordCount <= _file.BlockingFactor, $"RecordCount {node.RecordCount} je väčší ako f");
        Require(usedBlocks.Add(node.BlockIndex), $"na blok {node.BlockIndex} ukazujú dva vrcholy");

        Block<T> block = _file.ReadBlock(node.BlockIndex);
        Require(block.ValidCount == node.RecordCount, $"blok {node.BlockIndex}: ValidCount {block.ValidCount}, RecordCount {node.RecordCount}");

        for (int i = 0; i < block.ValidCount; i++)
        {
            T record = block.GetRecord(i);
            ulong hash = record.GetHash();
            for (int bit = 0; bit < depth; bit++)
            {
                Require(DynamicHashFile<T>.GetBit(hash, bit) == (int)((path >> bit) & 1),
                    $"záznam {record} je v bloku {node.BlockIndex} so zlým prefixom");
            }

            T? expected = FindInReference(record);
            Require(expected != null, $"záznam {record} v referencii nie je");
            Require(SameData(record, expected!), $"záznam {record} sa líši od {expected}");
            Require(seenRecords.Add(expected!), $"záznam {record} je v súbore dvakrát");
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-12)
    private T? NewUnusedRecord()
    {
        for (int attempt = 0; attempt < MaxKeyAttempts; attempt++)
        {
            T record = _newRecord(_rnd);
            if (FindInReference(record) == null)
                return record;
        }
        return null;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-12)
    private T? FindInReference(T key)
    {
        if (!_byHash.TryGetValue(key.GetHash(), out List<T>? sameHash))
            return null;

        foreach (T record in sameHash)
        {
            if (record.HasSameKey(key))
                return record;
        }
        return null;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-12)
    // zhoda všetkých polí: porovnáva bajty záznamu, funguje pre ľubovoľný typ
    private bool SameData(T a, T b)
    {
        a.WriteTo(_bytesA);
        b.WriteTo(_bytesB);
        return _bytesA.AsSpan().SequenceEqual(_bytesB);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-12)
    private void Log(string operation)
    {
        _lastOps.Enqueue($"#{_op} {operation}");
        if (_lastOps.Count > LastOpsCount)
            _lastOps.Dequeue();
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-12)
    private string Describe(string message) =>
        $"seed {_seed}, operácia #{_op}: {message}\nPosledné operácie:\n  " + string.Join("\n  ", _lastOps);

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-12)
    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new CheckFailedException(message);
    }
}
