using System;
using System.IO;
using Aus2.S2.Storage;
using Aus2.S2.Tester.Records;
using Aus2.S2.Trie;

namespace Aus2.S2.Tester;

public static class FixedTests
{
    public static void TestIntRecord()
    {
        Console.WriteLine("Spúšťam Test 1 pre IntRecord...");

        if (IntRecord.Size != 8)
        {
            throw new Exception("Chyba: Size nesedí s počtom zapísaných bajtov (očakáva sa 8, ale je " + IntRecord.Size + ")");
        }

        IntRecord rec = new IntRecord(10, 250);
        byte[] buffer = new byte[IntRecord.Size];

        rec.WriteTo(buffer);

        IntRecord nacitany = IntRecord.ReadFrom(buffer);

        if (rec.Key != nacitany.Key)
        {
            throw new Exception("Kľúč nesedí! Pôvodný: " + rec.Key + ", načítaný: " + nacitany.Key);
        }

        if (rec.Value != nacitany.Value)
        {
            throw new Exception("Hodnota nesedí! Pôvodná: " + rec.Value + ", načítaná: " + nacitany.Value);
        }

        Console.WriteLine("Test 1 (IntRecord): OK");
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-13)
    public static void TestBlock()
    {
        Console.WriteLine("Spúšťam Test 2 pre Block...");

        int f = 3;
        Block<IntRecord> block = new Block<IntRecord>(f);
        block.NextFree = 10;
        block.PrevFree = 2;

        IntRecord r1 = new IntRecord(42, 999);
        block.Add(r1);

        int blockSize = Block<IntRecord>.SizeInBytes(f);
        byte[] buffer = new byte[blockSize];

        Array.Fill(buffer, (byte)0xEE);

        block.WriteTo(buffer);

        // voľné miesta za jediným platným záznamom musia byť vynulované
        for (int i = Block<IntRecord>.HeaderSize + IntRecord.Size; i < buffer.Length; i++)
        {
            if (buffer[i] != 0)
            {
                throw new Exception("Chyba: WriteTo nevynuloval voľné miesto na bajte " + i + ".");
            }
        }

        Block<IntRecord> loaded = new Block<IntRecord>(f);
        loaded.ReadFrom(buffer);

        if (loaded.ValidCount != block.ValidCount)
        {
            throw new Exception("ValidCount nesedí! Pôvodný: " + block.ValidCount + ", načítaný: " + loaded.ValidCount);
        }

        if (loaded.NextFree != block.NextFree)
        {
            throw new Exception("NextFree nesedí! Pôvodný: " + block.NextFree + ", načítaný: " + loaded.NextFree);
        }

        if (loaded.PrevFree != block.PrevFree)
        {
            throw new Exception("PrevFree nesedí! Pôvodný: " + block.PrevFree + ", načítaný: " + loaded.PrevFree);
        }

        IntRecord loadedR1 = loaded.GetRecord(0);
        if (loadedR1.Key != r1.Key || loadedR1.Value != r1.Value)
        {
            throw new Exception("Záznam na indexe 0 nesedí s pôvodným!");
        }

        Console.WriteLine("Test 2 (Block): OK");
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-13)
    public static void TestBlockFile()
    {
        Console.WriteLine("Spúšťam Test 3 pre BlockFile...");

        string filePath = "test_blockfile.bin";
        try
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            int blockSize = 16;
            using (BlockFile file = new BlockFile(filePath, blockSize))
            {
                byte[] block0 = new byte[blockSize];
                byte[] block2 = new byte[blockSize];

                Array.Fill(block0, (byte)11);
                Array.Fill(block2, (byte)22);

                file.Allocate();
                file.Allocate();
                file.Allocate();

                file.WriteBlock(0, block0);
                file.WriteBlock(2, block2);

                if (file.Writes != 2)
                {
                    throw new Exception("Počítadlo Writes nesedí po dvoch zápisoch! Hodnota: " + file.Writes);
                }

                byte[] read0 = new byte[blockSize];
                byte[] read2 = new byte[blockSize];

                file.ReadBlock(0, read0);
                file.ReadBlock(2, read2);

                if (file.Reads != 2)
                {
                    throw new Exception("Počítadlo Reads nesedí po dvoch čítaniach! Hodnota: " + file.Reads);
                }

                for (int i = 0; i < blockSize; i++)
                {
                    if (read0[i] != block0[i])
                    {
                        throw new Exception("Dáta v bloku 0 nesedia na indexe " + i);
                    }
                    if (read2[i] != block2[i])
                    {
                        throw new Exception("Dáta v bloku 2 nesedia na indexe " + i);
                    }
                }
            }

            Console.WriteLine("Test 3 (BlockFile): OK");
        }
        finally
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }

    public static void TestEmptyDynamicHashFile()
    {
        Console.WriteLine("Spúšťam Test 4 pre GetBit, FindExternal, Find...");

        string filePath = "test_hashfile.bin";
        try
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            using (DynamicHashFile<IntRecord> hashFile = new DynamicHashFile<IntRecord>(filePath, blockingFactor: 2))
            {
                IntRecord key = new IntRecord(99, 0);
                IntRecord? found = hashFile.Find(key);

                if (found != null)
                {
                    throw new Exception("Chyba: prázdny súbor niečo našiel!");
                }

                if (hashFile.Reads != 0)
                {
                    throw new Exception("Chyba: prázdny súbor urobil " + hashFile.Reads + " čítaní (očakáva sa 0)!");
                }
            }

            Console.WriteLine("Test 4 (GetBit, FindExternal, Find): OK");
        }
        finally
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }

    public static void TestInsertWithoutSplit()
    {
        Console.WriteLine("Spúšťam Test 5 pre Insert bez štiepenia...");

        string filePath = "test_insert5.bin";
        try
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            using (DynamicHashFile<IntRecord> hashFile = new DynamicHashFile<IntRecord>(filePath, blockingFactor: 2))
            {
                IntRecord r1 = new IntRecord(10, 100);
                IntRecord r2 = new IntRecord(20, 200);

                bool ok1 = hashFile.Insert(r1);
                bool ok2 = hashFile.Insert(r2);

                if (!ok1 || !ok2)
                {
                    throw new Exception("Vloženie záznamov zlyhalo!");
                }

                if (hashFile.Count != 2)
                {
                    throw new Exception("Count nesedí! Očakáva sa 2, ale je " + hashFile.Count);
                }

                IntRecord? f1 = hashFile.Find(new IntRecord(10, 0));
                IntRecord? f2 = hashFile.Find(new IntRecord(20, 0));

                if (f1 == null || f1.Value != 100)
                {
                    throw new Exception("Prvý záznam sa nenašiel!");
                }
                if (f2 == null || f2.Value != 200)
                {
                    throw new Exception("Druhý záznam sa nenašiel!");
                }

                bool dup = hashFile.Insert(new IntRecord(10, 999));
                if (dup)
                {
                    throw new Exception("Chyba: vloženie duplicitného kľúča vrátilo true namiesto false!");
                }
            }

            Console.WriteLine("Test 5 (Insert bez štiepenia): OK");
        }
        finally
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-9, AI-14)
    // príklad z prednášky (f = 2): overí prenosy, tvar trie a obsah blokov
    public static void LectureExample()
    {
        Console.WriteLine("Spúšťam Test 6 pre LectureExample (27, 18, 39, 36)...");

        int[] keys = { 27, 18, 39, 36 };
        string[] hashes = { "0101", "1110", "0001", "0110" };
        int[] expectedReads = { 0, 1, 1, 1 };
        int[] expectedWrites = { 1, 1, 2, 2 };

        string filePath = "test_lecture.bin";
        try
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            using (DynamicHashFile<FixedHashRecord> hashFile = new DynamicHashFile<FixedHashRecord>(filePath, blockingFactor: 2))
            {
                for (int i = 0; i < keys.Length; i++)
                {
                    long reads = hashFile.Reads;
                    long writes = hashFile.Writes;

                    if (!hashFile.Insert(new FixedHashRecord(keys[i], LectureHash(hashes[i]))))
                    {
                        throw new Exception("Záznam " + keys[i] + " sa nevložil!");
                    }

                    if (hashFile.Reads - reads != expectedReads[i] || hashFile.Writes - writes != expectedWrites[i])
                    {
                        throw new Exception("Vloženie " + keys[i] + " urobilo " + (hashFile.Reads - reads) + " čítaní a " +
                                            (hashFile.Writes - writes) + " zápisov, má " + expectedReads[i] + " a " + expectedWrites[i]);
                    }
                }

                if (hashFile.Count != 4)
                {
                    throw new Exception("Count nesedí, očakáva sa 4, ale je " + hashFile.Count);
                }

                if (hashFile.BlockCount != 3)
                {
                    throw new Exception("Počet blokov nesedí, očakávajú sa 3, ale je " + hashFile.BlockCount);
                }

                if (hashFile.Root is not InternalNode root || root.Parent != null)
                {
                    throw new Exception("Koreň musí byť interný vrchol bez otca!");
                }

                if (root.Left is not InternalNode left || left.Parent != root)
                {
                    throw new Exception("Vrchol 0 musí byť interný a jeho otec musí byť koreň!");
                }

                CheckLectureLeaf(hashFile, left.Left, left, "00", 0, 39);
                CheckLectureLeaf(hashFile, left.Right, left, "01", 2, 27, 36);
                CheckLectureLeaf(hashFile, root.Right, root, "1", 1, 18);

                for (int i = 0; i < keys.Length; i++)
                {
                    long reads = hashFile.Reads;
                    FixedHashRecord? found = hashFile.Find(new FixedHashRecord(keys[i], LectureHash(hashes[i])));

                    if (found == null || found.Key != keys[i] || found.Hash != LectureHash(hashes[i]))
                    {
                        throw new Exception("Záznam " + keys[i] + " sa nenašiel správne!");
                    }

                    if (hashFile.Reads - reads != 1)
                    {
                        throw new Exception("Hľadanie " + keys[i] + " nemalo presne 1 čítanie!");
                    }
                }
            }

            Console.WriteLine("Test 6 (LectureExample): OK");
        }
        finally
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-14)
    // prvý znak reťazca z prednášky je prvý čítaný bit, teda bit 0
    private static ulong LectureHash(string bits)
    {
        ulong hash = 0;
        for (int i = 0; i < bits.Length; i++)
        {
            if (bits[i] == '1')
            {
                hash |= 1UL << i;
            }
        }
        return hash;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-14)
    private static void CheckLectureLeaf(DynamicHashFile<FixedHashRecord> file, TrieNode node, InternalNode parent,
        string prefix, int blockIndex, params int[] keys)
    {
        if (node is not ExternalNode leaf)
        {
            throw new Exception("Vrchol " + prefix + " musí byť externý!");
        }

        if (leaf.Parent != parent)
        {
            throw new Exception("Vrchol " + prefix + " má zlého otca!");
        }

        if (leaf.BlockIndex != blockIndex || leaf.RecordCount != keys.Length)
        {
            throw new Exception("Vrchol " + prefix + ": blok " + leaf.BlockIndex + ", počet " + leaf.RecordCount +
                                ", očakáva sa blok " + blockIndex + ", počet " + keys.Length);
        }

        Block<FixedHashRecord> block = file.ReadBlock(blockIndex);
        if (block.ValidCount != keys.Length)
        {
            throw new Exception("Blok " + blockIndex + " má " + block.ValidCount + " záznamov, očakáva sa " + keys.Length);
        }

        for (int i = 0; i < keys.Length; i++)
        {
            if (block.GetRecord(i).Key != keys[i])
            {
                throw new Exception("Blok " + blockIndex + ", miesto " + i + ": kľúč " + block.GetRecord(i).Key + ", očakáva sa " + keys[i]);
            }
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-2, AI-15)
    // f + 1 záznamov s rovnakým hešom sa odmietne a štruktúra ostane použiteľná
    public static void Collision()
    {
        Console.WriteLine("Spúšťam Test 7 pre Collision...");

        const ulong sameHash = 5;
        const ulong otherHash = 6;

        string filePath = "test_collision.bin";
        try
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            using (DynamicHashFile<FixedHashRecord> hashFile = new DynamicHashFile<FixedHashRecord>(filePath, blockingFactor: 2))
            {
                if (!hashFile.Insert(new FixedHashRecord(1, sameHash)) || !hashFile.Insert(new FixedHashRecord(2, sameHash)))
                {
                    throw new Exception("Prvé dva záznamy sa nevložili!");
                }

                if (hashFile.Insert(new FixedHashRecord(1, sameHash)))
                {
                    throw new Exception("Duplicita v plnom bloku sa nesmie vložiť!");
                }

                long reads = hashFile.Reads;
                long writes = hashFile.Writes;
                bool rejected = false;
                try
                {
                    hashFile.Insert(new FixedHashRecord(3, sameHash));
                }
                catch (InvalidOperationException)
                {
                    rejected = true;
                }

                if (!rejected)
                {
                    throw new Exception("Kolízia sa neodmietla výnimkou!");
                }

                if (hashFile.Reads - reads != 1 || hashFile.Writes != writes)
                {
                    throw new Exception("Kolízia má stáť 1 čítanie a 0 zápisov, bolo " + (hashFile.Reads - reads) +
                                        " a " + (hashFile.Writes - writes));
                }

                if (hashFile.Count != 2 || hashFile.BlockCount != 1)
                {
                    throw new Exception("Kolízia zmenila súbor: Count " + hashFile.Count + ", blokov " + hashFile.BlockCount);
                }

                if (hashFile.Root is not ExternalNode leaf || leaf.RecordCount != 2)
                {
                    throw new Exception("Kolízia zmenila trie!");
                }

                if (hashFile.Find(new FixedHashRecord(3, sameHash)) != null)
                {
                    throw new Exception("Odmietnutý záznam sa nesmie nájsť!");
                }

                if (!hashFile.Insert(new FixedHashRecord(4, otherHash)))
                {
                    throw new Exception("Po kolízii sa nedá vložiť záznam s iným hešom!");
                }

                if (hashFile.Count != 3 || hashFile.BlockCount != 2)
                {
                    throw new Exception("Po štiepení nesedí Count " + hashFile.Count + " alebo počet blokov " + hashFile.BlockCount);
                }

                if (hashFile.Find(new FixedHashRecord(1, sameHash)) == null ||
                    hashFile.Find(new FixedHashRecord(2, sameHash)) == null ||
                    hashFile.Find(new FixedHashRecord(4, otherHash)) == null)
                {
                    throw new Exception("Po kolízii sa stratil pôvodný záznam!");
                }
            }

            Console.WriteLine("Test 7 (Collision): OK");
        }
        finally
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-15)
    // reťazce s diakritikou, krajné dĺžky, deterministický heš a poškodené dáta
    public static void TestPersonRecord()
    {
        Console.WriteLine("Spúšťam Test 8 pre PersonRecord...");

        if (PersonRecord.Size != 66)
        {
            throw new Exception("Size nesedí, očakáva sa 66, ale je " + PersonRecord.Size);
        }

        PersonRecord[] records =
        {
            new PersonRecord("Žilina", "Ľudovít Štúr", 42),
            new PersonRecord("", "", 0),
            new PersonRecord(new string('Ž', PersonRecord.MaxIdLength), new string('č', PersonRecord.MaxNameLength), int.MinValue),
            new PersonRecord("A1", "Eva", int.MaxValue)
        };

        foreach (PersonRecord record in records)
        {
            byte[] zeros = new byte[PersonRecord.Size];
            byte[] filled = new byte[PersonRecord.Size];
            Array.Fill(filled, (byte)0xEE);

            record.WriteTo(zeros);
            record.WriteTo(filled);

            if (!zeros.AsSpan().SequenceEqual(filled))
            {
                throw new Exception("WriteTo nezapísal všetky bajty záznamu " + record);
            }

            PersonRecord loaded = PersonRecord.ReadFrom(zeros);
            if (loaded.Id != record.Id || loaded.Name != record.Name || loaded.Age != record.Age)
            {
                throw new Exception("Prevod na bajty a späť zmenil záznam " + record + " na " + loaded);
            }
        }

        // hodnoty FNV-1a vypočítané mimo programu: heš musí byť rovnaký pri každom spustení
        if (new PersonRecord("", "x", 1).GetHash() != 14695981039346656037UL ||
            new PersonRecord("A1", "x", 1).GetHash() != 12428899836467934845UL ||
            new PersonRecord("Žilina", "x", 1).GetHash() != 16737032150784679512UL)
        {
            throw new Exception("Heš reťazca nesedí s očakávanou hodnotou FNV-1a!");
        }

        PersonRecord first = new PersonRecord("A1", "Eva", 20);
        if (!first.HasSameKey(new PersonRecord("A1", "Iné meno", 99)) || first.HasSameKey(new PersonRecord("a1", "Eva", 20)))
        {
            throw new Exception("HasSameKey musí porovnávať presne Id!");
        }

        if (!Throws<ArgumentException>(() => new PersonRecord(new string('x', PersonRecord.MaxIdLength + 1), "", 0)) ||
            !Throws<ArgumentException>(() => new PersonRecord("", new string('x', PersonRecord.MaxNameLength + 1), 0)))
        {
            throw new Exception("Príliš dlhý text sa musí odmietnuť!");
        }

        byte[] corrupted = new byte[PersonRecord.Size];
        corrupted[0] = PersonRecord.MaxIdLength + 1;
        if (!Throws<InvalidDataException>(() => PersonRecord.ReadFrom(corrupted)))
        {
            throw new Exception("Poškodená dĺžka textu sa musí odmietnuť!");
        }

        Console.WriteLine("Test 8 (PersonRecord): OK");
    }

    // Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-15)
    private static bool Throws<TException>(Action action) where TException : Exception
    {
        try
        {
            action();
            return false;
        }
        catch (TException)
        {
            return true;
        }
    }
}
