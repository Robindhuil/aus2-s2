using System;
using Aus2.S2.Records;

namespace Aus2.S2.Poi;

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-53, AI-55)
// bod POI, záznam súboru podľa polohy; nemenný, editácia vytvorí nový záznam s rovnakým id a polohou
// v bajtoch: [Id 4][Lat 8][Lon 8][CreatedAt 8][UpdatedAt 8][dĺžka 1 + Name 20][dĺžka 1 + Description 24] = 82 B
public sealed class PoiRecord : IRecord<PoiRecord>
{
    public const int MaxNameLength = 10;
    public const int MaxDescriptionLength = 12;

    private const int NameOffset = 36;
    private const int DescriptionOffset = 57;
    private const int DescriptionSize = 1 + MaxDescriptionLength * sizeof(char);

    // heš polohy, počíta sa raz v konštruktore a na disk sa neukladá
    private readonly ulong _hashLow;
    private readonly ulong _hashHigh;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-53, AI-55)
    // texty kontroluje len na dĺžku poľa; povinný názov a ďalšie pravidlá kontroluje fasáda, aby šiel vytvoriť vzor
    // na hľadanie; čas sa oreže na sekundy, lebo CSV ukladá sekundy
    public PoiRecord(int id, string name, string description, double lat, double lon, DateTime createdAt, DateTime updatedAt)
    {
        Id = id;
        Name = FixedText.Check(name, MaxNameLength, nameof(name));
        Description = FixedText.Check(description, MaxDescriptionLength, nameof(description));
        Lat = Coordinates.Normalize(lat);
        Lon = Coordinates.Normalize(lon);
        CreatedAt = new DateTime(createdAt.Ticks - createdAt.Ticks % TimeSpan.TicksPerSecond);
        UpdatedAt = new DateTime(updatedAt.Ticks - updatedAt.Ticks % TimeSpan.TicksPerSecond);

        // bijektívne zobrazenie polohy na 128 bitov: z hornej polovice sa dá vrátiť lonBits, potom z dolnej latBits;
        // dolná polovica závisí od oboch súradníc, body s rovnakou šírkou sa rozptýlia už na začiatku trie
        ulong latBits = (ulong)BitConverter.DoubleToInt64Bits(Lat);
        ulong lonBits = (ulong)BitConverter.DoubleToInt64Bits(Lon);
        _hashLow = Mix64(latBits ^ Mix64(lonBits));
        _hashHigh = Mix64(lonBits);
    }

    public int Id { get; }
    public string Name { get; }
    public string Description { get; }
    public double Lat { get; }
    public double Lon { get; }
    public DateTime CreatedAt { get; }
    public DateTime UpdatedAt { get; }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-55)
    public static int Size => 82;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-55)
    // celý heš sa zhoduje len pri tej istej polohe; na jednej polohe sú najviac 2 body, súbor preto potrebuje f ≥ 2
    public static int HashBits => 128;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-55)
    // bity 0 až 63 z dolnej polovice, 64 až 127 z hornej; posun ulong sa berie modulo 64, preto odčítanie
    public int GetHashBit(int index)
    {
        if (index < 64)
        {
            return (int)((_hashLow >> index) & 1);
        }
        return (int)((_hashHigh >> (index - 64)) & 1);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-55)
    public bool HasSameKey(PoiRecord other) => Id == other.Id;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-55)
    public void WriteTo(Span<byte> destination)
    {
        BitConverter.TryWriteBytes(destination, Id);
        BitConverter.TryWriteBytes(destination.Slice(4), Lat);
        BitConverter.TryWriteBytes(destination.Slice(12), Lon);
        BitConverter.TryWriteBytes(destination.Slice(20), CreatedAt.Ticks);
        BitConverter.TryWriteBytes(destination.Slice(28), UpdatedAt.Ticks);
        FixedText.Write(destination.Slice(NameOffset, DescriptionOffset - NameOffset), Name);
        FixedText.Write(destination.Slice(DescriptionOffset, DescriptionSize), Description);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-55)
    public static PoiRecord ReadFrom(ReadOnlySpan<byte> source)
    {
        int id = BitConverter.ToInt32(source);
        double lat = BitConverter.ToDouble(source.Slice(4));
        double lon = BitConverter.ToDouble(source.Slice(12));
        DateTime createdAt = new DateTime(BitConverter.ToInt64(source.Slice(20)));
        DateTime updatedAt = new DateTime(BitConverter.ToInt64(source.Slice(28)));
        string name = FixedText.Read(source.Slice(NameOffset, DescriptionOffset - NameOffset), MaxNameLength);
        string description = FixedText.Read(source.Slice(DescriptionOffset, DescriptionSize), MaxDescriptionLength);
        return new PoiRecord(id, name, description, lat, lon, createdAt, updatedAt);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-55)
    // vzor pre FindAll: rozhoduje len poloha
    public static PoiRecord ForPosition(double lat, double lon) =>
        new PoiRecord(0, "", "", lat, lon, DateTime.MinValue, DateTime.MinValue);

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-55)
    // vzor pre Find a Delete: poloha určí list, id záznam v ňom
    public static PoiRecord ForKey(int id, double lat, double lon) =>
        new PoiRecord(id, "", "", lat, lon, DateTime.MinValue, DateTime.MinValue);

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-55)
    public override string ToString() =>
        $"PoiRecord: Id={Id}, Name={Name}, Description={Description}, Lat={Coordinates.Format(Lat)}, Lon={Coordinates.Format(Lon)}, CreatedAt={CreatedAt:O}, UpdatedAt={UpdatedAt:O}";

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-55)
    // finalizér SplitMix64: XOR s posunom doprava aj násobenie nepárnou konštantou sa dajú vrátiť, funkcia je bijekcia
    private static ulong Mix64(ulong z)
    {
        z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
        z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
        return z ^ (z >> 31);
    }
}
