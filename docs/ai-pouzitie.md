# Použitie AI v S2 (podklad pre dokumentáciu)

Priebežný záznam, z ktorého vznikne kapitola o použití AI v dokumentácii S2.
Formát je rovnaký ako v kapitole 9 dokumentácie S1. Kapitola dokumentuje každé použitie AI pri tvorbe kódu S2.

## Pravidlá

- Každý záznam uvádza **použitú AI, prompty, získaný kód alebo informácie a ich využitie**.
- **Prompty sú doslovné**, vrátane preklepov.
- Ak kód vychádza z návrhu alebo pseudokódu od AI, záznam to uvedie.
- Dokumentácia k 2. kontrole je podľa rozhodnutia autora bez obrázkov promptov a výsledkov.
- Každá metóda, na ktorej sa AI aspoň čiastočne podieľala, má v kóde komentár:
  `// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-n)`.
  Dokumentácia použitia AI je v `S2-dokumentacia-AI.docx`.

## Použité nástroje

| AI (model) | Prostredie | Záznamy |
|---|---|---|
| Claude Opus 5.5 (`claude-opus-5-5`, Anthropic) | aplikácia Claude, záložka Code (agent s prístupom k súborom a terminálu), Fedora Linux | AI-1 až AI-15 |
| Claude Opus 5.5 (`claude-opus-5-5`, Anthropic) | aplikácia Claude, záložka Code (agent s prístupom k súborom a terminálu), Windows 11 | AI-16 až AI-30 |

Zdroje konverzácií:

- AI-1 až AI-15: `~/.claude/projects/-home-robin-Documents-dev-aus2-aus2/8cf793cd-616f-402c-91ac-338c3126a185.jsonl`
- AI-16 až AI-29: `~/.claude/projects/C--Users-robob-Documents-ROBIN-dev-aus2-s2/c19bc7d6-883b-4b8d-a37f-9c95e4ca3e2f.jsonl`
- AI-30: `~/.claude/projects/C--Users-robob-Documents-ROBIN-dev-aus2-s2/dbc3a962-c009-4fb5-9880-c6cc1aac98b8.jsonl`

---

## AI-1. Zavedenie záznamu o použití AI

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompty:**

> okej od tohto momentu budeme potom davat konverzaciu odteraz do dokumentacie ohladom AI jo?

> Len odteraz

**Získané informácie:**

- rozbor formátu kapitoly 9 z dokumentácie S1
- tento súbor so zápisom pravidiel a prvým záznamom
- kód nevznikol

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** podľa tohto súboru sa bude priebežne viesť použitie AI pri S2.

---

## AI-2. Prázdna kostra projektu

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Vytvor mi prazdnu kostru zakladu projektu. Budeme pracovat tak ze tie dolezite veci doplnam ja a ty och potom len opravujes

**Získaný kód:**

- knižnica `Aus2.S2`: rozhranie `IRecord<T>`, triedy `Block<T>`, `BlockFile`, `TrieNode`, `InternalNode`,
  `ExternalNode` a `DynamicHashFile<T>`
- tester `Aus2.S2.Tester`: záznamy `IntRecord`, `PersonRecord`, `FixedHashRecord`, triedy `FixedTests`
  a `RandomTester<T>`, `Program`
- hotové sú len dátové polia, konštruktory, otvorenie a zatvorenie súboru, výpočet veľkosti bloku
  a `FixedHashRecord.GetHash`; ostatné metódy majú `NotImplementedException` a `TODO`

Rozdelenie tried a signatúry vychádzajú z návrhu v analýze zadania, ktorú vypracovala AI.

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** kostra určuje štruktúru projektu. Logiku metód dopĺňa študent, AI ju následne kontroluje a opravuje.

---

## AI-3. Konzultácia k postupu implementácie

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> nic neimplementuj. Ako by som mal postupovat dalej?

**Získané informácie:**

- poradie dopĺňania metód v kostre
- spôsob overenia každého kroku a miesta, kde hrozia chyby
- kód nevznikol

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** podľa tohto poradia študent dopĺňa logiku metód.

---

## AI-4. Kontrola `IntRecord` a `Block`

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> skontroluj prvy bod aj druhy bod

**Získané informácie:**

- `IntRecord` je funkčný, prevod na bajty a späť prešiel aj pre krajné hodnoty `int`
- `Block.WriteTo` nezapisuje neplatné miesta, preto `TestBlock` zlyhá a v bloku ostávajú staré dáta z buffera
- oprava navrhnutá v komentári (cyklus po `BlockingFactor`) skončí výnimkou `NullReferenceException`;
  funguje zapísať platné záznamy a zvyšok miest vynulovať
- menšie pripomienky: zbytočné alokácie, chýbajúca kontrola `ValidCount`, návratový kód testera
- kontrola prebehla na kópii mimo repozitára, kód projektu AI nezmenila

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Odpoveď študenta:**

> Opravím sám

**Využitie:** študent podľa výsledkov upraví `Block.WriteTo`.

---

## AI-5. Kontrola opraveného `Block.WriteTo`

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> skontroluj teraz

**Získané informácie:**

- oprava `Block.WriteTo`, ktorú spravil študent, je správna a oba jeho testy prechádzajú
- 20 000 náhodných prevodov bloku (f = 1 až 20, aj krajné hodnoty `int`) prebehlo bez chyby
- voľné miesta sú vynulované a zápis neprekročí koniec bloku
- `BlockFile` ešte nie je implementovaný
- kontrola prebehla na kópii mimo repozitára, kód projektu AI nezmenila

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** body 1 a 2 postupu sú overené, študent pokračuje triedou `BlockFile`.

