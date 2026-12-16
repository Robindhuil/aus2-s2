using Aus2.S2.Records;
using Aus2.S2.Storage;

// Kód vytvorený s pomocou AI
// osoby s kľúčom meno + priezvisko a vekom v priamom (statickom) hešovacom súbore: vytvorenie, vloženie, hľadanie, načítanie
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
using (PriamyHesovaciSubor osoby = new PriamyHesovaciSubor(Subor, BlokovaciFaktor, PocetBlokov, novy: true))
{
    osoby.Insert(new Osoba("Ján", "Kováč", 42));
    osoby.Insert(new Osoba("Eva", "Nová", 30));
    osoby.Insert(new Osoba("Peter", "Horváth", 25));
    Console.WriteLine(osoby.Find(new Osoba("Eva", "Nová", 0))?.ToString() ?? "Nenájdené.");
}

// načítanie: otvorí sa existujúci súbor a hľadá sa priamo v ňom
using (PriamyHesovaciSubor nacitany = new PriamyHesovaciSubor(Subor, BlokovaciFaktor, PocetBlokov, novy: false))
{
    Console.WriteLine(nacitany.Find(new Osoba("Ján", "Kováč", 0))?.ToString() ?? "Nenájdené.");
    Console.WriteLine(nacitany.Find(new Osoba("Peter", "Horváth", 0))?.ToString() ?? "Nenájdené.");
    Console.WriteLine(nacitany.Find(new Osoba("Nikto", "Nie", 0))?.ToString() ?? "Nenájdené.");
}

// Kód vytvorený s pomocou AI
// priamy hešovací súbor: M blokov vopred, adresa bloku = heš mod M
// kolízia (plný blok) sa rieši otvoreným adresovaním: skúša sa ďalší blok
public sealed class PriamyHesovaciSubor : IDisposable
{
    private readonly BlockFile _file;
    private readonly byte[] _buffer;
    private readonly int _f;
    private readonly int _m;

    // Kód vytvorený s pomocou AI
    // novy: vytvorí súbor s M prázdnymi blokmi, inak otvorí existujúci
    public PriamyHesovaciSubor(string path, int f, int m, bool novy)
    {
        _f = f;
        _m = m;
        _file = new BlockFile(path, Block<Osoba>.SizeInBytes(f), open: !novy);
        _buffer = new byte[_file.BlockSize];
        if (novy)
        {
            Block<Osoba> prazdny = new Block<Osoba>(f);
            for (int i = 0; i < m; i++)
            {
                Zapis(_file.Allocate(), prazdny);
            }
        }
    }

    // Kód vytvorený s pomocou AI
    // false: kľúč už existuje alebo sú všetky bloky plné
    public bool Insert(Osoba osoba)
    {
        for (int i = 0; i < _m; i++)
        {
            int adresa = Adresa(osoba, i);
            Block<Osoba> blok = Citaj(adresa);
            if (blok.FindByKey(osoba) != null)
            {
                return false;
            }
            if (blok.ValidCount < _f)
            {
                blok.Add(osoba);
                Zapis(adresa, blok);
                return true;
            }
        }
        return false;
    }

    // Kód vytvorený s pomocou AI
    // neplný blok znamená, že ďalej sa už nevkladalo
    public Osoba? Find(Osoba kluc)
    {
        for (int i = 0; i < _m; i++)
        {
            Block<Osoba> blok = Citaj(Adresa(kluc, i));
            Osoba? najdena = blok.FindByKey(kluc);
            if (najdena != null || blok.ValidCount < _f)
            {
                return najdena;
            }
        }
        return null;
    }

    public void Dispose() => _file.Dispose();

    // Kód vytvorený s pomocou AI
    // i-ty pokus: heš mod M posunutý o i blokov
    private int Adresa(Osoba osoba, int i) => (int)((osoba.Hash % (ulong)_m + (ulong)i) % (ulong)_m);

    // Kód vytvorený s pomocou AI
    private Block<Osoba> Citaj(int adresa)
    {
        _file.ReadBlock(adresa, _buffer);
        Block<Osoba> blok = new Block<Osoba>(_f);
        blok.ReadFrom(_buffer);
        return blok;
    }

    // Kód vytvorený s pomocou AI
    private void Zapis(int adresa, Block<Osoba> blok)
    {
        blok.WriteTo(_buffer);
        _file.WriteBlock(adresa, _buffer);
    }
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

    // heš kľúča pre adresu bloku
    public ulong Hash => _hash;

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
