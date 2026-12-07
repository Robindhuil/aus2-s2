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

---

## AI-42. Poradie prác na časti POI

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Ideme ďalej na POI časť podľa roadmapy. podme odzaciatku odporucas robit najprv GUI alebo pracovat na logike?

**Získané informácie:**

- odporúčanie začať logikou a GUI robiť nakoniec ako tenkú vrstvu nad fasádou; výnimkou je návrh rozhrania
  fasády, ktorý má byť prvý, lebo z neho vychádzajú testy aj GUI
- zdôvodnenie: zadanie vyžaduje dôsledné oddelenie jadra od GUI, logika sa dá overiť testerom bez GUI, hodnotí sa
  najmä návrh štruktúr a správnosť operácií, tabuľka počtu prístupov potrebuje hotovú logiku a GUI z S1 sa dá z veľkej
  časti prevziať
- navrhnuté poradie: návrh záznamov a fasády, rozšírenie jadra, záznamy POI, fasáda s operáciami 1 až 5, generátor
  a CSV, uloženie indexu, GUI
- kód nevznikol

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** poradie prác na časti POI.

---

## AI-43. Návrh záznamov POI

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Áno, návrh

**Získané informácie:**

- dva hešovacie súbory: P podľa polohy s celými záznamami `PoiRecord` (74 B) a I podľa ID so záznamami
  `PoiIdRecord` (id a poloha, 12 B)
- súradnice ako `int` v stotisícinách stupňa namiesto `double`: presne 5 desatinných miest zo zadania, presná zhoda
  pre kľúč, polovičná veľkosť; dátumy ako `long` (ticks) zaokrúhlené na sekundy, aby CSV nemenilo hodnoty;
  texty s dĺžkou a znakmi UTF-16 ako v `PersonRecord`; id typu `int` z počítadla, ktoré sa nikdy nepoužije znova
- heš v P: poloha zbalená do 64 bitov a premiešaná bijektívnou funkciou, takže sa zhodujú len body na tej istej polohe;
  z toho podmienka f ≥ 2 pre súbor P; heš v I: priamo bity id, pri postupných id dáva vyvážený trie
- `PoiRecord` slúži aj ako doménový objekt pre GUI, oddelená trieda `Poi` nie je potrebná
- otvorené otázky na neskôr: oddeľovač `;` v textoch pre CSV, predvolené blokovacie faktory
- kód nevznikol

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** podklad pre návrh fasády a rozšírenia jadra.

---

## AI-44. Súradnice: `double` alebo `int`

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> double by nebol lepsi?

**Získané informácie:**

- spresnenie z AI-43: ten istý text sa vždy prevedie na ten istý `double`; riziko vzniká pri vypočítaných hodnotách
  (generátor, aritmetika) a pri `-0.0`, ktoré sa rovná `0.0`, ale má iné bity
- `double` je prirodzený typ, zodpovedá zadaniu aj S1 a nevyžaduje prevod pri vstupe a výstupe; cenou je
  zaokrúhlenie na 5 desatinných miest a náhrada `-0.0` na jednom mieste (konštruktor `PoiRecord`), 8 B navyše
  v každom zázname a heš polohy so 128 bitmi, aby ostal bijektívny
- `int` je presný sám od seba a menší, cenou je prevod pri vstupe a výstupe a vysvetlenie pri obhajobe
- záver: technicky je bezpečnejší `int`, `double` je správna voľba, ak sa normalizuje v konštruktore
- kód nevznikol

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** podklad pre rozhodnutie o type súradníc.

---

## AI-45. Presnosť súradníc podľa odpovede na fóre

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> je tu otazka z forum:
> Dobrý deň, v zadaní sa píše, že výpis POI bodov je na 5 desatinných miest. Je to OK, pokiaľ sú záznamy aj ukladané s presnosťou na 5 desatinných miest? (používateľ zadá 48.123456789, uloží sa 48.12345 a ďalej sa pracuje s touto hodnotou naprieč celým systémom)
>
> a odpoved bola "Ano. Presne tak. Presnosť je vždy 5 miest." cize tymto je to jasne ako postupujeme dalej

**Získané informácie:**

- príklad z fóra hodnotu orezáva (48.123456789 na 48.12345), nezaokrúhľuje (to by dalo 48.12346); navrhnuté je
  postupovať presne podľa schváleného príkladu, záporné hodnoty orezávať smerom k nule
- orezanie v `double` je nespoľahlivé (`x * 100000` môže dať 4812344,999…), preto sa vstup z formulára aj z CSV
  prevedie cez `decimal`, oreže sa v `decimal` a až potom sa uloží ako `double`
- konštruktor `PoiRecord` hodnotu len zarovná na mriežku 0,00001 (`Math.Round(x * 100000) / 100000`) a nahradí `-0.0`;
  operácia je idempotentná, takže hodnota prečítaná z disku sa nezmení; generátor tvorí priamo hodnoty na mriežke
