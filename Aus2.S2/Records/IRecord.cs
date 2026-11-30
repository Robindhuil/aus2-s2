namespace Aus2.S2.Records;

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2)
// záznam pevnej veľkosti, ktorý vie uložiť hešovací súbor
public interface IRecord<T> where T : class, IRecord<T>
{
    // veľkosť záznamu v bajtoch, rovnaká pre všetky záznamy typu T
    static abstract int Size { get; }

    // bity hešu; rovnaký kľúč musí dať rovnaký výsledok aj po reštarte programu
    ulong GetHash();

    // zhoda kľúča, nie všetkých polí
    bool HasSameKey(T other);

    // zapíše záznam na presne Size bajtov
    void WriteTo(Span<byte> destination);

    // vytvorí záznam z presne Size bajtov
    static abstract T ReadFrom(ReadOnlySpan<byte> source);
}