---

## AI-6. Kontrola `BlockFile` a vyhľadávania

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> okej skontroluj dalsie moje zmeny pravdepodobne to ale nebude dobre

**Získané informácie:**

- `BlockFile.ReadBlock` zvyšuje `Writes` namiesto `Reads`, preto zlyháva test 3
- `DynamicHashFile.Find` nekontroluje prázdny externý vrchol a číta blok -1, preto zlyháva test 4
- `GetBit`, `FindExternal` a prevody blokov v `DynamicHashFile` fungujú správne
- odporúčania: kontrola dĺžky buffera a indexu v `BlockFile`, `Free` nemá potichu nič nerobiť,
  `GetBit` pri indexe 64 sa vráti na bit 0
- kontrola prebehla na kópii mimo repozitára, kód projektu AI nezmenila

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** študent podľa výsledkov upraví `BlockFile` a `Find`.

---

## AI-7. Kontrola opráv `BlockFile` a `Find`

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> okej malo by to byt v poriadku

**Získané informácie:**

- obe opravy, ktoré spravil študent, sú správne a všetky štyri jeho testy prechádzajú
- `Find` robí pri neprázdnom vrchole 1 čítanie a pri vrchole bez bloku 0 prenosov
- nepovinné odporúčania k `BlockFile` (dĺžka buffera, nealokovaný index, prázdny `Free`) ostávajú otvorené
- kontrola prebehla na kópii mimo repozitára, kód projektu AI nezmenila

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** body 3 a 4 postupu sú overené, študent pokračuje metódou `Insert`.

---

## AI-8. Prehľad zostávajúcej práce

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Okej co este zoastava?

**Získané informácie:**

- prehľad stavu: `IntRecord`, `Block`, `BlockFile` (bez `Free`), `GetBit`, `FindExternal` a `Find` sú hotové
- zostáva `Insert`, štiepenie, `FixedHashRecord`, pevné testy, `Dump`, `RandomTester` a `PersonRecord`
- kód nevznikol

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** študent podľa prehľadu pokračuje v implementácii.

---

## AI-9. Kontrola `Insert` a štiepenia

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> okej to bola fuska skontroluj

**Získané informácie:**

- `Insert` vracia pri duplicitnom kľúči `true` namiesto `false`
- pri kolízii sa záznam potichu stratí, hoci `Insert` vráti `true`
- nové listy po štiepení nemajú nastaveného otca, ďalšie štiepenie preto prepíše koreň a stratí záznamy
- test `LectureExample` používa hash z `IntRecord`, nie hodnoty z prednášky, preto neoveruje strom z prednášky
- z viacerých súborov zmizli komentáre o použití AI
- po troch opravách na kópii prešiel náhodný test (f = 1 až 10, štyri typy hešu) vrátane kontroly invariantov
- kontrola prebehla na kópii mimo repozitára, kód projektu AI nezmenila

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** študent podľa výsledkov opraví `Insert` a `SplitAndInsert`.

---

## AI-10. Kontrola opráv štiepenia a návrat komentárov o AI

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> opravil som chyby a ano vrat tie ai komentare

**Získaný kód:**

- 34 komentárov o použití AI v súboroch `DynamicHashFile`, `Block`, `BlockFile`, `IntRecord`, `Program`
  a `FixedTests`; každý uvádza záznamy, ktoré sa danej metódy týkajú
- logika kódu sa nezmenila, po odstránení týchto komentárov sú súbory identické s verziou študenta

**Získané informácie:**

- opravy návratovej hodnoty pri duplicite a otca nových listov sú správne
- náhodný test prešiel pre f = 1 až 10 pri hešoch bez kolízie
- pri kolízii `SplitAndInsert` stále potichu skončí a `Insert` vráti `true`, záznam sa stratí
- `LectureExample` stále používa `IntRecord`, nie hodnoty hešu z prednášky

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** študent opraví správanie pri kolízii a test príkladu z prednášky.

---

## AI-11. Kontrola opravy kolízie

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> opraviil som tu chybu s koliziou kukni to

**Získané informácie:**

- oprava, ktorú spravil študent, je správna: pri kolízii `SplitAndInsert` vyhodí výnimku pred zmenou trie
- všetkých šesť testov študenta prechádza
- náhodný test prešiel vo všetkých 20 scenároch (f = 1, 2, 3, 5, 10 a štyri typy hešu), vrátane kontroly
  trie, blokov a počtu prenosov; odmietnutá kolízia nič nezapísala ani nezmenila počet záznamov
- kontrola prebehla na kópii mimo repozitára, kód projektu AI nezmenila

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** vkladanie so štiepením je overené, študent pokračuje testom príkladu z prednášky a výpisom.

---

## AI-12. Sekvenčný výpis a generátor operácií

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Dump a randomtester dopracuj ty

**Získaný kód (celý vytvorila AI):**

- `DynamicHashFile.Dump` s pomocnými metódami `GetTrieStats`, `DumpTrie`, `DumpBlocks` a `FormatBits`, bez rekurzie
- `RandomTester<T>`: náhodné vkladanie a hľadanie, porovnanie s referenciou, kontrola počtu prenosov,
  úplná kontrola trie, blokov a veľkosti súboru, výpis seedu a posledných operácií pri chybe
