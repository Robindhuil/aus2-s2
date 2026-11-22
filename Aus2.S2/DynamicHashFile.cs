using Aus2.S2.Records;
using Aus2.S2.Storage;
using Aus2.S2.Trie;

namespace Aus2.S2;

// dynamický hešovací súbor: trie v RAM, dáta v blokoch súboru
public sealed class DynamicHashFile<T> : IDisposable where T : class, IRecord<T>
{
    public const int HashBits = 64;

    private readonly BlockFile _file;
    private readonly byte[] _buffer;
    private TrieNode _root;

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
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
    public TrieNode Root => _root;

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: false pri duplicitnom kľúči (analýza 5.3)
    public bool Insert(T record) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: vráti záznam so zhodným kľúčom alebo null (analýza 5.2)
    public T? Find(T key) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: sekvenčný výpis hlavičky, trie a všetkých blokov (analýza 8)
    public void Dump(TextWriter output) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: i-ty bit hešu v zvolenom poradí čítania (analýza 3.4)
    private static int GetBit(ulong hash, int index) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: cyklom prejde trie k externému vrcholu (analýza 5.1)
    private (ExternalNode Node, int Depth) FindExternal(ulong hash) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: prečíta blok zo súboru do objektu
    private Block<T> ReadBlock(int index) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: zapíše objekt bloku do súboru
    private void WriteBlock(int index, Block<T> block) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: rozdelí plný blok; kolíziu zistí pred zmenou trie (analýza 5.3, 5.4)
    private void SplitAndInsert(ExternalNode node, int depth, Block<T> fullBlock, T record) =>
        throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    // TODO: nahradí externý vrchol interným v otcovi alebo v koreni
    private void ReplaceNode(ExternalNode oldNode, InternalNode newNode) => throw new NotImplementedException();

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-2
    public void Dispose() => _file.Dispose();
}
