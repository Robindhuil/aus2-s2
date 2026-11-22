using System;
using Aus2.S2.Tester;

// Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-13)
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

// Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-15)
try
{
    FixedTests.Collision();
}
catch (Exception ex)
{
    Console.WriteLine("Nastala chyba v Test 7: " + ex.Message);
    Environment.ExitCode = 1;
}

// Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-15)
try
{
    FixedTests.TestPersonRecord();
}
catch (Exception ex)
{
    Console.WriteLine("Nastala chyba v Test 8: " + ex.Message);
    Environment.ExitCode = 1;
}

// Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-12)
try
{
    RandomScenarios.RunAll();
    RandomScenarios.ShowDump();
}
catch (Exception ex)
{
    Console.WriteLine("Nastala chyba v generátore operácií: " + ex.Message);
    Environment.ExitCode = 1;
}