- pracovný predpoklad: súradnice ako `double`, záznam P má 82 B, záznam I 20 B, heš polohy 128 bitov
- kód nevznikol

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** pravidlo presnosti súradníc pre celý systém.

---

## AI-46. Návrh fasády `PoiDatabase` a rozšírení jadra

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Áno, orežať

**Získané informácie:**

- rozhodnutie: súradnice ako `double` orezané na 5 desatinných miest
- moduly v knižnici `Aus2.S2` (priečinok `Poi`): `PoiRecord`, `PoiIdRecord`, `Coordinates` (prevod textu na
  orezanú súradnicu a formát výpisu), `PoiDatabase` (operácie 1 až 5, výpis, počítadlá), `PoiCsv`, `PoiGenerator`;
  GUI v samostatnom projekte volá len tieto triedy
- metódy fasády a kroky každej operácie v súboroch P a I, poradie zápisov a vrátenie vloženia do P, ak zlyhá I
- rozšírenia `DynamicHashFile`: `MaxSameHash` (najviac k záznamov s rovnakým hešom, pre P k = 2, podmienka
  f ≥ k), `FindAll` (všetky záznamy s rovnakým hešom ako vzor), `Update` (náhrada záznamu s rovnakým kľúčom),
  `GetAll` (sekvenčný prechod obsadenými blokmi pre CSV)
- počty prístupov operácií 1 až 5 pri navrhnutých rozšíreniach
- návrh zakázať `;` a koniec riadku v názve a opise namiesto escapovania v CSV
- kód nevznikol

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** návrh rozhrania medzi jadrom, logikou POI a GUI.

---

## AI-47. Uloženie indexu pri reštarte programu

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Áno, sedí

**Získané informácie:**

- návrh fasády a rozšírení jadra z AI-46 je schválený
- tri možnosti pre reštart programu: bez uloženia indexu (dáta prežijú len cez CSV), uloženie indexu do textového
  súboru pri zatvorení a načítanie pri otvorení, obnovenie trie z blokov; posledná je zamietnutá, lebo z blokov sa
  nedá zistiť hĺbka listu ani prázdne listy
- odporúčaná je druhá možnosť s minimom údajov: blokovací faktor a trie v preorder (interný vrchol, list s indexom
  bloku a počtom záznamov); počet záznamov, počet blokov a voľné bloky sa dajú odvodiť, takže sa neukladajú; súbor
  POI navyše uloží `nextId`
- textový formát sa dá v GUI zobraziť priamo ako ďalší súbor databázy; zápis aj čítanie trie bez rekurzie (zásobník)
- kód nevznikol

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** podklad pre rozhodnutie o uložení indexu.

---

## AI-48. Uloženie dát len cez CSV

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> len cez csv by mi davalo vacsi zmysel ci?

**Získané informácie:**

- uloženie len cez CSV je obhájiteľné: zadanie S2 určuje CSV ako spôsob uloženia a načítania dát a všeobecné
  požiadavky hovoria o uložení stavu do textového súboru vo formáte, ktorý stanoví vyučujúci
- výhody: menej kódu, žiadny ďalší súbor na výpis, nič navyše na vysvetľovanie
- podmienky: pri zatvorení programu sa ponúkne uloženie do CSV, ak sú neuložené zmeny (ako v S1), program začína
  novou databázou alebo načítaním CSV a dokumentácia jednou vetou vysvetlí, prečo sa trie neukladá
- uloženie indexu sa dá doplniť neskôr bez zmeny ostatného návrhu, ak by ho cvičiaci požadoval
- kód nevznikol

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** podklad pre rozhodnutie o uložení dát.

---

## AI-49. Spísanie návrhu aplikácie POI Manager

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Áno, spíš

**Získaný výstup:**

- dokument `docs/S2-navrh-poi.md` so súhrnom rozhodnutí z AI-30 až AI-48: zmena hešu bez limitu 64 bitov a jej
  zdôvodnenie, dva hešovacie súbory a zamietnuté alternatívy, polia a heše záznamov, pravidlo orezania súradníc,
  rozšírenia `DynamicHashFile`, moduly, fasáda `PoiDatabase`, počty prístupov operácií 1 až 5, CSV a generátor,
  uloženie dát len cez CSV, GUI, poradie implementácie a otvorené otázky
- spresnenie hešu polohy: bity 0 až 63 sú `mix64(latBits ^ mix64(lonBits))`, bity 64 až 127 sú `mix64(lonBits)`;
  zobrazenie je bijektívne a prvých 64 bitov závisí od oboch súradníc
- blokovacie faktory pre blok približne 4 KB: P f = 49, I f = 204
- kód nevznikol

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** podklad pre implementáciu časti POI a pre kapitolu o údajových štruktúrach v dokumentácii práce.

---

## AI-50. Postup pri rozšíreniach jadra

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Návrh sedí, krok 1

**Získané informácie:**

- poradie a tvar štyroch rozšírení `DynamicHashFile`: `FindAll`, `Update` s novou metódou `Block.Replace`, `GetAll`
  ako postupný prechod (`yield return`) a `MaxSameHash` v konštruktore a v `Insert`
