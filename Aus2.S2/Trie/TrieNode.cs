using Aus2.S2.Storage;

namespace Aus2.S2.Trie;

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2)
// vrchol indexu v RAM; dva typy šetria pamäť (prednáška, s. 4)
public abstract class TrieNode(InternalNode? parent)
{
    public InternalNode? Parent { get; set; } = parent;
}

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2)
public sealed class InternalNode(InternalNode? parent) : TrieNode(parent)
{
    public TrieNode Left { get; set; } = null!;
    public TrieNode Right { get; set; } = null!;
}

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2)
public sealed class ExternalNode(InternalNode? parent) : TrieNode(parent)
{
    public int RecordCount { get; set; }
    public int BlockIndex { get; set; } = BlockFile.NoBlock;
    // čísla preplňujúcich blokov listu v poradí; null = list ich nemá
    public List<int>? Overflow { get; set; }
}