- `RandomScenarios`: 15 scenárov (f = 1, 2, 3, 5, 10; náhodné kľúče, malý rozsah kľúčov, zlý heš) a ukážka výpisu
- `BadHashRecord`: záznam so zámerne zlým hešom na testovanie kolízií
- `CheckFailedException`, spustenie scenárov v `Program.cs`
- úpravy existujúceho kódu: `GetBit` a `ReadBlock` sú `internal`, pribudli vlastnosti `BlockCount`, `BlockSize`,
  `FileLength` a `BlockFile.Length`

**Overenie:** všetkých 15 scenárov prešlo. Tester odhalil všetkých 13 chýb, ktoré boli zámerne vložené do kópie kódu.

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** výpis a generátor operácií sú súčasťou odovzdávaného projektu a slúžia na preukázanie funkčnosti.

---

## AI-13. Kompletný review a oprava menších chýb

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> okej sprav kompletny review a tie malickosti oprav

**Získané informácie:** review našiel 10 problémov, 9 opravila AI. Neopravený ostal test `LectureExample`,
ktorý stále neoveruje strom z prednášky.

**Získaný kód (opravy od AI):**

- `BlockFile`: kontrola indexu a dĺžky buffera (`CheckAccess`), `Free` vyhadzuje `NotImplementedException`
- `Block` a `IntRecord`: prevod na bajty bez zbytočných alokácií, `Block.ReadFrom` overuje `ValidCount`
- `DynamicHashFile`: počty sa menia až po zápise, pri štiepení sa najprv zapisuje nový blok
- `FixedHashRecord` a `PersonRecord`: `ToString` pre sekvenčný výpis
- `Program`: návratový kód pri zlyhaní testu a kódovanie UTF-8 pre konzolu
- `FixedTests`: `TestBlock` kontroluje len voľné miesta, `TestBlockFile` najprv alokuje bloky

**Overenie:** prešlo 6 pevných testov, 15 scenárov generátora a 20 ďalších náhodných scenárov. Každá poistka
a správanie pri zlyhanom zápise boli overené na kópii kódu.

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** opravy sú súčasťou odovzdávaného projektu.

---

## AI-14. `FixedHashRecord` a test príkladu z prednášky

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Dorob to ty

(odpoveď na otázku AI, kto dorobí `FixedHashRecord` a test z prednášky)

**Získaný kód (celý vytvorila AI):**

- `FixedHashRecord`: `Size`, `HasSameKey`, `WriteTo` a `ReadFrom`
- `FixedTests.LectureExample` prepísaný na hešové hodnoty z prednášky, s pomocnými metódami `LectureHash`
  a `CheckLectureLeaf`; overuje počet prenosov, tvar trie, otcov, adresy a obsah blokov

**Overenie:** prešlo všetkých 6 pevných testov a 15 scenárov generátora. Test odhalil všetkých 10 chýb,
ktoré boli zámerne vložené do kópie kódu. Prevod `FixedHashRecord` prešiel pre 100 000 náhodných hodnôt.

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** test overuje príklad z prednášky a slúži ako ukážka pri kontrole.

---

## AI-15. Test kolízie a záznam s reťazcami

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Áno, dorob

(odpoveď na otázku AI, či má dorobiť `Collision` a `PersonRecord`)

**Získaný kód (celý vytvorila AI):**

- `PersonRecord`: záznam s pevnou veľkosťou 66 B, reťazce s uloženou dĺžkou, deterministický heš FNV-1a 64-bit,
  kontrola dĺžky textu pri vytvorení aj čítaní
- `FixedTests.Collision` a `FixedTests.TestPersonRecord` s pomocnou metódou `Throws`
- `RandomScenarios`: scenár so záznamami s reťazcami pre f = 1, 2, 3, 5, 10
- spustenie testov 7 a 8 v `Program.cs`

**Overenie:** prešlo všetkých 8 pevných testov a 20 scenárov generátora. Testy 7 a 8 odhalili všetkých 12 chýb,
ktoré boli zámerne vložené do kópie kódu. Heš reťazca bol rovnaký v dvoch samostatných spusteniach programu.

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** test kolízie a `PersonRecord` preukazujú správanie pri kolízii a funkčnosť na rôznych typoch dát.

---

## AI-16. Analýza zadania druhej časti

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> [zadanie S2-2026-2027-2.pdf] sprav analyzu nic neimplementuj

**Získané informácie:**

- rozbor zadania, stav kódu a čo treba zmeniť kvôli mazaniu
- pseudokód mazania so zlučovaním a počty prenosov (najviac 2 čítania a 1 zápis)
- návrh evidencie voľných blokov v operačnej pamäti (bitmapa) a pravidlá skrátenia súboru
- návrh POI časti: dva hešovacie súbory (podľa polohy a podľa ID), záznamy, počty prístupov operácií 1 až 5
- počty prenosov boli overené simuláciou v operačnej pamäti mimo repozitára (2,14 milióna mazaní)
- kód projektu nevznikol

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** podľa pseudokódu vznikla kostra mazania (AI-17), zvyšok slúži ako podklad pre ďalšiu prácu.

---

## AI-17. Kostra mazania a uvoľňovania blokov

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> sprav hrubu kostru venujeme sa najpv delete a free

**Získaný kód:**

- signatúry a kroky v komentároch: `Block.Remove`, `BlockFile.Free`, `IsFree`, `SetFree`, `DynamicHashFile.Delete`,
  `MergeAndStore` a `GetExternalSibling`; telá majú `NotImplementedException` a `TODO`
- polia `_freeBits` a `FreeCount`, začiatočné hodnoty premenných v `MergeAndStore`, `TODO` v `Allocate`
- `ReplaceNode` berie `TrieNode` namiesto konkrétnych typov, telo sa nezmenilo

