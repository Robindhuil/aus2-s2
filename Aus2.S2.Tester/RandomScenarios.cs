using Aus2.S2.Records;
using Aus2.S2.Tester.Records;

namespace Aus2.S2.Tester;

// scenáre generátora operácií a ukážka sekvenčného výpisu
public static class RandomScenarios
{
    public const int DefaultOperations = 40000;
    public const int DefaultSeed = 12345;

    private const int ShortRuns = 1000;
    private const int ShortOperations = 30;
    private const string TextAlphabet = "abcdefghijklmnopqrstuvwxyzáäčďéíľĺňóôŕšťúýžABCŽŠČ0123456789 -";
    private static readonly int[] BlockingFactors = { 1, 2, 3, 5, 10 };
    private const ulong LongHashLow = 0x5A5A5A5A5A5A5A5AUL;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12, AI-15, AI-22, AI-23, AI-41)
    public static void RunAll(int operations, int seed)
    {
        Console.WriteLine($"=== generátor operácií ({operations} na scenár, seed {seed}) ===");

        // krátke behy najprv: pri chybe dajú krátky postup na zopakovanie
        RunShort(seed);

        foreach (int f in BlockingFactors)
        {
            RunScenario("náhodné kľúče", f, seed + f, operations,
                rnd => new IntRecord(rnd.Next(int.MinValue, int.MaxValue), rnd.Next()));

            RunScenario("malý rozsah kľúčov", f, seed + 100 + f, operations,
                rnd => new IntRecord(rnd.Next(0, 2000), rnd.Next()));

            RunScenario("zlý heš s kolíziami", f, seed + 200 + f, operations,
                rnd => new BadHashRecord(rnd.Next(0, 200), rnd.Next()));

            RunScenario("záznamy s reťazcami", f, seed + 300 + f, operations, NewPerson);

            RunScenario("kľúče s dlhým spoločným prefixom", f, seed + 400 + f, operations,
                rnd => new IntRecord(rnd.Next(0, 2000) << 15, rnd.Next()));

            RunScenario("heš dlhší ako 64 bitov", f, seed + 500 + f, operations, NewLongHash);
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-41)
    // heš závisí len od kľúča a prvých 84 bitov majú všetky záznamy rovnakých; trie je vždy hlbšia ako 64
    private static FixedHashRecord NewLongHash(Random rnd)
    {
        int key = rnd.Next(0, 20000);
        return new FixedHashRecord(key, LongHashLow, (ulong)key << 20);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-22, AI-23)
    // veľa krátkych behov, úplná kontrola po každej operácii
    private static void RunShort(int seed)
    {
        foreach (int f in BlockingFactors)
        {
            for (int run = 0; run < ShortRuns; run++)
            {
                RunFile(f, seed + run, ShortOperations, 1,
                    rnd => new IntRecord(rnd.Next(0, 8) << rnd.Next(0, 8), rnd.Next()));
            }
            Console.WriteLine($"krátke behy, f={f}, seed={seed} až {seed + ShortRuns - 1}: OK");
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-15)
    private static PersonRecord NewPerson(Random rnd) =>
        new PersonRecord(RandomText(rnd, PersonRecord.MaxIdLength), RandomText(rnd, PersonRecord.MaxNameLength), rnd.Next(0, 120));

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-15)
    private static string RandomText(Random rnd, int maxLength)
    {
        char[] text = new char[rnd.Next(maxLength + 1)];
        for (int i = 0; i < text.Length; i++)
        {
            text[i] = TextAlphabet[rnd.Next(TextAlphabet.Length)];
        }
        return new string(text);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12, AI-26)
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

            Console.WriteLine("=== po vymazaní 18 (voľný blok v strede súboru) ===");
            file.Delete(new IntRecord(18, 0));
            file.Dump(Console.Out);
        }
        finally
        {
            File.Delete(path);
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12, AI-23)
    private static void RunScenario<T>(string name, int blockingFactor, int seed, int operations, Func<Random, T> newRecord)
        where T : class, IRecord<T>
    {
        RandomTester<T> tester = RunFile(blockingFactor, seed, operations, 500, newRecord);
        Console.WriteLine($"{name}, f={blockingFactor}, seed={seed}: OK " +
                          $"(najviac {tester.MaxCount} záznamov, {tester.Deletes} mazaní, " +
                          $"odmietnutých kolízií {tester.RejectedCollisions})");
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12, AI-23)
    private static RandomTester<T> RunFile<T>(int blockingFactor, int seed, int operations, int checkEvery, Func<Random, T> newRecord)
        where T : class, IRecord<T>
    {
        string path = TempPath();
        try
        {
            using DynamicHashFile<T> file = new DynamicHashFile<T>(path, blockingFactor);
            RandomTester<T> tester = new RandomTester<T>(file, newRecord, seed);
            tester.Run(operations, checkEvery);
            return tester;
        }
        finally
        {
            File.Delete(path);
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12)
    private static string TempPath() =>
        Path.Combine(Path.GetTempPath(), "aus2-s2-" + Guid.NewGuid().ToString("N") + ".data");
}