- prečo stačí jeden list: záznamy s rovnakým celým hešom majú v trie rovnakú cestu, preto `FindAll` aj kontrola
  `MaxSameHash` vidia všetky v jednom bloku, ktorý sa aj tak číta
- `MaxSameHash` ako `int?`: `null` zachová doterajšie správanie (kolízia výnimkou), hodnota k musí spĺňať 1 ≤ k ≤ f
- počty prístupov každého rozšírenia a návrh pevných testov
- kód nevznikol, úpravu robí študent

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** podľa postupu študent doplní rozšírenia jadra.

---

## AI-51. Kontrola rozšírení jadra

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Hotovo, skontroluj

**Získané informácie:**

- riešenie sa preloží v Release bez chýb a varovaní; testy sa nespúšťali, lebo doterajšie testy nové metódy
  nepoužívajú a kontrola našla chyby
- `Insert`: podmienka `sameCount > MaxSameHash` pustí o jeden záznam viac (pri k = 2 vloží tretí bod na polohu
  a pri k = f potom štiepenie skončí výnimkou „Kolízia“); správne je `>=`
- konštruktor nekontroluje dolnú hranicu k ≥ 1
- `FindAll` vracia všetky záznamy bloku bez porovnania `SameHash`, operácia 1 by vrátila aj body na iných polohách
- `Update` zapíše blok aj vtedy, keď záznam nenašiel (zápis navyše oproti návrhu)
- `GetAll` nepreskakuje voľné bloky; vo voľnom bloku ostávajú na disku staré záznamy, takže do CSV by sa dostali
  vymazané body
- nové metódy nemajú popis ani komentár o použití AI, pri konštruktore a `Insert` chýba odkaz na AI-50
- kontrola čítaním a prekladom, kód projektu AI nezmenila

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** študent opraví chyby v rozšíreniach jadra.

---

## AI-52. Oprava rozšírení jadra a postup pri záznamoch POI

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> oprav chyby a pojdeme na krok 2

**Získaný kód (úpravy od AI):**

- `Insert`: podmienka limitu `sameCount >= MaxSameHash`, komentár, prečo stačí jeden blok
- konštruktor: kontrola 1 ≤ k ≤ f so slovenskou správou
- `FindAll`: do výsledku idú len záznamy so `SameHash` voči vzoru
- `Update`: blok sa zapíše len po úspešnom `Replace`
- `GetAll`: voľné bloky sa preskočia
- popisy a komentáre o použití AI pri `FindAll`, `Update`, `GetAll`, `Block.Replace`, konštruktore a `Insert`

**Overenie:** samostatný overovací program mimo repozitára (15 kontrol, všetky prešli): limit k = 2 odmietne tretí
záznam s rovnakým hešom za 1 čítanie a 0 zápisov, `FindAll` vráti 2 záznamy za 1 čítanie a pre iný heš v tom istom
liste 0 záznamov, neplatné k vyhodí výnimku, `Update` stojí 0/0, 1/1 a 1/0 prenosov podľa situácie, `GetAll` po
mazaní so 6 voľnými blokmi vráti presne 34 platných záznamov za 34 čítaní. Riešenie sa preloží v Debug aj Release
bez varovaní a celý tester (13 pevných testov, krátke behy, 30 scenárov) prešiel.

**Získané informácie (krok 2):**

- `Coordinates`: `Parse` prečíta text ako `decimal`, oreže na 5 miest a vráti `k / 100000.0` (správne zaokrúhlené
  delenie celého čísla, bez `-0.0`); `Normalize` zarovná na mriežku a `-0.0` nahradí `0.0`; `Format` s 5 desatinnými
  miestami
- `PoiRecord`: rozloženie 82 B s posunmi polí, kontrola dĺžky textov v konštruktore, obchodné pravidlá (povinný názov,
  `;`, rozsah súradníc) až vo fasáde, zarovnanie súradníc a času na sekundy v konštruktore, heš 128 bitov z `mix64`
  vypočítaný v konštruktore, vzor na hľadanie
- `PoiIdRecord`: 20 B, heš sú bity `Id`
- presun pomocných metód pre texty z `PersonRecord` do jadra, aby ich používali oba záznamy
- návrh testov kroku 2

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** opravené rozšírenia jadra; podľa postupu študent napíše `Coordinates` a záznamy POI.

---

## AI-53. Kontrola `Coordinates` a záznamov POI

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Hotovo, skontroluj

**Získané informácie:**

- riešenie sa preloží v Release bez chýb a varovaní; presun textových metód do `FixedText` a ich použitie
  v `PersonRecord` sú správne; rozloženie `PoiRecord` (82 B) a prevod na bajty a späť sedia
- `PoiIdRecord.ReadFrom` číta `Lon` od bajtu 8 namiesto 12; overovací program ukázal namiesto 18.73941 nezmyselné číslo
- `Coordinates.Parse` oreže v `double`; overovací program prešiel všetkých 36 000 001 hodnôt s 5 desatinnými miestami
  od −180 po 180 a 2 738 912 z nich dalo predchádzajúcu hodnotu (napr. „-167.77208“ na −167.77207, najmenšia
  zasiahnutá hodnota 0.00007)
