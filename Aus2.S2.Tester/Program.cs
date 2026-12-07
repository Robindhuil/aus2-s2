using System;
using Aus2.S2.Tester;

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-13)
// slovenské znaky a symboly výpisu sa musia zobraziť správne aj vo Windows konzole
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=== Aus2.S2 Tester ===");

try
{
    FixedTests.TestIntRecord();
}
catch (Exception ex)
{
    Console.WriteLine("Nastala chyba v Test 1: " + ex.Message);
    Environment.ExitCode = 1;
}

try
{
    FixedTests.TestBlock();
}
catch (Exception ex)
{
    Console.WriteLine("Nastala chyba v Test 2: " + ex.Message);
    Environment.ExitCode = 1;
}

try
{
    FixedTests.TestBlockFile();
}
catch (Exception ex)
{
    Console.WriteLine("Nastala chyba v Test 3: " + ex.Message);
    Environment.ExitCode = 1;
}

try
{
    FixedTests.TestEmptyDynamicHashFile();
}
catch (Exception ex)
{
    Console.WriteLine("Nastala chyba v Test 4: " + ex.Message);
    Environment.ExitCode = 1;
}

try
{
    FixedTests.TestInsertWithoutSplit();
}
catch (Exception ex)
{
    Console.WriteLine("Nastala chyba v Test 5: " + ex.Message);
    Environment.ExitCode = 1;
}

try
{
    FixedTests.LectureExample();
}
catch (Exception ex)
{
    Console.WriteLine("Nastala chyba v Test 6: " + ex.Message);
    Environment.ExitCode = 1;
}

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-15)
try
{
    FixedTests.Collision();
}
catch (Exception ex)
{
    Console.WriteLine("Nastala chyba v Test 7: " + ex.Message);
    Environment.ExitCode = 1;
}

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-15)
try
{
    FixedTests.TestPersonRecord();
}
catch (Exception ex)
{
    Console.WriteLine("Nastala chyba v Test 8: " + ex.Message);
    Environment.ExitCode = 1;
}

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-23)
try
{
    FixedTests.TestBlockRemove();
}
catch (Exception ex)
{
    Console.WriteLine("Nastala chyba v Test 9: " + ex.Message);
    Environment.ExitCode = 1;
}

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-23)
try
{
    FixedTests.TestFreeBlocks();
}
catch (Exception ex)
{
    Console.WriteLine("Nastala chyba v Test 10: " + ex.Message);
    Environment.ExitCode = 1;
}

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-23)
try
{
    FixedTests.LectureDelete();
}
catch (Exception ex)
{
    Console.WriteLine("Nastala chyba v Test 11: " + ex.Message);
    Environment.ExitCode = 1;
}

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-23)
try
{
    FixedTests.MultiLevelMerge();
}
catch (Exception ex)
{
    Console.WriteLine("Nastala chyba v Test 12: " + ex.Message);
    Environment.ExitCode = 1;
}

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-41)
try
{
    FixedTests.LongHash();
}
catch (Exception ex)
{
    Console.WriteLine("Nastala chyba v Test 13: " + ex.Message);
    Environment.ExitCode = 1;
}

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-12, AI-23)
// nepovinné argumenty: počet operácií na scenár a seed
try
{
    int operations = args.Length > 0 ? int.Parse(args[0]) : RandomScenarios.DefaultOperations;
    int seed = args.Length > 1 ? int.Parse(args[1]) : RandomScenarios.DefaultSeed;
    RandomScenarios.RunAll(operations, seed);
    RandomScenarios.ShowDump();
}
catch (Exception ex)
{
    Console.WriteLine("Nastala chyba v generátore operácií: " + ex.Message);
    Environment.ExitCode = 1;
}
