using Aus2.S2.Records;
using Aus2.S2.Tester.Records;

namespace Aus2.S2.Tester;

// scenáre generátora operácií a ukážka sekvenčného výpisu
public static class RandomScenarios
{
    private const int BaseSeed = 12345;
    private const string TextAlphabet = "abcdefghijklmnopqrstuvwxyzáäčďéíľĺňóôŕšťúýžABCŽŠČ0123456789 -";
    private static readonly int[] BlockingFactors = { 1, 2, 3, 5, 10 };

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-12, AI-15)
    public static void RunAll(int operations = 5000)
    {
        Console.WriteLine("=== generátor operácií ===");

        foreach (int f in BlockingFactors)
        {
            RunScenario("náhodné kľúče", f, BaseSeed + f, operations,
                rnd => new IntRecord(rnd.Next(int.MinValue, int.MaxValue), rnd.Next()));

            RunScenario("malý rozsah kľúčov", f, BaseSeed + 100 + f, operations,
                rnd => new IntRecord(rnd.Next(0, 2000), rnd.Next()));

            RunScenario("zlý heš s kolíziami", f, BaseSeed + 200 + f, operations,
                rnd => new BadHashRecord(rnd.Next(0, 200), rnd.Next()));

            RunScenario("záznamy s reťazcami", f, BaseSeed + 300 + f, operations, NewPerson);
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-15)
    private static PersonRecord NewPerson(Random rnd) =>
        new PersonRecord(RandomText(rnd, PersonRecord.MaxIdLength), RandomText(rnd, PersonRecord.MaxNameLength), rnd.Next(0, 120));

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-15)
    private static string RandomText(Random rnd, int maxLength)
    {
        char[] text = new char[rnd.Next(maxLength + 1)];
        for (int i = 0; i < text.Length; i++)
        {
            text[i] = TextAlphabet[rnd.Next(TextAlphabet.Length)];
        }
        return new string(text);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-12)
    public static void ShowDump()
    {
        Console.WriteLine("=== ukážka sekvenčného výpisu ===");

        string path = TempPath();
        try
        {
            using DynamicHashFile<IntRecord> file = new DynamicHashFile<IntRecord>(path, blockingFactor: 2);
            foreach (int key in new[] { 27, 18, 39, 36, 44, 45 })
            {
                file.Insert(new IntRecord(key, key * 10));
            }
            file.Dump(Console.Out);
        }
        finally
        {
            File.Delete(path);
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-12)
    private static void RunScenario<T>(string name, int blockingFactor, int seed, int operations, Func<Random, T> newRecord)
        where T : class, IRecord<T>
    {
        string path = TempPath();
        try
        {
            using DynamicHashFile<T> file = new DynamicHashFile<T>(path, blockingFactor);
            RandomTester<T> tester = new RandomTester<T>(file, newRecord, seed);
            tester.Run(operations);
            Console.WriteLine($"{name}, f={blockingFactor}, seed={seed}: OK " +
                              $"({tester.ReferenceCount} záznamov, {file.BlockCount} blokov, " +
                              $"odmietnutých kolízií {tester.RejectedCollisions})");
        }
        finally
        {
            File.Delete(path);
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-12)
    private static string TempPath() =>
        Path.Combine(Path.GetTempPath(), "aus2-s2-" + Guid.NewGuid().ToString("N") + ".data");
}