- `Parse("-0.000001")` aj `Normalize(-0.0)` vracajú `-0.0`, `Format` vypíše „-0.00000“ a heš sa líši od polohy 0.0
- odchýlky od návrhu: dolná polovica hešu je len `Mix64(latBits)`, body s rovnakou zemepisnou šírkou majú spoločných
  prvých 64 bitov; čas sa v konštruktore nezaokrúhľuje na sekundy; `PoiIdRecord` neupravuje súradnice
- nové súbory nemajú popisy ani komentáre o použití AI
- tester sa nespúšťal; overovacie programy bežali mimo repozitára, kód projektu AI nezmenila

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** študent opraví chyby v `Coordinates` a záznamoch POI.

---

## AI-54. Kontrola opravených `Coordinates` a záznamov POI

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> opravil som prosim skontroluj

**Získané informácie:**

- všetkých šesť pripomienok z AI-53 je opravených: `Parse` cez `decimal`, `Normalize` bez `-0.0`, `Lon`
  v `PoiIdRecord` od bajtu 12, dolná polovica hešu `Mix64(latBits ^ Mix64(lonBits))`, čas orezaný na sekundy,
  `PoiIdRecord` upravuje súradnice
- overovací program mimo repozitára (13 kontrol, všetky prešli): `Parse` dá správnu hodnotu pre všetkých
  36 000 001 hodnôt s 5 desatinnými miestami od −180 po 180 aj pre ich 9-miestne predĺženia, `Normalize` je na nich
  idempotentný, príklad z fóra sa oreže aj pre záporné hodnoty, `-0.0` sa nahradí `0.0` a heš je rovnaký ako pre 0.0,
  desatinná čiarka vyhodí `FormatException`, oba záznamy prežijú prevod na bajty a späť, `WriteTo` zapíše všetkých
  82 bajtov, pri rovnakej zemepisnej šírke sa heš líši už v prvom bite a 200 000 rôznych polôh v SR má rôznu dolnú
  polovicu hešu
- stále chýbajú popisy a komentáre o použití AI v nových súboroch a pri zmenených metódach `PersonRecord`
- riešenie sa preloží v Debug aj Release bez varovaní a celý tester (13 pevných testov, krátke behy, 30 scenárov)
  po zmene `PersonRecord` prešiel
- kontrola čítaním a overovacími programami, kód projektu AI nezmenila

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** `Coordinates` a záznamy POI sú hotové, chýbajú komentáre; ďalej nasleduje fasáda `PoiDatabase`.

---

## AI-55. Komentáre v záznamoch POI a postup pri fasáde `PoiDatabase`

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> doplň komentáre a pojdeme na krok 3

**Získaný kód (úpravy od AI):**

- popisy a komentáre o použití AI v `Coordinates`, `PoiRecord`, `PoiIdRecord` a `FixedText` (vrátane zdôvodnenia
  orezania v `decimal`, náhrady `-0.0`, bijektívnosti hešu a funkcie `Mix64`) a odkaz na AI-52 pri `WriteTo`
  a `ReadFrom` v `PersonRecord`; kód metód sa nezmenil
- konce riadkov v prepísaných súboroch vrátené na CRLF

**Overenie:** krátky overovací program mimo repozitára (prevod záznamov, orezanie, `-0.0`, heš pri rovnakej šírke)
dal rovnaké výsledky ako pred doplnením komentárov. Riešenie sa preloží v Debug aj Release bez varovaní a celý
tester (13 pevných testov, krátke behy, 30 scenárov) prešiel.

**Získané informácie (krok 3):**

- konštruktor fasády: priečinok, f súboru P (najmenej 2) a f súboru I, zmazanie starých súborov, `MaxSameHash = 2`
  pre P, uvoľnenie súboru P, ak vytvorenie súboru I zlyhá
- metódy operácií 1 až 5 s poradím krokov, kontrola vstupu so slovenskými správami, vrátenie vloženia do P pri chybe I,
  `nextId` zvýšený až po úspechu
- `Import` pre CSV s pôvodným id a dátumami v opačnom poradí (najprv I kvôli duplicitnému id, potom P) a s dôvodom
  odmietnutia; `GetAll`, výpis oboch súborov, počítadlá prenosov, príznak neuložených zmien
- návrh pevných testov a náhodného testera fasády proti referencii v operačnej pamäti

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** komentáre v záznamoch POI; podľa postupu študent napíše fasádu `PoiDatabase`.

---

## AI-56. Kontrola fasády `PoiDatabase`

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Hotovo, skontroluj

**Získané informácie:**

- riešenie sa preloží v Release bez chýb a varovaní
- overovací program mimo repozitára: operácie `Add`, `FindByPosition`, `FindById`, `Update` a `Delete` sú správne;
  20 000 náhodných operácií porovnaných s referenciou v pamäti (5 861 bodov, 415 odmietnutých tretích bodov na polohe)
  prešlo vrátane počtu prístupov podľa tabuľky v návrhu; tretí bod na polohe stojí 1 čítanie a nespotrebuje id