Kostra vychádza z pseudokódu z AI-16.

**Overenie:** pôvodných 8 pevných testov a 20 scenárov prechádza. Kroky kostry AI overila tak, že ich vyplnila na kópii
mimo repozitára a pustila náhodný test vkladania a mazania (asi 500 000 operácií). Táto kópia nie je súčasťou projektu.

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** kostra určuje rozdelenie mazania na metódy, logiku dopĺňa študent.

---

## AI-18. Kontrola `Block.Remove`

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> skontroluj moju implementaciu

**Získané informácie:**

- z kostry AI-17 je doplnená len metóda `Block.Remove`, ostatné metódy sú ešte prázdne
- cyklus ide po `_records.Length` namiesto `ValidCount`, v neplnom bloku preto končí `NullReferenceException`
- posledný platný záznam je na indexe `ValidCount - 1`, nie `ValidCount`; v plnom bloku to končí
  `IndexOutOfRangeException`, v neplnom by sa záznam prepísal na `null`
- menšie pripomienky: po presune nastaviť uvoľnené miesto na `null`, po nájdení ukončiť cyklus
- z 55 kombinácií f = 1 až 5, počtu záznamov a pozície prešlo 5; po oprave oboch chýb na kópii prešlo všetkých 55
- pôvodných 8 pevných testov a 20 scenárov prechádza, ale `Remove` nevolajú
- kontrola prebehla na kópii mimo repozitára, kód projektu AI nezmenila

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** podľa výsledkov sa opraví `Block.Remove`.

---

## AI-19. Kontrola opravy `Block.Remove`

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> opravil som to skontroluj znova

**Získané informácie:**

- oprava `Block.Remove`, ktorú spravil študent, je správna, obe chyby z AI-18 sú odstránené
- prešlo všetkých 55 kombinácií f = 1 až 5, počtu záznamov a pozície
- prešiel milión náhodných vložení a mazaní v bloku (f = 1 až 20) s prevodom na bajty a späť po každom kroku
- pôvodných 8 pevných testov a 20 scenárov prechádza
- ostatné metódy kostry z AI-17 sú ešte prázdne
- kontrola prebehla na kópii mimo repozitára, kód projektu AI nezmenila

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** `Block.Remove` je overený, študent pokračuje správou voľných blokov.

---

## AI-20. Kontrola správy voľných blokov v `BlockFile`

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> skontroluj mi prosim dalsie moje implementacie

**Získané informácie:**

- študent doplnil `Allocate`, `Free`, `IsFree` a `SetFree`; postup je správny, sú v ňom chyby:
  - `IsFree`: hranica `>` namiesto `>=`, preto prvé volanie `Free` vždy skončí výnimkou
  - `IsFree`: výsledok masky sa porovnáva s 1, správne funguje len bit 0
  - `SetFree`: zoznam sa predĺži o jeden prvok menej, než treba
  - `SetFree`: posun `1 << n` sa počíta v `int`, od bitu 31 označí nesprávne bloky
  - `Allocate`: po pridelení voľného bloku sa nezníži `FreeCount`
  - `Free`: prijme index rovný `BlockCount`
  - `Free`: dĺžka súboru sa násobí v `int`, nad 2 GB končí výnimkou alebo skráti súbor na nesprávnu dĺžku
- chýbajúca podmienka `BlockCount > 0` v cykle `Free` po oprave ostatných chýb nič nepokazí
- každá chyba bola overená samostatne na kópii; po oprave všetkých prešlo 72 664 náhodných operácií proti modelu
- kontrola prebehla na kópii mimo repozitára, kód projektu AI nezmenila

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** podľa výsledkov sa opraví `BlockFile`.

---

## AI-21. Oprava správy voľných blokov v `BlockFile`

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Oprav ty

(odpoveď na otázku AI, kto opraví chyby z AI-20)

**Získaný kód (opravy od AI v kóde, ktorý napísal študent):**

- `IsFree`: hranica `>=`, výsledok masky sa porovnáva `!= 0`
- `SetFree`: zoznam sa predĺži až po potrebný prvok (`<=`), posun `1UL << n`
- `Allocate`: po pridelení voľného bloku sa zníži `FreeCount`
- `Free`: hranica `>=`, dĺžka súboru sa násobí v `long`, v cykle pribudla podmienka `BlockCount > 0`
- komentáre o použití AI nad týmito metódami

Postup metód sa nezmenil.

**Overenie:** 72 664 náhodných operácií proti modelu, neplatné indexy, súbor nad 2 GB, pôvodných 8 pevných testov
a 20 scenárov. Celé mazanie prešlo 497 241 operáciami na kópii s dočasnou verziou `Delete` od AI, ktorá nie je
súčasťou projektu.

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** opravená správa voľných blokov je súčasťou odovzdávaného projektu, študent pokračuje metódou `Delete`.

---

## AI-22. Návrh obsahu testera pre mazanie

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> co v testeri vsetko budeme musiet obsiahnut?

**Získané informácie:**

- operácie generátora pre mazanie, fázy rastu a zmenšovania, kontroly po operácii a úplná kontrola štruktúry
- presná predpoveď počtu prenosov mazania z počtu záznamov v liste a v jeho bratovi
- návrh pevných testov s očakávanými hodnotami: mazanie príkladu z prednášky a zlúčenie cez 10 úrovní
- slabé miesta doterajšieho testera
- hodnoty a predpoveď (1 000 000 operácií) boli overené na kópii s dočasnou verziou `Delete` od AI, ktorá nie je
  súčasťou projektu
