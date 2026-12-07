using System;
using Aus2.S2.Records;

namespace Aus2.S2.Poi;

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-53, AI-55)
// záznam súboru podľa ID: id a poloha bodu, poloha je odkaz do súboru podľa polohy
// v bajtoch: [Id 4 B][Lat 8 B][Lon 8 B]
public sealed class PoiIdRecord(int id, double lat, double lon) : IRecord<PoiIdRecord>
{
    public int Id { get; } = id;
    public double Lat { get; } = Coordinates.Normalize(lat);
    public double Lon { get; } = Coordinates.Normalize(lon);

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-55)
    public static int Size => 20;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-55)
    // heš sú bity id; postupné id dávajú vyvážený trie a rôzne id sa vždy líšia
    public static int HashBits => 32;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-55)
    public int GetHashBit(int index) => (Id >> index) & 1;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-55)
    public bool HasSameKey(PoiIdRecord other) => Id == other.Id;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-55)
    public void WriteTo(Span<byte> destination)
    {
        BitConverter.TryWriteBytes(destination, Id);
        BitConverter.TryWriteBytes(destination.Slice(4), Lat);
        BitConverter.TryWriteBytes(destination.Slice(12), Lon);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-53, AI-55)
    public static PoiIdRecord ReadFrom(ReadOnlySpan<byte> source)
    {
        int id = BitConverter.ToInt32(source);
        double lat = BitConverter.ToDouble(source.Slice(4));
        double lon = BitConverter.ToDouble(source.Slice(12));
        return new PoiIdRecord(id, lat, lon);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-52, AI-55)
    public override string ToString() =>
        $"PoiIdRecord: Id={Id}, Lat={Coordinates.Format(Lat)}, Lon={Coordinates.Format(Lon)}";
}