- `Import` pri odmietnutí v súbore P nevráti späť vloženie do súboru I: id ostane v I, `FindById` vráti `null`
  a ďalší import s tým istým id na inej polohe sa odmietne ako duplicitný
- `Import` nekontroluje texty ani rozsah súradníc
- `CheckTexts` pustí názov len z medzier a nekontroluje `;` a koniec riadku v opise (pokazilo by to CSV)
- `CheckPosition` odmieta hraničné hodnoty ±90 a ±180, hoci správa hovorí „od -90 do 90“
- správa výnimky obsahuje anglický dodatok „(Parameter 'name')“, lebo sa zadáva názov parametra
- pri nekonzistencii súborov `FindById` a `Delete` ticho vrátia `null` namiesto výnimky
- chýbajú popisy a komentáre o použití AI
- kontrola čítaním a overovacím programom, kód projektu AI nezmenila

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** študent opraví chyby vo fasáde.

---

## AI-57. Oprava fasády `PoiDatabase`

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Oprav to ty

**Získaný kód (úpravy od AI):**

- `Import`: kontrola textov a polohy (správa výnimky je dôvod odmietnutia), id musí byť kladné, pri odmietnutí
  alebo výnimke v súbore P sa zápis do súboru I vráti
- `CheckTexts`: názov nesmie byť len z medzier, `;` a koniec riadku sa kontrolujú v názve aj v opise
- `CheckPosition`: hraničné hodnoty ±90 a ±180 sú platné, `NaN` sa odmietne
- výnimky pre GUI bez názvu parametra (bez dodatku „(Parameter 'name')“), kontrola blokovacích faktorov
  so slovenskou správou pred vytvorením súborov
- `FindById` a `Delete` pri nekonzistencii súborov vyhodia `InvalidDataException`
- verejné konštanty `PositionFileName` a `IdFileName`, pomocné metódy `IdKey` a `Inconsistent`
- popisy a komentáre o použití AI pri triede a všetkých metódach

**Overenie:** overovací program mimo repozitára (16 kontrol, všetky prešli): odmietnutý import vráti zápis do I
a id sa dá použiť na inej polohe, import odmietne duplicitné id, prázdny názov, polohu mimo rozsahu a id 0; hraničné
hodnoty sa dajú vložiť; `;` a koniec riadku v opise, názov z medzier, `NaN` a zlé blokovacie faktory sa odmietnu;
20 000 náhodných operácií vrátane importu (5 729 bodov, 404 odmietnutých tretích bodov, 1 256 odmietnutých importov)
sedí s referenciou v pamäti aj s počtom prístupov. Riešenie sa preloží bez varovaní.

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** fasáda `PoiDatabase` je hotová; ďalej nasleduje `PoiCsv` a `PoiGenerator`.

---

## AI-58. Postup pri CSV a generátore

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Ideme na krok 4

**Získané informácie:**

- úprava `PoiDatabase.Import`, aby prijímal jednotlivé polia namiesto hotového `PoiRecord`: kontrola vstupu tak
  prebehne skôr, ako konštruktor záznamu vyhodí výnimku s anglickým dodatkom, a ostane na jednom mieste
- `PoiCsv.Save`: hlavička, riadok na bod cez `GetAll`, súradnice cez `Coordinates.Format`, dátumy
  `yyyy-MM-dd HH:mm:ss`, zápis do dočasného súboru a premenovanie (ako v S1), potom `MarkSaved`
- `PoiCsv.Load`: len do prázdnej databázy, čítanie po riadkoch (malá RAM), iná hlavička odmietne celý súbor, chybný
  riadok sa preskočí a do zoznamu chýb ide číslo riadku a slovenský dôvod, prázdne riadky sa preskočia
- `PoiGenerator.Generate`: zadaný počet bodov cez `Add` na mriežke 0,00001 v ohraničení SR z S1, krátke názvy
  a opisy do 10 a 12 znakov, asi 10 % bodov na polohu, kde je zatiaľ jeden bod, opakovanie pri náhodnej plnej polohe,
  seed pre opakovateľný beh
- návrh testov: uloženie a načítanie vráti rovnaké body, chybné riadky CSV, generátor bez tretieho bodu na polohe
- kód nevznikol, úpravu robí študent

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** podľa postupu študent napíše `PoiCsv` a `PoiGenerator`.

---

## AI-59. Kontrola CSV a generátora

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Hotovo, skontroluj

**Získané informácie:**

- úprava `Import` na jednotlivé polia je správna; riešenie sa preloží bez chýb a varovaní
- overovací program mimo repozitára: uloženie a načítanie vráti rovnaké body vrátane diakritiky a `NextId`, chybné
  riadky (počet polí, id, šírka „48,1“, dátum, dlhý názov, duplicitné id, tretí bod na polohe) sa nahlásia so
  slovenskou správou a dobré riadky sa načítajú, zlá hlavička odmietne celý súbor, žiadna poloha nemá viac ako 2 body