- kód projektu nevznikol

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** podľa návrhu sa doplní tester.

---

## AI-23. Tester mazania a kontrola `Delete`

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> 1. GetExternalSibling: najmenšia, pár riadkov.
> 2. Delete: krátka, štyri kroky.
>
> som dorobil a teraz mozes dopracovat ten tester

(prvé dva riadky študent skopíroval z odpovede AI)

**Získané informácie:**

- `GetExternalSibling` a `Delete`, ktoré napísal študent, sú správne

**Získaný kód (celý vytvorila AI podľa návrhu z AI-22):**

- `RandomTester`: operácie vymaž existujúci, vymaž neexistujúci a vymaž s opätovným vložením, fázy rastu a zmenšovania,
  zmazanie všetkého na konci, presný počet prenosov mazania, kontrola voľných blokov a bratov, kontrola, že sa
  voľné bloky použijú prednostne a že `Find` a `Delete` nevracajú svoj argument
- `RandomScenarios`: scenár kľúčov s dlhým spoločným prefixom, krátke behy s kontrolou po každej operácii,
  voliteľný počet operácií a seed z príkazového riadka
- `FixedTests`: testy 9 až 12 (`Block.Remove`, voľné bloky, spätné mazanie príkladu z prednášky, zlúčenie cez 10 úrovní)
- `DynamicHashFile`: `FreeCount` a `IsFree` sprístupnené pre tester

**Overenie:** na kópii s dočasnou verziou `MergeAndStore` od AI, ktorá nie je súčasťou projektu, prešlo 12 pevných testov,
5 000 krátkych behov a 25 scenárov po 40 000 operácií. Tester odhalil všetkých 43 chýb, ktoré boli zámerne vložené
do kópie kódu, generátor sám 40 z nich.

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** tester preukazuje funkčnosť mazania pri druhej kontrole.

---

## AI-24. Kontrola `MergeAndStore`

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompty:**

> snazil som sa nejake zbuchat MergeAndStore skontroluj to ako som na tom

> naco spustas testy ked tam mam errory. Venujme sa kodu haloo

**Získané informácie:**

- rozdelenie metódy, ktorú napísal študent, je správne
- tri chyby prekladu: `GetRecord[i]`, chýbajúca bodkočiarka a chýbajúca čiarka
- hranica zlučovania `>=` namiesto `>`, súčet presne f sa nezlúčil
- `count` sa zvyšoval pred výberom vetvy, pri prázdnom liste by sa uvoľnil blok brata s platnými záznamami
- `keptIndex` sa prepísal skôr, než sa z neho vypočítal `freedIndex`
- `Free` sa volal pred zápisom a zmenou trie
- kontrola prebehla čítaním kódu, kód projektu AI nezmenila

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** podľa výsledkov sa opraví `MergeAndStore`.

---

## AI-25. Oprava `MergeAndStore`

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Oprav ty

(odpoveď na otázku AI, kto opraví chyby z AI-24)

**Získaný kód (opravy od AI v kóde, ktorý napísal študent):**

- opravené tri chyby prekladu
- hranica `>`, zvýšenie `count` na konci cyklu, výpočet `freedIndex` pred zmenou `keptIndex`, `Free` na konci metódy

**Overenie:** prešlo všetkých 12 pevných testov, 5 000 krátkych behov a 25 scenárov po 40 000 operácií (356 536 mazaní).
Zlyhaný zápis pri zlučovaní bol overený na kópii: záznamy, trie aj počet blokov ostali nezmenené.

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** opravená metóda je súčasťou odovzdávaného projektu, mazanie je funkčné.

---

## AI-26. Voľné bloky vo výpise

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Áno, uprav Dump

(odpoveď na otázku AI, či má upraviť `Dump`)

**Získaný kód (celý vytvorila AI):**

- `Dump` vypíše v hlavičke počet voľných blokov, `DumpBlocks` označí voľný blok a nevypíše jeho staré záznamy
- `RandomScenarios.ShowDump`: ukážka výpisu po vymazaní záznamu s voľným blokom v strede súboru
- `FixedTests.LectureDelete`: kontrola výpisu voľného bloku

**Overenie:** prešlo všetkých 12 pevných testov, krátke behy aj 25 scenárov. Bez úpravy `Dump` test 11 na kópii zlyhal.

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** výpis správne zobrazuje stav súboru po mazaní.

---

## AI-27. Dokončenie kódu k druhej kontrole

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> okej finalizujme vsetko v kode najprv za mna je to vsetko ok

**Získaný kód (úpravy od AI):**

- `Block`: odstránené nepoužívané `NextFree` a `PrevFree`, hlavička bloku má 4 B namiesto 12 B; odstránená nepoužívaná
  metóda `Clear`
- `DumpBlocks` a `TestBlock` upravené podľa novej hlavičky
- doplnené komentáre o použití AI nad `Block.Remove`, `Delete` a `GetExternalSibling`

**Overenie:** riešenie sa preloží v Debug aj Release bez varovaní. V Release prešlo všetkých 12 pevných testov, krátke
behy a 25 scenárov (356 536 mazaní), v Debug to isté s 3 000 operáciami na scenár.

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** konečný stav kódu odovzdávaného k druhej kontrole.

---

## AI-28. Prehľad zostávajúcej práce a postup pri `MergeAndStore`

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompty:**

> ku 2. kontrole pracu už chýba len ten tester?

> Posledny nam zostava MergeAndStore?

(záznam je doplnený dodatočne; prvý prompt patrí časovo medzi AI-22 a AI-23, druhý medzi AI-23 a AI-24)

