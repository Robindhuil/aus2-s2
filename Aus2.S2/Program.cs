using Aus2.S2;
using Aus2.S2.Records;

// Kód vytvorený s pomocou AI
// konzolová aplikácia nad dynamickým hešovacím súborom: osoby s kľúčom meno + priezvisko a vekom
const string Subor = "osoby.bin";
const int BlokovaciFaktor = 3;

// diakritika v konzole
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.Write("n = nový súbor, l = načítaj existujúci súbor: ");
bool nacitaj = Citaj() == "l";

// súbor sa vždy vytvára nanovo, pri načítaní sa staré záznamy prečítajú pred zmazaním a vložia späť
List<Osoba> stare = nacitaj && File.Exists(Subor)
    ? DynamicHashFile<Osoba>.ReadRecords(Subor, BlokovaciFaktor).ToList()
    : new List<Osoba>();
if (File.Exists(Subor))
{
    File.Delete(Subor);
}

using DynamicHashFile<Osoba> osoby = new DynamicHashFile<Osoba>(Subor, BlokovaciFaktor);
foreach (Osoba o in stare)
{
    osoby.Insert(o);
}
Console.WriteLine("Osôb v súbore: " + osoby.Count);

while (true)
{
    Console.Write("\n1 vlož, 2 nájdi, 3 generuj, 0 koniec: ");
    try
    {
        // null = koniec vstupu
        switch (Console.ReadLine()?.Trim())
        {
            case "1":
                Osoba nova = new Osoba(Citaj("Meno"), Citaj("Priezvisko"), int.Parse(Citaj("Vek")));
                Console.WriteLine(osoby.Insert(nova) ? "Vložené." : "Osoba s týmto menom a priezviskom už existuje.");
                break;
            case "2":
                Osoba? najdena = osoby.Find(new Osoba(Citaj("Meno"), Citaj("Priezvisko"), 0));
                Console.WriteLine(najdena?.ToString() ?? "Nenájdené.");
                break;
            case "3":
                Generuj(int.Parse(Citaj("Počet")));
                break;
            case "0":
            case null:
                return;
        }
    }
    catch (Exception e) when (e is ArgumentException or FormatException)
    {
        Console.WriteLine("Chyba: " + e.Message);
    }
}

// Kód vytvorený s pomocou AI
// náhodné osoby; číslo v priezvisku drží kľúč jedinečný
void Generuj(int pocet)
{
    string[] mena = { "Peter", "Jana", "Martin", "Eva", "Tomáš", "Lucia" };
    string[] priezviska = { "Novák", "Horváth", "Kováč", "Varga", "Tóth", "Baláž" };
    Random rnd = new Random();
    for (int i = 0; i < pocet; i++)
    {
        Osoba o = new Osoba(mena[rnd.Next(mena.Length)], priezviska[rnd.Next(priezviska.Length)] + osoby.Count, rnd.Next(1, 100));
        if (osoby.Insert(o))
        {
            Console.WriteLine(o);
        }
    }
}

// Kód vytvorený s pomocou AI
// koniec vstupu sa berie ako prázdny riadok
static string Citaj(string? vyzva = null)
{
    if (vyzva != null)
    {
        Console.Write(vyzva + ": ");
    }
    return Console.ReadLine()?.Trim() ?? "";
}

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