- `PoiGenerator` nevyradí polohu zo zoznamu po vložení druhého bodu a pri odmietnutí neskúša znova: `Generate(2000)`
  vložil len 1 976 bodov
- `Save` ani `Load` nevolajú `MarkSaved`, po uložení aj po načítaní ostane `HasUnsavedChanges = true`
- číslo riadku v chybách je o 1 menšie ako riadok v súbore (hlavička sa nepočíta)
- chýbajú popisy a komentáre o použití AI v `PoiCsv` a `PoiGenerator`, pri `Import` chýba odkaz na AI-58
- kontrola čítaním a overovacím programom, kód projektu AI nezmenila

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** podklad pre opravu CSV a generátora.

---

## AI-60. Oprava CSV a generátora

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Oprav to ty

**Získaný kód (úpravy od AI):**

- `PoiGenerator.Generate`: cyklus beží, kým sa nevloží presne `count` bodov; poloha s druhým bodom sa vyradí zo
  zoznamu výmenou s posledným prvkom; pri plnej náhodnej polohe sa skúsi iná
- `PoiCsv.Save` a `PoiCsv.Load` volajú na konci `MarkSaved`
- `PoiCsv.Load`: číslo riadku v chybe zodpovedá riadku v súbore (hlavička je riadok 1)
- popisy a komentáre o použití AI v `PoiCsv` a `PoiGenerator`, odkaz na AI-58 a popis pri `PoiDatabase.Import`

**Overenie:** overovací program mimo repozitára (11 kontrol, všetky prešli): `Generate` vloží presne 1, 10 aj
2 000 bodov, 184 polôh má 2 body a žiadna viac; rovnaký seed dá rovnaké body aj pri iných blokovacích faktoroch;
po uložení aj načítaní nie sú neuložené zmeny a po ďalšej zmene sú; uloženie a načítanie 2 011 bodov vráti rovnaké
body aj `NextId`, dočasný súbor po uložení nezostane; chyby v ukážkovom súbore sú hlásené na riadkoch 3, 4, 5, 6, 7,
8 a 10, teda na skutočných riadkoch súboru. Riešenie sa preloží bez varovaní.

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** CSV a generátor sú hotové; ďalej nasleduje GUI.

---

## AI-61. Prehľad stavu pred GUI

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> pred tym este ako sa fully pohneme na GUI sprav review toho co vsetko mame

**Získané informácie:**

- porovnanie hotových častí so zadaním S2, pravidlami predmetu a návrhom `docs/S2-navrh-poi.md`: jadro, záznamy POI,
  fasáda, CSV a generátor sú hotové a overené; chýba GUI, spustiteľný súbor, dokumentácia práce, obrázky
  v dokumentácii použitia AI a aktualizácia dokumentu `S2-dokumentacia-AI.docx` (končí pri AI-29)
- na commite `7132671` sa riešenie preloží v Debug aj Release bez varovaní a celý tester (13 pevných testov,
  krátke behy, 30 scenárov) prešiel
- zistenia v kóde: `Stack<T>` v `GetTrieStats` a `DumpTrie` naráža na pravidlo vlastných údajových štruktúr (výnimkou
  je len lineárny zoznam); `Add` ignoruje výsledok vloženia do súboru I; rozšírenia jadra a logika POI sú overené len
  programami mimo repozitára, v testeri nie sú
- všetky metódy jadra a POI majú komentár o použití AI, rekurzia sa nikde nepoužíva
- upozornenia pre GUI: výpis súborov zvyšuje počítadlá čítaní, staré `PoiDatabase` sa musí uvoľniť pred vytvorením
  novej v tom istom priečinku, chyby `Coordinates.Parse` treba zachytiť
- časový plán do termínu odovzdania (pondelok 7. 12. 2026 o 12:00) a poradie zostávajúcej práce
- kontrola čítaním a spustením testera, kód projektu AI nezmenila

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** podklad pre poradie zostávajúcej práce.

---

## AI-62. Oprava drobností z prehľadu a plán GUI

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Najprv opráv tie dve drobnosti a potom sa vyhneme na GUI

**Získaný kód (úpravy od AI):**

- `DynamicHashFile.GetTrieStats` a `DumpTrie`: zásobník `Stack<T>` nahradený lineárnym zoznamom `List<T>` (vrch
  zásobníka je koniec zoznamu), poradie prechodu sa nezmenilo
- `PoiDatabase.Add`: ak vloženie do súboru I vráti `false`, vloženie do súboru P sa vráti a vyhodí sa
  `InvalidDataException`

**Overenie:** riešenie sa preloží v Debug aj Release bez varovaní, celý tester prešiel a jeho výstup (vrátane ukážky
výpisu trie) sa zhoduje s predchádzajúcim behom riadok po riadku. Overovací program mimo repozitára: generátor vložil
5 000 bodov a každý sa nájde podľa id; výpis oboch súborov prebehol.