**Získané informácie:**

- prehľad hotových a chýbajúcich častí pred druhou kontrolou a odporúčané poradie
- postup pri `MergeAndStore`: najprv kroky bez cyklu, potom cyklus, poradie krokov v jednom kole cyklu
- kód nevznikol

**Využitie:** podľa postupu študent napísal prvú verziu `MergeAndStore`.

---

## AI-29. Dokumentácia použitia AI

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompty:**

> Sprav ale tentokrat to budu dve dokumentacie jedna bude o AI pouziti a druha o praci.  Sprav celu dokumentaciu o AI pouziti iba zatial

> proste ju sprav ziadne obrazky nekresli mame malo tokenov

**Získaný výstup:**

- dokument `S2-dokumentacia-AI.docx` zostavený z týchto záznamov
- odkazy v komentároch kódu zmenené z kapitoly 6.2 na dokumentáciu použitia AI, kód sa nezmenil

**Využitie:** samostatná dokumentácia použitia AI odovzdávaná k druhej kontrole.

---

## AI-30. Analýza zadania a plán dokončenia S2

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> [zadanie S2-2026-2027-2.pdf, program predmetu AUS2] ideme pracovat na posledom zadani semestralnej prace S2. Precitaj si zadanie a pravidla vypracovania a sprav analyzu. Sprav roadmapu co treba vsetko spravit ake vystupy ocakavame a akym pristupom budeme postupovat. Jedine opravy z minulych kontrol je ze by sme nemali zadavat limit 64 bitov a teda mali by sme pracovat bez limitu. Co sa tykaa ostatnych veci nic vytknute nebolo. Nic neimplementujeme iba sa zatial rozpravame. Cela nasa konverzacia bude aj vedena v dokumentacii.

**Získané informácie:**

- porovnanie zadania a pravidiel predmetu so stavom kódu po druhej kontrole: hotové je jadro (vloženie, vyhľadanie,
  mazanie so zlučovaním, evidencia voľných blokov v operačnej pamäti, sekvenčný výpis, tester), chýba celá aplikácia
  POI Manager, finálna dokumentácia práce, obrázky v dokumentácii použitia AI a spustiteľný súbor
- upozornenie na termín odovzdania (pondelok 7. 12. 2026 o 12:00) a na to, že chýbajúca náležitosť sa počíta ako
  meškanie
- návrh odstránenia limitu 64 bitov: heš ako neobmedzená postupnosť bitov po 64-bitových častiach
  (`GetHash(int part)`), zoznam miest v kóde a testoch, ktoré zmena zasiahne, a povinnosť zdôvodniť zmenu
  v dokumentácii
- návrh POI časti: hešovací súbor podľa polohy s celými záznamami a hešovací súbor podľa ID so záznamom
  (id, poloha), porovnanie s troma alternatívami, podmienka f ≥ 2 pre súbor podľa polohy, potrebné rozšírenia jadra
- odhad počtu prístupov do súborov pri operáciách 1 až 5 (overí sa počítadlami čítaní a zápisov)
- plán práce po fázach s výstupmi, spôsob spolupráce a riziká (obrázky v dokumentácii AI, .NET 10 na školských PC,
  `Stack<T>` a pravidlo vlastných údajových štruktúr, uloženie indexu pri reštarte programu)
- kód nevznikol

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** podklad pre rozhodnutia a postup pri dokončení S2.

---

## AI-31. Návrh odstránenia limitu 64 bitov

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Okej najprv prejdime k oprave toho čo máme. Tých 64 bitov... Ako pôjdeme na to? Ktoré časti kódu sa budú meniť? Aj vysvetli

**Získané informácie:**

- vysvetlenie súčasného limitu: `GetHash()` vracia `ulong`, trie siaha najviac do hĺbky 64 a pri zhode všetkých
  64 bitov sa vkladanie odmietne; kontrola musí byť vopred aj preto, že v C# je `hash >> 64` to isté ako `hash >> 0`
- tri varianty: bit hešu na požiadanie s dĺžkou určenou typom záznamu (`static abstract int HashBits`,
  `int GetHashBit(int index)`), heš ako pole bajtov ľubovoľnej dĺžky a nekonečná postupnosť 64-bitových častí;
  posledný variant je zamietnutý, lebo pri zázname s rovnakým hešovacím kľúčom (dva body POI na jednej polohe)
  by štiepenie nikdy neskončilo
- odporúčaný je prvý variant, zdôvodnenie, prečo štiepenie vždy skončí, a prečo hĺbka trie nepresiahne `HashBits`
- zoznam zmien: `IRecord`, štyri miesta v `DynamicHashFile` (`FindExternal`, `SplitAndInsert`, kontrola kolízie,
  výpis), štyri testovacie záznamy, `RandomTester`, `FixedTests` a nový test hešu dlhšieho ako 64 bitov
- čo sa nemení: `Block`, `BlockFile` (64 v bitmape voľných blokov je veľkosť slova), vrcholy trie, mazanie
  so zlučovaním
- postup a rozdelenie práce, kód nevznikol

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** podklad pre úpravu jadra po pripomienke z kontroly a pre zdôvodnenie zmeny v dokumentácii.

---

## AI-32. Výber variantu a prerušená úprava kódu

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompty:**

> Pojdeme s variantou A

> Zle si ma pochopil nechcem aby si hned upravoval kod stale sa len rozpravame a zmeny robim zvacsa len ja

**Získaný výstup:**

