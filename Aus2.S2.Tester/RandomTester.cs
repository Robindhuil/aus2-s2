using Aus2.S2.Records;
using Aus2.S2.Storage;
using Aus2.S2.Trie;

namespace Aus2.S2.Tester;

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12)
public sealed class CheckFailedException(string message) : Exception(message);

// generátor náhodných operácií nad hešovacím súborom, porovnáva ho s referenčným zoznamom
public sealed class RandomTester<T> where T : class, IRecord<T>
{
    private const int LastOpsCount = 20;
    private const int MaxKeyAttempts = 1000;
    private const int PhaseCount = 10;

    // váhy v percentách: vlož, vlož duplicitu, nájdi, nájdi neexistujúci, vymaž, vymaž neexistujúci, vymaž a znova vlož
    private static readonly int[] GrowWeights = { 48, 8, 16, 6, 12, 4, 6 };
    private static readonly int[] ShrinkWeights = { 12, 6, 16, 6, 48, 4, 8 };

    private readonly DynamicHashFile<T> _file;
    private readonly Func<Random, T> _newRecord;
    private readonly int _seed;
    private readonly Random _rnd;
    private readonly List<T> _reference = new List<T>();
    // rovnaký heš môže mať viac kľúčov, preto zoznam
    private readonly Dictionary<string, List<T>> _byHash = new Dictionary<string, List<T>>();
    private readonly Queue<string> _lastOps = new Queue<string>();
    private readonly byte[] _bytesA = new byte[T.Size];
    private readonly byte[] _bytesB = new byte[T.Size];
    private int _op;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-12)
    public RandomTester(DynamicHashFile<T> file, Func<Random, T> newRecord, int seed)
    {
        _file = file;
        _newRecord = newRecord;
        _seed = seed;
        _rnd = new Random(seed);
    }

    public int MaxCount { get; private set; }
    public int Deletes { get; private set; }
    public int RejectedCollisions { get; private set; }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-12, AI-22, AI-23)
    // strieda fázy rastu a zmenšovania, nakoniec zmaže všetko; každých checkEvery operácií skontroluje celú štruktúru
    public void Run(int operations, int checkEvery = 500)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(checkEvery, 1);

        try
        {
            int phaseLength = Math.Max(1, operations / PhaseCount);
            for (_op = 0; _op < operations; _op++)
            {
                RunRandomOperation(growing: _op / phaseLength % 2 == 0);
                CheckAfterOperation(checkEvery);
            }
            CheckAll();

            for (; _reference.Count > 0; _op++)
            {
                DeleteExisting();
                CheckAfterOperation(checkEvery);
            }
            CheckAll();
            CheckEmpty();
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

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12, AI-23)
    private void RunRandomOperation(bool growing)
    {
        if (_reference.Count == 0)
        {
            InsertNew();
            return;
        }

        int[] weights = growing ? GrowWeights : ShrinkWeights;
        int roll = _rnd.Next(100);
        int operation = 0;
        while (roll >= weights[operation])
        {
            roll -= weights[operation];
            operation++;
        }

        switch (operation)
        {
            case 0: InsertNew(); break;
            case 1: InsertDuplicate(); break;
            case 2: FindExisting(); break;
            case 3: FindMissing(); break;
            case 4: DeleteExisting(); break;
            case 5: DeleteMissing(); break;
            case 6: InsertRecord(DeleteExisting()); break;
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12, AI-23)
    private void CheckAfterOperation(int checkEvery)
    {
        MaxCount = Math.Max(MaxCount, _reference.Count);
        Require(_file.Count == _reference.Count, $"Count je {_file.Count}, má byť {_reference.Count}");
        if ((_op + 1) % checkEvery == 0)
            CheckAll();
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-12, AI-23)
    private void InsertNew()
    {
        T? record = NewUnusedRecord();
        if (record != null)
            InsertRecord(record);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-12, AI-23, AI-39)
    // nový záznam sa musí vložiť; pri f záznamoch s rovnakým hešom sa musí odmietnuť ako kolízia
    private void InsertRecord(T record)
    {
        string hash = HashText(record);
        bool expectCollision = _byHash.TryGetValue(hash, out List<T>? sameHash)
                               && sameHash.Count >= _file.BlockingFactor;
        Log($"Insert {record}" + (expectCollision ? " (očakávaná kolízia)" : ""));

        long reads = _file.Reads;
        long writes = _file.Writes;
        int blocks = _file.BlockCount;
        bool hadFree = _file.FreeCount > 0;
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
        Require(!hadFree || _file.BlockCount == blocks, "súbor sa zväčšil, hoci mal voľné bloky");

        _reference.Add(record);
        if (sameHash == null)
        {
            sameHash = new List<T>();
            _byHash[hash] = sameHash;
        }
        sameHash.Add(record);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-12)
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

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-12, AI-23)
    // vložený záznam sa musí nájsť so všetkými poľami
    private void FindExisting()
    {
        T record = _reference[_rnd.Next(_reference.Count)];
        Log($"Find {record}");

        long reads = _file.Reads;
        long writes = _file.Writes;
        T? found = _file.Find(record);
        Require(found != null, "vložený záznam sa nenašiel");
        Require(!ReferenceEquals(found, record), "hľadanie vrátilo svoj argument, nie záznam zo súboru");
        Require(SameData(found!, record), $"nájdený záznam {found} sa líši od {record}");
        Require(_file.Reads - reads == 1, "hľadanie existujúceho: má byť presne 1 čítanie");
        Require(_file.Writes == writes, "hľadanie nesmie nič zapísať");
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-12)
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

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-22, AI-23, AI-39)
    // vložený záznam sa musí vymazať, vrátiť so všetkými poľami a potom sa už nesmie nájsť
    private T DeleteExisting()
    {
        int index = _rnd.Next(_reference.Count);
        T record = _reference[index];
        Log($"Delete {record}");

        T? removed = DeleteAndCheckTransfers(record, exists: true);
        Require(removed != null, "vložený záznam sa nevymazal");
        Require(!ReferenceEquals(removed, record), "mazanie vrátilo svoj argument, nie záznam zo súboru");
        Require(SameData(removed!, record), $"vymazaný záznam {removed} sa líši od {record}");
        Require(_file.Find(record) == null, "vymazaný záznam sa stále nájde");

        _reference[index] = _reference[^1];
        _reference.RemoveAt(_reference.Count - 1);

        string hash = HashText(record);
        List<T> sameHash = _byHash[hash];
        sameHash.Remove(record);
        if (sameHash.Count == 0)
            _byHash.Remove(hash);

        Deletes++;
        return record;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-22, AI-23)
    // mazanie neexistujúceho kľúča nesmie nič zmeniť
    private void DeleteMissing()
    {
        T? record = NewUnusedRecord();
        if (record == null)
            return;
        Log($"Delete neexistujúci {record}");

        Require(DeleteAndCheckTransfers(record, exists: false) == null, "vymazal sa neexistujúci záznam");
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-22, AI-23)
    private T? DeleteAndCheckTransfers(T record, bool exists)
    {
        var (expectedReads, expectedWrites) = ExpectedDeleteTransfers(record, exists);
        long reads = _file.Reads;
        long writes = _file.Writes;

        T? removed = _file.Delete(record);

        long r = _file.Reads - reads;
        long w = _file.Writes - writes;
        Require(r == expectedReads && w == expectedWrites,
            $"mazanie urobilo {r} čítaní a {w} zápisov, má {expectedReads} a {expectedWrites}");
        return removed;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-22, AI-23, AI-39)
    // presný počet prenosov mazania, závisí len od listu a jeho brata pred mazaním
    private (int Reads, int Writes) ExpectedDeleteTransfers(T record, bool exists)
    {
        TrieNode node = _file.Root;
        for (int depth = 0; node is InternalNode internalNode; depth++)
            node = record.GetHashBit(depth) == 0 ? internalNode.Left : internalNode.Right;

        ExternalNode leaf = (ExternalNode)node;
        if (leaf.RecordCount == 0)
            return (0, 0);
        if (!exists || leaf.RecordCount == 1)
            return (1, 0);

        TrieNode? sibling = leaf.Parent?.Left == leaf ? leaf.Parent.Right : leaf.Parent?.Left;
        bool merges = sibling is ExternalNode { RecordCount: > 0 } other
                      && leaf.RecordCount - 1 + other.RecordCount <= _file.BlockingFactor;
        return merges ? (2, 1) : (1, 1);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-12, AI-22, AI-23, AI-39)
    // úplná kontrola trie, blokov a veľkosti súboru, zásobník namiesto rekurzie
    private void CheckAll()
    {
        Require(_file.Root.Parent == null, "koreň má otca");

        HashSet<int> usedBlocks = new HashSet<int>();
        HashSet<object> seenRecords = new HashSet<object>(ReferenceEqualityComparer.Instance);
        Stack<(TrieNode Node, int Depth, string Path)> stack = new Stack<(TrieNode Node, int Depth, string Path)>();
        stack.Push((_file.Root, 0, ""));

        while (stack.Count > 0)
        {
            var (node, depth, path) = stack.Pop();

            if (node is InternalNode internalNode)
            {
                Require(depth < T.HashBits, "interný vrchol v hĺbke L");
                Require(internalNode.Left != null && internalNode.Right != null, "internému vrcholu chýba syn");
                Require(internalNode.Left!.Parent == internalNode, "ľavý syn má zlého otca");
                Require(internalNode.Right!.Parent == internalNode, "pravý syn má zlého otca");
                if (internalNode.Left is ExternalNode left && internalNode.Right is ExternalNode right)
                {
                    Require(left.RecordCount + right.RecordCount > _file.BlockingFactor,
                        $"externí bratia majú spolu {left.RecordCount + right.RecordCount} záznamov a nie sú zlúčení");
                }
                stack.Push((internalNode.Left, depth + 1, path + "0"));
                stack.Push((internalNode.Right, depth + 1, path + "1"));
            }
            else
            {
                CheckExternal((ExternalNode)node, depth, path, usedBlocks, seenRecords);
            }
        }

        Require(seenRecords.Count == _reference.Count, $"v súbore je {seenRecords.Count} záznamov, má byť {_reference.Count}");
        Require(_file.Count == _reference.Count, $"Count je {_file.Count}, má byť {_reference.Count}");
        Require(_file.FileLength == (long)_file.BlockCount * _file.BlockSize, $"dĺžka súboru {_file.FileLength} nesedí");
        CheckFreeBlocks(usedBlocks);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-22, AI-23)
    // každý blok je buď použitý, alebo voľný, a posledný blok súboru nie je voľný
    private void CheckFreeBlocks(HashSet<int> usedBlocks)
    {
        Require(usedBlocks.Count + _file.FreeCount == _file.BlockCount,
            $"použitých {usedBlocks.Count}, voľných {_file.FreeCount}, v súbore {_file.BlockCount} blokov");

        for (int index = 0; index < _file.BlockCount; index++)
        {
            Require(usedBlocks.Contains(index) != _file.IsFree(index),
                $"blok {index} je " + (_file.IsFree(index) ? "použitý aj voľný" : "nepoužitý a nie je voľný"));
        }

        Require(_file.BlockCount == 0 || !_file.IsFree(_file.BlockCount - 1), "posledný blok súboru je voľný");
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-22, AI-23)
    private void CheckEmpty()
    {
        Require(_file.Root is ExternalNode { RecordCount: 0, BlockIndex: BlockFile.NoBlock, Parent: null },
            "koreň prázdneho súboru nie je list bez bloku");
        Require(_file.Count == 0 && _file.BlockCount == 0 && _file.FreeCount == 0 && _file.FileLength == 0,
            $"prázdny súbor má Count {_file.Count}, {_file.BlockCount} blokov, {_file.FreeCount} voľných, dĺžku {_file.FileLength}");
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12, AI-39)
    private void CheckExternal(ExternalNode node, int depth, string path, HashSet<int> usedBlocks, HashSet<object> seenRecords)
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
            for (int bit = 0; bit < depth; bit++)
            {
                Require(record.GetHashBit(bit) == path[bit] - '0',
                    $"záznam {record} je v bloku {node.BlockIndex} so zlým prefixom");
            }

            T? expected = FindInReference(record);
            Require(expected != null, $"záznam {record} v referencii nie je");
            Require(SameData(record, expected!), $"záznam {record} sa líši od {expected}");
            Require(seenRecords.Add(expected!), $"záznam {record} je v súbore dvakrát");
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12)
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

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12, AI-39)
    private T? FindInReference(T key)
    {
        if (!_byHash.TryGetValue(HashText(key), out List<T>? sameHash))
            return null;

        foreach (T record in sameHash)
        {
            if (record.HasSameKey(key))
                return record;
        }
        return null;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-39)
    // celý heš ako text bitov; kľúč referenčného slovníka, heš môže byť dlhší ako 64 bitov
    private static string HashText(T record)
    {
        char[] bits = new char[T.HashBits];
        for (int i = 0; i < bits.Length; i++)
        {
            bits[i] = record.GetHashBit(i) == 0 ? '0' : '1';
        }
        return new string(bits);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12)
    // zhoda všetkých polí: porovnáva bajty záznamu, funguje pre ľubovoľný typ
    private bool SameData(T a, T b)
    {
        a.WriteTo(_bytesA);
        b.WriteTo(_bytesB);
        return _bytesA.AsSpan().SequenceEqual(_bytesB);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12)
    private void Log(string operation)
    {
        _lastOps.Enqueue($"#{_op} {operation}");
        if (_lastOps.Count > LastOpsCount)
            _lastOps.Dequeue();
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12)
    private string Describe(string message) =>
        $"seed {_seed}, operácia #{_op}: {message}\nPosledné operácie:\n  " + string.Join("\n  ", _lastOps);

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12)
    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new CheckFailedException(message);
    }
}