**Získané informácie:** plán GUI v samostatnom projekte `Aus2.S2.App` prevzatom z S1 (štartovacie okno, hlavné
okno s operáciami 1 až 5, formulár bodu, okno s výpisom súborov, cena poslednej operácie, otázka pri zatvorení).

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** jadro bez hotových údajových štruktúr okrem lineárneho zoznamu, konzistentné vkladanie bodu; podklad
pre GUI.

---

## AI-63. Kostra GUI

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> zacni sprav mi najprv kostru celeho GUI systemu

**Získaný kód:**

- projekt `Aus2.S2.App` (WinForms, `net10.0-windows`, odkaz len na knižnicu `Aus2.S2`), pridaný do riešenia
- `Program`: štartovacie okno, potom hlavné okno
- `StartForm` (hotové): priečinok databázy, blokovacie faktory súboru podľa polohy (≥ 2, predvolene 5) a podľa id
  (≥ 1, predvolene 10), voliteľné CSV na načítanie, vytvorenie `PoiDatabase` a hlásenie chybných riadkov CSV
- `MainForm`: rozloženie (vstupy polohy a id, tlačidlá operácií 1 až 5, generátor s počtom a seedom, CSV, výpis
  súborov, tabuľka výsledkov, stavový riadok), hotové spoločné časti `RunOperation` (cena operácie ako rozdiel
  počítadiel čítaní a zápisov oboch súborov), `ShowResult`, `Selected`, `UpdateStatus` a otázka na uloženie pri
  zatvorení; obslužné metódy operácií 1 až 5, generovania, CSV a výpisu majú `TODO` s postupom a zatiaľ len hlásenie
- `PoiForm` (hotové): formulár nového bodu aj editácie, pri editácii id a poloha len na čítanie, dĺžka textov
  obmedzená v poli, pri chybe ostane okno otvorené
- `DumpForm` (hotové): dve záložky so sekvenčným výpisom súborov písmom s pevnou šírkou
- `Input` (hotové): čítanie súradnice cez `Coordinates.Parse` (čiarka sa zmení na bodku), id, formát dátumu,
  rozpoznanie chýb vstupu a súboru, hlásenia

**Overenie:** riešenie sa preloží v Debug aj Release bez varovaní; program sa spustí a otvorí štartovacie okno
„POI Manager – nová databáza“. Hlavné okno sa ručne neprechádzalo.

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** kostra GUI; obslužné metódy hlavného okna dopĺňa študent podľa `TODO`.

---

## AI-64. Kontrola doplnených obslužných metód GUI

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> okej nejake todo som doplnil skontroluj

**Získané informácie:**

- doplnené sú `FindByPosition`, `FindById`, `DeletePoi`, `Generate` a `ShowDump`; zostávajú `AddPoi`, `EditPoi`,
  `SaveCsv` a `LoadCsv`; riešenie sa preloží bez varovaní
- `DeletePoi`: dialóg má tlačidlá OK a Zrušiť, ale porovnáva sa s `DialogResult.Yes`, bod sa preto nikdy nevyradí
- `ShowDump`: výpisy sú v konštruktore `DumpForm` prehodené, záložka súboru podľa polohy by ukazovala súbor podľa id
- `FindByPosition`: nadpis výsledku skladá súradnice bez formátu (`lat.ToString()`), na slovenskom Windows
  s čiarkou a nie na 5 desatinných miest; pri chybe sa ukáže prázdny výsledok
- `FindById`: pri neexistujúcom id tabuľka ostane so starým výsledkom
- `Generate`: kurzor čakania sa po skončení nevráti
- kontrola čítaním a prekladom, kód projektu AI nezmenila

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** študent opraví doplnené metódy a dopíše zvyšné `TODO`.

---

## AI-65. Kontrola dokončených obslužných metód GUI

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> okej dorobil som posledne todo kukni to

**Získané informácie:**

- v hlavnom okne už nie je žiadne `TODO`; riešenie sa preloží bez varovaní
- pripomienky z AI-64 stále platia: `DeletePoi` porovnáva výsledok dialógu OK/Zrušiť s `Yes` (bod sa nevyradí),
  `ShowDump` má prehodené výpisy, `FindByPosition` vypisuje súradnice bez formátu na 5 miest, `FindById` pri
  neexistujúcom id nezmení tabuľku, `Generate` nevráti kurzor
- `AddPoi` a `EditPoi`: `RunOperation` chybu zachytí a ukáže, formulár sa potom aj tak zatvorí a zadané údaje sa
  stratia; pri plnej polohe (`Add` vráti `null`) sa používateľ nedozvie, že bod sa nevložil; navrhnutá úprava `PoiForm`
  na `Func<PoiForm, bool>`, aby formulár ostal otvorený
- `EditPoi` po uložení neobnoví tabuľku, ostane v nej starý názov
- `SaveCsv` po uložení neobnoví stavový riadok
- `LoadCsv` sa nepýta na neuložené zmeny a pri zlej hlavičke CSV ostane prázdna databáza, staré dáta sa stratia;
  zobrazí všetky body naraz
