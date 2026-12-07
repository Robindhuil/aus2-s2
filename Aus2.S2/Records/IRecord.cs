namespace Aus2.S2.Records;

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-31, AI-33)
// záznam pevnej veľkosti, ktorý vie uložiť hešovací súbor
public interface IRecord<T> where T : class, IRecord<T>
{
    // veľkosť záznamu v bajtoch, rovnaká pre všetky záznamy typu T
    static abstract int Size { get; }

    // počet bitov hešu, rovnaký pre všetky záznamy typu T; súbor nemá vlastný limit, najväčšiu hĺbku trie určuje tento počet
    static abstract int HashBits { get; }

    // bit hešu na pozícii index (0 až HashBits - 1), vráti 0 alebo 1; bit 0 sa číta v koreni trie
    // rovnaký kľúč musí dať rovnaké bity aj po reštarte programu
    int GetHashBit(int index);

    // zhoda kľúča, nie všetkých polí
    bool HasSameKey(T other);

    // zapíše záznam na presne Size bajtov
    void WriteTo(Span<byte> destination);

    // vytvorí záznam z presne Size bajtov
    static abstract T ReadFrom(ReadOnlySpan<byte> source);
}
