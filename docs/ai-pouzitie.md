# Použitie AI v S2 (podklad pre dokumentáciu)

Priebežný záznam, z ktorého vznikne kapitola o použití AI v dokumentácii S2.
Formát je rovnaký ako v kapitole 9 dokumentácie S1. Kapitola dokumentuje každé použitie AI pri tvorbe kódu S2.

## Pravidlá

- Každý záznam uvádza **použitú AI, prompty, získaný kód alebo informácie a ich využitie**.
- **Prompty sú doslovné**, vrátane preklepov.
- Ak kód vychádza z návrhu alebo pseudokódu od AI, záznam to uvedie.
- Do finálnej dokumentácie patrí ku každému záznamu **obrázok promptu** a **obrázok výsledku**.
  Vykreslia sa zo záznamu konverzácie (JSONL). Dlhé odpovede sa skrátia a označia ako výňatok.
- Každá metóda, na ktorej sa AI aspoň čiastočne podieľala, má v kóde komentár:
  `// Kód vytvorený s pomocou AI, zdokumentované v kapitole 6.2 (AI-n)`.
  Kapitola 6.2 je v `S2-dokumentacia-kontrola-1.docx`.

## Použité nástroje

| AI (model) | Prostredie | Záznamy |
|---|---|---|
| Claude Opus 5.5 (`claude-opus-5-5`, Anthropic) | aplikácia Claude, záložka Code (agent s prístupom k súborom a terminálu), Fedora Linux | AI-1 až AI-15 |

Zdroj konverzácie: `~/.claude/projects/-home-robin-Documents-dev-aus2-aus2/8cf793cd-616f-402c-91ac-338c3126a185.jsonl`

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