- kontrola čítaním a prekladom, okno sa ručne neprechádzalo, kód projektu AI nezmenila

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** zoznam opráv GUI.

---

## AI-66. Oprava obslužných metód GUI

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Oprav to ty

**Získaný kód (úpravy od AI):**

- `PoiForm`: commit je `Func<PoiForm, bool>`, pri `false` okno ostane otvorené
- `AddPoi`: pri chybe vstupu ostane formulár otvorený, pri plnej polohe sa ukáže správa „Na polohe … sú už 2 body,
  bod sa nevložil.“, po úspechu sa ukážu body na polohe
- `EditPoi`: formulár ostane otvorený pri chybe, po uložení sa tabuľka obnoví
- `FindByPosition`: súradnice v nadpise cez `Input.Coord` (5 desatinných miest), výsledok sa ukáže len po úspechu
- `FindById`: neexistujúce id vyprázdni tabuľku s nadpisom „Bod s id … neexistuje“
- `DeletePoi`: dialóg Áno/Nie, bod sa po potvrdení vyradí
- `Generate`: kurzor sa vráti aj pri chybe
- `SaveCsv`: po uložení sa obnoví stavový riadok
- `LoadCsv`: otázka pri neuložených zmenách, kontrola hlavičky súboru pred zmazaním súčasnej databázy, v tabuľke
  najviac 1 000 bodov
- `ShowDump`: výpisy v správnych záložkách
- nové pomocné metódy `ShowPosition` a `ShowPositionOf`, odkaz na AI-66 v komentároch zmenených metód

**Overenie:** riešenie sa preloží v Debug aj Release bez varovaní, program v Release sa spustí a otvorí štartovacie
okno. Hlavné okno sa ručne neprechádzalo.

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** GUI s operáciami 1 až 5, generátorom, CSV a výpisom súborov.

---

## AI-67. Kontrola celého GUI

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> sprav review nad celym gui

**Získané informácie:**

- overovací program mimo repozitára vytvoril databázu s 300 bodmi, otvoril všetky okná a vykreslil ich do obrázkov,
  zavolal hľadanie podľa polohy a podľa id: hľadanie podľa polohy vrátilo 2 body za 1 čítanie, podľa id 1 bod za
  2 čítania, neexistujúce id prázdny výsledok za 1 čítanie; formulár bodu, okno výpisu a štartovacie okno vyzerajú
  správne
- hlavné okno: štýl `Percent 100` sa priradí prvému riadku ľavého panela namiesto posledného, nad vstupmi je veľká
  prázdna plocha a tlačidlá 3 až 5 a tlačidlá databázy sú mimo viditeľnej časti
- stavový riadok: dlhá cesta k priečinku sa prekrýva s cenou operácie, začiatok ceny je odrezaný
- návrhy: hlásenie chyby v `RunOperation` s vlastníkom `ActiveForm` (počas otvoreného formulára), stĺpec Id ako
  číslo, aby sa správne triedil; pri zlyhaní vytvorenia databázy v `LoadCsv` ostane zatvorená databáza
- splnené požiadavky zadania na GUI: operácie 1 až 5, vstup z klávesnice, ovládanie myšou, generátor, CSV, výpis
  oboch binárnych súborov, súradnice na 5 desatinných miest, GUI pracuje len s fasádou
- dialógy nového bodu, editácie, vyradenia a CSV sa naklikané neoverovali
- kontrola čítaním a overovacím programom, kód projektu AI nezmenila

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** zoznam opráv GUI pred dokončením.

---

## AI-68. Oprava rozloženia hlavného okna

**Použitá AI:** Claude Opus 5.5 v aplikácii Claude, záložka Code.

**Prompt:**

> Áno, oprav

**Získaný kód (úpravy od AI):**

- `MainForm`: nová metóda `NextRow` pridá každému riadku ľavého panela štýl `AutoSize`, štýl `Percent 100` tak patrí
  poslednému riadku; `AddHeader`, `AddRow` a `AddButton` ju volajú
- priečinok databázy je v titulku okna, stavový riadok ukazuje len počet bodov, ďalšie id a neuložené zmeny
- `RunOperation` ukazuje chybu s vlastníkom `ActiveForm` (počas otvoreného formulára bodu)
- stĺpec Id dostáva číslo, triedi sa číselne; odstránený nepotrebný `using System.Globalization`

**Overenie:** riešenie sa preloží v Debug aj Release bez varovaní. Overovací program mimo repozitára vykreslil hlavné
okno: všetkých 9 tlačidiel je viditeľných (najnižšie končí na 586 px z 699 px panela), titulok obsahuje priečinok,
stavový riadok a cena operácie sa neprekrývajú; stĺpec Id sa po triedení zoradí číselne (88, 102, 108, …).

**Obrázky:** doplniť pri tvorbe dokumentácie zo záznamu konverzácie.

**Využitie:** hlavné okno s viditeľnými operáciami a čitateľným stavovým riadkom.