- AI začala upravovať testovacie záznamy (`IntRecord`, `BadHashRecord`, `PersonRecord`) podľa variantu A, študent
  úpravy odmietol skôr, ako sa zapísali
- kód nevznikol, v projekte sa nič nezmenilo

**Využitie:** dohodnutý variant A. Zmeny v kóde robí študent, AI ich vysvetľuje a kontroluje.

---

## AI-33. Postup pri zmene rozhrania `IRecord`

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Áno, krok 1

**Získané informácie:**

- čo v `IRecord` nahradiť: `ulong GetHash()` nahradia `static abstract int HashBits { get; }`
  a `int GetHashBit(int index)`
- zdôvodnenie: dĺžka hešu je vlastnosť typu ako `Size`, `int` 0/1 kvôli súčasnému porovnaniu `bit == 0`,
  poradie bitov ostáva (bit 0 sa číta v koreni), požiadavka rovnakého hešu po reštarte ostáva
- návrh komentárov a doplnenie odkazu na AI-31 v komentári rozhrania
- ktoré chyby prekladu sa po zmene očakávajú a v ktorom kroku zmiznú
- kód nevznikol, úpravu robí študent

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** podľa postupu študent upraví rozhranie `IRecord`.

---

## AI-34. Kontrola zmeneného rozhrania `IRecord`

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Hotovo, skontroluj

**Získané informácie:**

- signatúry `static abstract int HashBits { get; }` a `int GetHashBit(int index)` sú správne a `GetHash()` je
  z rozhrania odstránené
- nové členy nemajú komentár; spolu s `GetHash()` zmizla aj požiadavka, aby rovnaký kľúč dal rovnaký heš
  po reštarte programu, odporúčané ju vrátiť
- komentár o použití AI nad rozhraním stále odkazuje len na AI-2, odporúčané doplniť AI-31
- preklad sa nespúšťal, chyby v záznamoch, jadre a testeri sú v tomto kroku očakávané
- kontrola len čítaním, kód projektu AI nezmenila

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** študent podľa pripomienok doplní komentáre v `IRecord` a pokračuje krokom 2.

---

## AI-35. Postup pri úprave testovacích záznamov

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Áno, krok 2

**Získané informácie:**

- `IntRecord`: heš sú bity kľúča (`HashBits = 32`); prvých 32 bitov je rovnakých ako pri pôvodnom `(ulong)Key`,
  preto sa tvar trie ani výsledky testov nezmenia
- `BadHashRecord`: `HashBits = 3`, kolízie sú rovnaké ako pri pôvodnom `Key & 7`
- `PersonRecord`: `HashBits = 64`, bity z FNV-1a; `GetHash()` ostáva ako vlastná metóda kvôli testu hodnôt
- `FixedHashRecord`: heš 128 bitov (pribudne `HashHigh` s predvolenou hodnotou 0, veľkosť 20 B), aby sa dal
  otestovať heš, ktorý sa líši až za 64. bitom; doterajšie volania konštruktora ostávajú platné
- upozornenie na posun v C# (počet sa berie modulo 32 pri `int` a modulo 64 pri `ulong`) a prečo tu nevadí
- ktoré chyby prekladu po kroku 2 ostanú (`DynamicHashFile`, `RandomTester`)
- kód nevznikol, úpravu robí študent

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** podľa postupu študent upraví štyri testovacie záznamy.

---

## AI-36. Kontrola upravených testovacích záznamov

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Hotovo, skontroluj

**Získané informácie:**

- logika všetkých štyroch záznamov je správna: bity `IntRecord` a `BadHashRecord` zodpovedajú pôvodnému hešu,
  `PersonRecord` berie bity z FNV-1a, `FixedHashRecord` číta bity 64 až 127 z `HashHigh` s odčítaním 64,
  zápis a čítanie 20 B sedia s `Size`
- žiadny z ôsmich nových členov nemá komentár o použití AI, hoci vznikli podľa postupu od AI (AI-35); pri zmenených
  metódach `FixedHashRecord` chýba odkaz na AI-35
- v `IRecord` stále chýbajú komentáre k novým členom a odkaz na AI-31 (z AI-34)
- preklad sa nespúšťal, jadro sa ešte nepreloží, a preto sa nepreloží ani tester
- kontrola len čítaním, kód projektu AI nezmenila

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** študent doplní komentáre o použití AI a pokračuje krokom 3.

---

## AI-37. Postup pri úprave jadra `DynamicHashFile`

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Áno, krok 3

**Získané informácie:**

- zoznam miest s číslami riadkov: zmazať konštantu `HashBits` a metódu `GetBit`, `FindExternal` prijme záznam
  namiesto `ulong`, tri volania v `Insert`, `Find` a `Delete`, kontrola kolízie a cyklus v `SplitAndInsert`,
  výpis (`Dump`, `DumpBlocks`, `FormatBits`)
- tvar novej pomocnej metódy `SameHash`, ktorá porovná všetkých `T.HashBits` bitov
- prečo je kontrola kolízie pred štiepením nutná: bez nej by sa pri zhodných hešoch cyklus štiepenia pýtal na bity
  za koncom hešu a nikdy by neskončil
- prečo `FindExternal` nepotrebuje kontrolu hĺbky: listy sú najviac v hĺbke `T.HashBits`
- čo sa nemení (mazanie so zlučovaním, vrcholy trie, výpis trie, práca s blokmi) a ako overiť preklad samotného jadra
- kód nevznikol, úpravu robí študent

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** podľa postupu študent upraví `DynamicHashFile`.

---

## AI-38. Kontrola upraveného jadra `DynamicHashFile`

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Hotovo, skontroluj

