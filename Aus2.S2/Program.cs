using Aus2.S2;
using Aus2.S2.Records;

// Kód vytvorený s pomocou AI
// osoby s kľúčom meno + priezvisko a vekom, priame hešovanie v DynamicHashFile: vytvorenie súboru, vloženie, hľadanie, načítanie
const string Subor = "osoby.bin";
const int BlokovaciFaktor = 3;
const int PocetBlokov = 5;

// diakritika v konzole
Console.OutputEncoding = System.Text.Encoding.UTF8;

// vytvorenie nového súboru, vloženie a hľadanie
if (File.Exists(Subor))
{
    File.Delete(Subor);
}
using (DynamicHashFile<Osoba> osoby = new DynamicHashFile<Osoba>(Subor, BlokovaciFaktor, directBlocks: PocetBlokov))
{
    osoby.Insert(new Osoba("Ján", "Kováč", 42));
    osoby.Insert(new Osoba("Eva", "Nová", 30));
    osoby.Insert(new Osoba("Peter", "Horváth", 25));
    Console.WriteLine("Vložené osoby: " + osoby.Count);
    Console.WriteLine(osoby.Find(new Osoba("Eva", "Nová", 0))?.ToString() ?? "Nenájdené.");
}

// načítanie: záznamy zo súboru sa prečítajú a vložia do novej štruktúry (súbor sa vytvára vždy nanovo)
List<Osoba> nacitane = DynamicHashFile<Osoba>.ReadRecords(Subor, BlokovaciFaktor).ToList();
File.Delete(Subor);
using DynamicHashFile<Osoba> znova = new DynamicHashFile<Osoba>(Subor, BlokovaciFaktor, directBlocks: PocetBlokov);
foreach (Osoba o in nacitane)
{
    znova.Insert(o);
}
Console.WriteLine("Načítané osoby: " + znova.Count);
Console.WriteLine(znova.Find(new Osoba("Ján", "Kováč", 0))?.ToString() ?? "Nenájdené.");
Console.WriteLine(znova.Find(new Osoba("Peter", "Horváth", 0))?.ToString() ?? "Nenájdené.");
Console.WriteLine(znova.Find(new Osoba("Nikto", "Nie", 0))?.ToString() ?? "Nenájdené.");

// Kód vytvorený s pomocou AI
// osoba, kľúč je meno + priezvisko
// v bajtoch: [dĺžka 1 B + meno 15 znakov · 2 B][dĺžka 1 B + priezvisko 20 znakov · 2 B][vek 4 B] = 76 B
public sealed class Osoba : IRecord<Osoba>
{
    private const int MaxMeno = 15;
    private const int MaxPriezvisko = 20;
    private const int MenoSize = 1 + MaxMeno * sizeof(char);
    private const int PriezviskoSize = 1 + MaxPriezvisko * sizeof(char);
    private const ulong FnvOffsetBasis = 14695981039346656037UL;
    private const ulong FnvPrime = 1099511628211UL;

    // heš kľúča sa počíta raz v konštruktore a na disk sa neukladá
    private readonly ulong _hash;

    // Kód vytvorený s pomocou AI
    public Osoba(string meno, string priezvisko, int vek)
    {
        Meno = FixedText.Check(meno, MaxMeno, nameof(meno));
        Priezvisko = FixedText.Check(priezvisko, MaxPriezvisko, nameof(priezvisko));
        Vek = vek;
        // oddeľovač, aby "Jan" + "Ko" nedalo rovnaký heš ako "Ja" + "nKo"
        _hash = Fnv1a(Meno + "\0" + Priezvisko);
    }

    public string Meno { get; }
    public string Priezvisko { get; }
    public int Vek { get; }

    public static int Size => MenoSize + PriezviskoSize + sizeof(int);

    public static int HashBits => 64;

    // Kód vytvorený s pomocou AI
    public int GetHashBit(int index) => (int)((_hash >> index) & 1);

    // Kód vytvorený s pomocou AI
    public bool HasSameKey(Osoba other) => Meno == other.Meno && Priezvisko == other.Priezvisko;

    // Kód vytvorený s pomocou AI
    public void WriteTo(Span<byte> destination)
    {
        FixedText.Write(destination.Slice(0, MenoSize), Meno);
        FixedText.Write(destination.Slice(MenoSize, PriezviskoSize), Priezvisko);
        BitConverter.TryWriteBytes(destination.Slice(MenoSize + PriezviskoSize), Vek);
    }

    // Kód vytvorený s pomocou AI
    public static Osoba ReadFrom(ReadOnlySpan<byte> source)
    {
        string meno = FixedText.Read(source.Slice(0, MenoSize), MaxMeno);
        string priezvisko = FixedText.Read(source.Slice(MenoSize, PriezviskoSize), MaxPriezvisko);
        int vek = BitConverter.ToInt32(source.Slice(MenoSize + PriezviskoSize));
        return new Osoba(meno, priezvisko, vek);
    }

    // Kód vytvorený s pomocou AI
    public override string ToString() => $"{Meno} {Priezvisko}, vek {Vek}";

    // Kód vytvorený s pomocou AI
    // FNV-1a 64-bit nad oboma bajtmi každého znaku; string.GetHashCode() sa mení pri každom spustení programu
    private static ulong Fnv1a(string text)
    {
        ulong hash = FnvOffsetBasis;
        foreach (char c in text)
        {
            hash = (hash ^ (byte)c) * FnvPrime;
            hash = (hash ^ (byte)(c >> 8)) * FnvPrime;
        }
        return hash;
    }
}
