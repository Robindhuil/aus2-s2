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

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-13, AI-27)
    public static void TestBlock()
    {
        Console.WriteLine("Spúšťam Test 2 pre Block...");

        int f = 3;
        Block<IntRecord> block = new Block<IntRecord>(f);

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

        IntRecord loadedR1 = loaded.GetRecord(0);
        if (loadedR1.Key != r1.Key || loadedR1.Value != r1.Value)
        {
            throw new Exception("Záznam na indexe 0 nesedí s pôvodným!");
        }

        Console.WriteLine("Test 2 (Block): OK");
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-13)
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

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-41)
    public static void TestEmptyDynamicHashFile()
    {
        Console.WriteLine("Spúšťam Test 4 pre GetHashBit, FindExternal, Find...");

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

            Console.WriteLine("Test 4 (GetHashBit, FindExternal, Find): OK");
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

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-9, AI-14)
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

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-14)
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

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-14)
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

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-2, AI-15)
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

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-15)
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

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-22, AI-23)
    // každá kombinácia f, počtu záznamov a mazanej pozície vrátane neexistujúceho kľúča
    public static void TestBlockRemove()
    {
        Console.WriteLine("Spúšťam Test 9 pre Block.Remove...");

        for (int f = 1; f <= 5; f++)
        {
            for (int count = 0; count <= f; count++)
            {
                for (int position = 0; position <= count; position++)
                {
                    string state = "f=" + f + ", záznamov " + count + ", pozícia " + position;
                    Block<IntRecord> block = new Block<IntRecord>(f);
                    for (int i = 0; i < count; i++)
                    {
                        block.Add(new IntRecord(i, 100 + i));
                    }

                    // iná hodnota než v bloku: záznam sa musí hľadať len podľa kľúča
                    IntRecord? removed = block.Remove(new IntRecord(position, -1));

                    bool exists = position < count;
                    Check(exists ? removed != null && removed.Key == position && removed.Value == 100 + position : removed == null,
                        state + ": Remove vrátil " + removed);
                    Check(block.ValidCount == (exists ? count - 1 : count), state + ": ValidCount je " + block.ValidCount);

                    for (int i = 0; i < count; i++)
                    {
                        IntRecord? found = block.FindByKey(new IntRecord(i, -1));
                        Check(i == position ? found == null : found != null && found.Value == 100 + i,
                            state + ": kľúč " + i + " po mazaní nesedí");
                    }
                }
            }
        }

        Console.WriteLine("Test 9 (Block.Remove): OK");
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-22, AI-23)
    // uvoľnenie v strede a na konci, skrátenie o viac blokov, najnižší voľný blok, neplatné indexy
    public static void TestFreeBlocks()
    {
        Console.WriteLine("Spúšťam Test 10 pre voľné bloky...");

        const int blockSize = 4;
        string filePath = "test_freeblocks.bin";
        try
        {
            File.Delete(filePath);
            using (BlockFile file = new BlockFile(filePath, blockSize))
            {
                byte[] buffer = new byte[blockSize];
                for (int i = 0; i < 70; i++)
                {
                    Check(file.Allocate() == i, "Nový blok má byť na konci súboru!");
                    BitConverter.TryWriteBytes(buffer, i);
                    file.WriteBlock(i, buffer);
                }
                long reads = file.Reads;
                long writes = file.Writes;

                // 31 a 35: hranica a druhá polovica 64-bitového slova
                file.Free(35);
                CheckFree(file, 70, 35);
                file.Free(31);
                CheckFree(file, 70, 31, 35);
                Check(Throws<ArgumentOutOfRangeException>(() => file.Free(35)), "Dvojité uvoľnenie sa musí odmietnuť!");
                Check(Throws<ArgumentOutOfRangeException>(() => file.Free(-1)), "Záporný index sa musí odmietnuť!");
                Check(Throws<ArgumentOutOfRangeException>(() => file.Free(70)), "Index za koncom súboru sa musí odmietnuť!");
                CheckFree(file, 70, 31, 35);

                Check(file.Allocate() == 31, "Pridelí sa najnižší voľný blok 31!");
                Check(file.Allocate() == 35, "Pridelí sa voľný blok 35!");
                CheckFree(file, 70);

                file.Free(68);
                file.Free(67);
                CheckFree(file, 70, 67, 68);
                file.Free(69);
                CheckFree(file, 67);
                Check(file.Reads == reads && file.Writes == writes, "Uvoľnenie a pridelenie bloku nesmie robiť prenosy!");

                // po opätovnom raste nesmú byť nové bloky označené ako voľné
                Check(file.Allocate() == 67, "Nový blok má byť na konci súboru!");
                Check(file.Allocate() == 68, "Nový blok má byť na konci súboru!");
                file.WriteBlock(68, buffer);
                CheckFree(file, 69);

                for (int i = 0; i < 67; i++)
                {
                    file.ReadBlock(i, buffer);
                    Check(BitConverter.ToInt32(buffer) == i, "Blok " + i + " má cudzie dáta!");
                }

                for (int i = 0; i < 69; i++)
                {
                    file.Free(i);
                }
                CheckFree(file, 0);
                Check(Throws<ArgumentOutOfRangeException>(() => file.Free(0)), "V prázdnom súbore niet čo uvoľniť!");
            }

            Console.WriteLine("Test 10 (voľné bloky): OK");
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-22, AI-23)
    private static void CheckFree(BlockFile file, int blockCount, params int[] free)
    {
        Check(file.BlockCount == blockCount, "BlockCount je " + file.BlockCount + ", má byť " + blockCount);
        Check(file.FreeCount == free.Length, "FreeCount je " + file.FreeCount + ", má byť " + free.Length);
        Check(file.Length == (long)blockCount * file.BlockSize, "Dĺžka súboru je " + file.Length);

        for (int i = 0; i < blockCount + 64; i++)
        {
            Check(file.IsFree(i) == (Array.IndexOf(free, i) >= 0), "IsFree(" + i + ") je " + file.IsFree(i));
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-22, AI-23, AI-26)
    // spätné mazanie príkladu z prednášky: prenosy, trie, voľné bloky a skracovanie súboru
    public static void LectureDelete()
    {
        Console.WriteLine("Spúšťam Test 11 pre LectureDelete (39, 27, 18, 36)...");

        string filePath = "test_lecture_delete.bin";
        try
        {
            File.Delete(filePath);
            using (DynamicHashFile<FixedHashRecord> file = new DynamicHashFile<FixedHashRecord>(filePath, blockingFactor: 2))
            {
                FixedHashRecord r27 = new FixedHashRecord(27, LectureHash("0101"));
                FixedHashRecord r18 = new FixedHashRecord(18, LectureHash("1110"));
                FixedHashRecord r39 = new FixedHashRecord(39, LectureHash("0001"));
                FixedHashRecord r36 = new FixedHashRecord(36, LectureHash("0110"));
                foreach (FixedHashRecord record in new[] { r27, r18, r39, r36 })
                {
                    Check(file.Insert(record), "Záznam " + record.Key + " sa nevložil!");
                }

                DeleteFixed(file, new FixedHashRecord(99, LectureHash("0101")), false, 1, 0);
                CheckBlocks(file, 3, 0);

                // vyprázdnený list splynie s bratom bez ďalšieho prenosu
                DeleteFixed(file, r39, true, 1, 0);
                CheckBlocks(file, 3, 1);
                InternalNode? root = file.Root as InternalNode;
                Check(root != null && root.Parent == null, "Po vymazaní 39 musí byť koreň interný!");
                CheckLeaf(root!.Left, root, 2, 2);
                CheckLeaf(root.Right, root, 1, 1);

                // blok 0 je voľný, na disku v ňom ostal záznam 39
                StringWriter dump = new StringWriter();
                file.Dump(dump);
                Check(dump.ToString().Contains("blok 0 @0  voľný") && !dump.ToString().Contains("Key=39"),
                    "Výpis musí označiť voľný blok a nesmie ukázať jeho staré záznamy!");

                // zlúčenie dvoch neprázdnych blokov, ostane nižší index
                DeleteFixed(file, r27, true, 2, 1);
                CheckBlocks(file, 2, 1);
                CheckLeaf(file.Root, null, 1, 2);
                Check(file.Find(r18) != null && file.Find(r36) != null, "Po zlúčení sa stratil záznam!");

                DeleteFixed(file, r18, true, 1, 1);
                CheckBlocks(file, 2, 1);
                CheckLeaf(file.Root, null, 1, 1);

                // posledný záznam: súbor sa skráti aj o voľný blok 0
                DeleteFixed(file, r36, true, 1, 0);
                CheckBlocks(file, 0, 0);
                CheckLeaf(file.Root, null, BlockFile.NoBlock, 0);

                DeleteFixed(file, r36, false, 0, 0);
                Check(file.Insert(r36) && file.Find(r36) != null, "Po zmazaní všetkého sa nedá vkladať!");
            }

            Console.WriteLine("Test 11 (LectureDelete): OK");
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-22, AI-23)
    // zlúčenie cez 10 úrovní naraz stojí rovnako ako cez jednu
    public static void MultiLevelMerge()
    {
        Console.WriteLine("Spúšťam Test 12 pre MultiLevelMerge...");

        FixedHashRecord[] records =
        {
            new FixedHashRecord(1, 0),
            new FixedHashRecord(2, 1UL << 10),
            new FixedHashRecord(3, 1UL << 9)
        };

        // index mazaného záznamu a očakávané prenosy
        foreach (var (deleted, reads, writes) in new[] { (2, 1, 0), (1, 2, 1) })
        {
            string filePath = "test_multilevel.bin";
            try
            {
                File.Delete(filePath);
                using (DynamicHashFile<FixedHashRecord> file = new DynamicHashFile<FixedHashRecord>(filePath, blockingFactor: 2))
                {
                    foreach (FixedHashRecord record in records)
                    {
                        Check(file.Insert(record), "Záznam " + record.Key + " sa nevložil!");
                    }

                    int depth = 0;
                    for (TrieNode node = file.Root; node is InternalNode internalNode; node = internalNode.Left)
                    {
                        depth++;
                    }
                    Check(depth == 10, "Hĺbka trie je " + depth + ", má byť 10");

                    DeleteFixed(file, records[deleted], true, reads, writes);
                    CheckBlocks(file, 1, 0);
                    CheckLeaf(file.Root, null, 0, 2);
                    for (int i = 0; i < records.Length; i++)
                    {
                        Check((file.Find(records[i]) == null) == (i == deleted), "Záznam " + records[i].Key + " po zlúčení nesedí!");
                    }
                }
            }
            finally
            {
                File.Delete(filePath);
            }
        }

        Console.WriteLine("Test 12 (MultiLevelMerge): OK");
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-41)
    // heše sa líšia až v bite 100: trie musí ísť za 64. bit a mazanie ju zlúči späť na koreň
    public static void LongHash()
    {
        Console.WriteLine("Spúšťam Test 13 pre heš dlhší ako 64 bitov...");

        const int differingBit = 100;
        // striedavé bity: prázdni bratia na ceste sú vľavo aj vpravo
        const ulong low = 0xA5A5A5A5A5A5A5A5UL;
        FixedHashRecord first = new FixedHashRecord(1, low);
        FixedHashRecord second = new FixedHashRecord(2, low, 1UL << (differingBit - 64));

        string filePath = "test_long_hash.bin";
        try
        {
            File.Delete(filePath);
            using (DynamicHashFile<FixedHashRecord> file = new DynamicHashFile<FixedHashRecord>(filePath, blockingFactor: 1))
            {
                Check(file.Insert(first), "Prvý záznam sa nevložil!");

                long reads = file.Reads;
                long writes = file.Writes;
                Check(file.Insert(second), "Druhý záznam sa nevložil, heš sa líši až v bite " + differingBit + "!");
                Check(file.Reads - reads == 1 && file.Writes - writes == 2,
                    "Štiepenie urobilo " + (file.Reads - reads) + " čítaní a " + (file.Writes - writes) + " zápisov, má 1 a 2");
                CheckBlocks(file, 2, 0);

                // v hĺbke 0 až 99 idú oba záznamy rovnako, brat mimo cesty je prázdny list bez bloku
                TrieNode node = file.Root;
                for (int depth = 0; depth < differingBit; depth++)
                {
                    Check(node is InternalNode, "Vrchol v hĺbke " + depth + " musí byť interný!");
                    InternalNode internalNode = (InternalNode)node;
                    bool right = first.GetHashBit(depth) == 1;
                    CheckLeaf(right ? internalNode.Left : internalNode.Right, internalNode, BlockFile.NoBlock, 0);
                    node = right ? internalNode.Right : internalNode.Left;
                }

                // v hĺbke 100 sa rozdelia: prvý ostane v pôvodnom bloku 0, druhý dostane nový blok 1
                Check(node is InternalNode, "Vrchol v hĺbke " + differingBit + " musí byť interný!");
                InternalNode split = (InternalNode)node;
                CheckLeaf(split.Left, split, 0, 1);
                CheckLeaf(split.Right, split, 1, 1);

                foreach (FixedHashRecord record in new[] { first, second })
                {
                    reads = file.Reads;
                    FixedHashRecord? found = file.Find(record);
                    Check(found != null && found.HashHigh == record.HashHigh && file.Reads - reads == 1,
                        "Záznam " + record.Key + " sa nenašiel jedným čítaním!");
                }

                StringWriter dump = new StringWriter();
                file.Dump(dump);
                Check(dump.ToString().Contains("hĺbka D=" + (differingBit + 1) + "  L=128"), "Výpis neukazuje hĺbku 101 a L=128!");

                // vyprázdnený list splynie s bratom a potom s prázdnymi listami cez všetkých 100 úrovní
                DeleteFixed(file, second, true, 1, 0);
                CheckBlocks(file, 1, 0);
                CheckLeaf(file.Root, null, 0, 1);
                Check(file.Find(first) != null, "Po zlúčení sa stratil prvý záznam!");
            }

            Console.WriteLine("Test 13 (LongHash): OK");
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-22, AI-23, AI-41)
    private static void DeleteFixed(DynamicHashFile<FixedHashRecord> file, FixedHashRecord key, bool exists, int expectedReads, int expectedWrites)
    {
        long count = file.Count;
        long reads = file.Reads;
        long writes = file.Writes;

        FixedHashRecord? removed = file.Delete(key);

        Check(exists ? removed != null && removed.Key == key.Key && removed.Hash == key.Hash && removed.HashHigh == key.HashHigh
                     : removed == null,
            "Vymazanie " + key.Key + " vrátilo " + removed);
        Check(file.Reads - reads == expectedReads && file.Writes - writes == expectedWrites,
            "Vymazanie " + key.Key + " urobilo " + (file.Reads - reads) + " čítaní a " + (file.Writes - writes) +
            " zápisov, má " + expectedReads + " a " + expectedWrites);
        Check(file.Count == (exists ? count - 1 : count), "Po vymazaní " + key.Key + " je Count " + file.Count);
        Check(file.Find(key) == null, "Vymazaný záznam " + key.Key + " sa stále nájde!");
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-22, AI-23)
    private static void CheckBlocks(DynamicHashFile<FixedHashRecord> file, int blockCount, int freeCount)
    {
        Check(file.BlockCount == blockCount && file.FreeCount == freeCount && file.FileLength == (long)blockCount * file.BlockSize,
            "Blokov " + file.BlockCount + ", voľných " + file.FreeCount + ", dĺžka " + file.FileLength +
            ", očakáva sa blokov " + blockCount + ", voľných " + freeCount);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-22, AI-23)
    private static void CheckLeaf(TrieNode node, InternalNode? parent, int blockIndex, int count)
    {
        Check(node is ExternalNode, "Vrchol musí byť externý!");
        ExternalNode leaf = (ExternalNode)node;
        Check(leaf.Parent == parent, "List s blokom " + leaf.BlockIndex + " má zlého otca!");
        Check(leaf.BlockIndex == blockIndex && leaf.RecordCount == count,
            "List má blok " + leaf.BlockIndex + " a počet " + leaf.RecordCount +
            ", očakáva sa blok " + blockIndex + " a počet " + count);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-23)
    private static void Check(bool condition, string message)
    {
        if (!condition)
        {
            throw new Exception(message);
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-15)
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