**Získané informácie:**

- všetkých šesť miest je upravených správne: bez konštanty `HashBits` a metódy `GetBit`, `FindExternal` prijíma
  záznam, kontrola kolízie porovnáva celý heš cez `SameHash`, cyklus štiepenia a výpis čítajú `GetHashBit`
- samotné jadro sa preložilo bez chýb a bez varovaní
- `SameHash` nemá popis ani komentár o použití AI; pri zmenených metódach chýba odkaz na AI-37
- komentár pri `InternalsVisibleTo` ešte spomína bity, ktoré tester už berie zo záznamu
- otvorené z AI-34 a AI-36: komentáre v `IRecord` a komentáre o použití AI v testovacích záznamoch
- testy sa nespúšťali, tester sa nepreloží až do kroku 4
- kontrola čítaním a prekladom jadra, kód projektu AI nezmenila

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** jadro je pripravené, študent pokračuje krokom 4 (`RandomTester`).

---

## AI-39. Postup pri úprave `RandomTester`

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Áno, krok 4

**Získané informácie:**

- zoznam miest s číslami riadkov: referenčný slovník `_byHash` s kľúčom typu `string`, nová pomocná metóda
  `HashText` (celý heš ako text bitov), `ExpectedDeleteTransfers`, cesta v `CheckAll` a `CheckExternal` ako reťazec
  namiesto `ulong`, kontrola hĺbky cez `T.HashBits`
- prečo `ulong` ako kľúč ani ako cesta nestačí: heš môže mať viac ako 64 bitov a `1UL << depth` sa pri hĺbke 64
  a viac zacyklí; prečo text a nie pole bajtov (slovník porovnáva polia podľa odkazu)
- po kroku 4 sa preloží celé riešenie; keďže sa bity hešu doterajších záznamov nezmenili, výsledky testov
  s rovnakým seedom majú byť rovnaké ako pred zmenou
- kód nevznikol, úpravu robí študent

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** podľa postupu študent upraví `RandomTester`.

---

## AI-40. Kontrola `RandomTester` a porovnanie testov s pôvodnou verziou

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Hotovo, skontroluj

**Získané informácie:**

- všetky miesta v `RandomTester` sú upravené správne: slovník s kľúčom `string`, `HashText`, zostup trie
  v `ExpectedDeleteTransfers`, cesta ako reťazec v `CheckAll` a `CheckExternal`, kontrola hĺbky cez `T.HashBits`
- `HashText` nemá popis ani komentár o použití AI; pri zmenených metódach chýba odkaz na AI-39
- celé riešenie sa preložilo v Release bez chýb a bez varovaní
- tester bežal súčasne v upravenej verzii a v pôvodnej verzii z commitu `3e8565d` (kópia mimo repozitára),
  výstupy sa porovnali
- obe verzie prešli: 12 pevných testov, krátke behy a 25 scenárov (40 000 operácií na scenár, seed 12345);
  výstupy sa zhodujú riadok po riadku okrem hlavičky ukážkového výpisu, kde je pri `IntRecord` namiesto `L=64`
  teraz `L=32`; počty záznamov, mazaní aj odmietnutých kolízií sú rovnaké
- hĺbku trie za 64. bitom tento beh ešte neoveruje, to je úlohou nového testu v kroku 5

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** overenie, že odstránenie limitu 64 bitov nezmenilo správanie doterajších záznamov.

---

## AI-41. Test hešu dlhšieho ako 64 bitov a doplnenie komentárov

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> dopln ten test ty aj komentare

**Získaný kód (úpravy od AI):**

- `FixedTests.LongHash` (test 13): dva záznamy s f = 1, ktorých heše sa líšia až v bite 100; overuje 1 čítanie
  a 2 zápisy pri štiepení, reťaz 100 interných vrcholov s prázdnymi bratmi, rozdelenie v hĺbke 100, hľadanie jedným
  čítaním, hlavičku výpisu (`hĺbka D=101  L=128`) a zlúčenie trie späť na koreň po vymazaní (1 čítanie, 0 zápisov)
- `RandomScenarios`: scenár „heš dlhší ako 64 bitov“ pre f = 1, 2, 3, 5, 10 so záznamami `FixedHashRecord`, ktorých
  heš závisí len od kľúča a prvých 84 bitov je spoločných
- `DeleteFixed` porovnáva aj `HashHigh`, test 13 je zaradený v `Program`, názov testu 4 už nespomína `GetBit`
- komentáre o použití AI pri nových členoch záznamov (AI-35), pri `SameHash` (AI-37), `HashText` (AI-39) a odkazy
  na AI-35, AI-37 a AI-39 pri zmenených metódach; komentáre k `HashBits` a `GetHashBit` v `IRecord` vrátane
  požiadavky na rovnaký heš po reštarte; opravený komentár pri `InternalsVisibleTo`
- pri úprave cez `sed` sa v štyroch súboroch zmenili konce riadkov na LF, AI ich vrátila na CRLF

**Overenie:** riešenie sa preloží v Debug aj Release bez varovaní. Prešlo všetkých 13 pevných testov, krátke behy
a 30 scenárov (40 000 operácií na scenár, seed 12345), z toho 5 nových scenárov s trie hlbšou ako 84. Na kópii mimo
repozitára bolo porovnanie v `SameHash` zámerne obmedzené na 64 bitov a test 13 zlyhal s hlásením
„Kolízia: záznamy majú rovnaký heš.“, test teda limit 64 bitov odhalí.

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** dokončenie opravy limitu 64 bitov po pripomienke z kontroly.
