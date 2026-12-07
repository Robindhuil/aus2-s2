using Aus2.S2.Records;

namespace Aus2.S2.Tester.Records;

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-15)
// testovací záznam s reťazcovým kľúčom a reťazcami pevnej maximálnej dĺžky
// v bajtoch: [dĺžka Id 1 B][Id 10 znakov][dĺžka Name 1 B][Name 20 znakov][Age 4 B]
public sealed class PersonRecord(string id, string name, int age) : IRecord<PersonRecord>
{
    public const int MaxIdLength = 10;
    public const int MaxNameLength = 20;

    private const int CharSize = sizeof(char);
    private const int NameOffset = 1 + MaxIdLength * CharSize;
    private const int AgeOffset = NameOffset + 1 + MaxNameLength * CharSize;
    private const ulong FnvOffsetBasis = 14695981039346656037UL;
    private const ulong FnvPrime = 1099511628211UL;

    public string Id { get; } = CheckText(id, MaxIdLength, nameof(id));
    public string Name { get; } = CheckText(name, MaxNameLength, nameof(name));
    public int Age { get; } = age;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-15)
    public static int Size => AgeOffset + sizeof(int);

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-35)
    public static int HashBits => 64;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-35)
    // bity FNV-1a z GetHash
    public int GetHashBit(int index) => (int)((GetHash() >> index) & 1);

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-15)
    // FNV-1a 64-bit nad bajtmi kľúča; na rozdiel od string.GetHashCode() je rovnaký aj po reštarte
    public ulong GetHash()
    {
        unchecked
        {
            ulong hash = FnvOffsetBasis;
            foreach (char c in Id)
            {
                hash = (hash ^ (byte)c) * FnvPrime;
                hash = (hash ^ (byte)(c >> 8)) * FnvPrime;
            }
            return hash;
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-15)
    public bool HasSameKey(PersonRecord other) => string.Equals(Id, other.Id, StringComparison.Ordinal);

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-15)
    public void WriteTo(Span<byte> destination)
    {
        WriteText(destination.Slice(0, NameOffset), Id);
        WriteText(destination.Slice(NameOffset, AgeOffset - NameOffset), Name);
        BitConverter.TryWriteBytes(destination.Slice(AgeOffset), Age);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-15)
    public static PersonRecord ReadFrom(ReadOnlySpan<byte> source)
    {
        string id = ReadText(source.Slice(0, NameOffset), MaxIdLength);
        string name = ReadText(source.Slice(NameOffset, AgeOffset - NameOffset), MaxNameLength);
        int age = BitConverter.ToInt32(source.Slice(AgeOffset));
        return new PersonRecord(id, name, age);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-13)
    public override string ToString() => $"PersonRecord: Id={Id}, Name={Name}, Age={Age}";

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-15)
    private static string CheckText(string text, int maxLength, string paramName)
    {
        ArgumentNullException.ThrowIfNull(text, paramName);
        if (text.Length > maxLength)
        {
            throw new ArgumentException("Text má " + text.Length + " znakov, maximum je " + maxLength, paramName);
        }
        return text;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-15)
    // dĺžka, znaky a vynulovaný zvyšok poľa
    private static void WriteText(Span<byte> field, string text)
    {
        field[0] = (byte)text.Length;
        for (int i = 0; i < text.Length; i++)
        {
            BitConverter.TryWriteBytes(field.Slice(1 + i * CharSize), text[i]);
        }
        field.Slice(1 + text.Length * CharSize).Clear();
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-15)
    private static string ReadText(ReadOnlySpan<byte> field, int maxLength)
    {
        int length = field[0];
        if (length > maxLength)
        {
            throw new InvalidDataException("Poškodený záznam: dĺžka textu " + length + ", maximum " + maxLength);
        }

        Span<char> chars = stackalloc char[maxLength];
        for (int i = 0; i < length; i++)
        {
            chars[i] = BitConverter.ToChar(field.Slice(1 + i * CharSize));
        }
        return new string(chars.Slice(0, length));
    }
}
