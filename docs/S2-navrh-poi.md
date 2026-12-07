# S2 – návrh aplikácie POI Manager

Pracovný návrh druhej časti semestrálnej práce S2. Zhŕňa rozhodnutia z konzultácií AI-30 až AI-48
(`docs/ai-pouzitie.md`) a slúži ako podklad pre implementáciu a pre kapitolu o údajových štruktúrach
v dokumentácii práce. Kód podľa neho píše študent, AI vysvetľuje a kontroluje.

## 1. Zmena po kontrole: heš bez limitu 64 bitov

Na kontrole bolo vytknuté, že hešovací súbor obmedzoval heš na 64 bitov. Rozhranie `IRecord` vracalo `ulong`,
trie preto mohla mať najviac 64 úrovní a pri zhode všetkých 64 bitov sa vkladanie odmietlo, hoci sa kľúče
mohli líšiť.

Zmena (commit `264b97a`):

- dĺžku hešu určuje typ záznamu (`static abstract int HashBits`), súbor sa pýta na jednotlivé bity
  (`int GetHashBit(int index)`), v súbore nie je žiadne pevné číslo,
- kolízia nastane len vtedy, keď má f + 1 záznamov zhodných všetkých `HashBits` bitov; vtedy by bol potrebný
  preplňujúci súbor, ktorý zadanie nevyžaduje, a vloženie sa odmietne (1 čítanie, 0 zápisov),
- ak záznamy nemajú všetky rovnaký heš, na prvom bite, v ktorom sa líšia, sa rozdelia na obe strany a štiepenie
  skončí; hĺbka trie preto nikdy neprekročí `HashBits`,
- test 13 overuje trie s hĺbkou 101 a nový scenár trie hlbšiu ako 84; po zámernom obmedzení porovnania hešov
  na 64 bitov test 13 zlyhá.

Zdôvodnenie zmeny patrí do dokumentácie práce, lebo mení časť predvedenú na kontrole.

## 2. Údajové štruktúry

Aplikácia používa dva dynamické hešovacie súbory (`DynamicHashFile<T>`) bez preplňujúceho súboru:

| Súbor | Záznam | Heš podľa | Zhoda kľúča | Obsah |
|---|---|---|---|---|
| P – podľa polohy | `PoiRecord`, 82 B | polohy | `Id` | celý bod |
| I – podľa ID | `PoiIdRecord`, 20 B | `Id` | `Id` | `Id`, `Lat`, `Lon` |

Každý súbor má vlastný trie v operačnej pamäti a vlastnú evidenciu voľných blokov v operačnej pamäti.

**Prečo práve takto:**

- najčastejšia operácia (vyhľadanie podľa polohy) stojí najviac 1 čítanie, lebo súbor P obsahuje celé body,
- vyhľadanie podľa ID stojí najviac 2 čítania: súbor I dá polohu a súbor P celý bod,
- poloha v súbore I je odkaz do súboru P; je stabilná, lebo editácia nesmie meniť GPS ani id. Adresa bloku by
  stabilná nebola, mení sa pri štiepení a zlučovaní,
- jediná redundancia na disku je táto poloha; údaje bodu sa neopakujú.

**Zamietnuté alternatívy:**

- hlavný súbor podľa ID a index podľa polohy: vyhľadanie podľa polohy by stálo až 3 čítania,
- neusporiadaný súbor a dva indexy: vyhľadanie podľa polohy až 3 čítania,
- jeden záznam pre polohu s miestom na 2 body: väčšina polôh má jeden bod, polovica záznamu by bola prázdna
  a vloženie by potrebovalo hľadanie aj úpravu.

## 3. Záznamy

### 3.1 `PoiRecord` (súbor P, 82 B)

| Pole | Typ | Bajty | Poznámka |
|---|---|---|---|
| `Id` | `int` | 4 | z počítadla `nextId`, po vymazaní sa nepoužije znova |
| `Lat` | `double` | 8 | orezané na 5 desatinných miest (kap. 4) |
| `Lon` | `double` | 8 | orezané na 5 desatinných miest |
| `CreatedAt` | `long` | 8 | `DateTime.Ticks`, čas zaokrúhlený na celé sekundy |
| `UpdatedAt` | `long` | 8 | `DateTime.Ticks`, čas zaokrúhlený na celé sekundy |
| `Name` | dĺžka + UTF-16 | 1 + 20 | povinný, 1 až 10 znakov |
| `Description` | dĺžka + UTF-16 | 1 + 24 | 0 až 12 znakov |

Texty sa ukladajú rovnako ako v `PersonRecord`: bajt dĺžky, znaky po 2 B, zvyšok poľa vynulovaný. Diakritika
preto funguje. Dátumy sú v pamäti `DateTime`, na disku ich `Ticks`. Čas sa zaokrúhľuje na sekundy, aby uloženie
a načítanie z CSV nezmenilo hodnotu.

`PoiRecord` je nemenný a slúži aj ako doménový objekt pre GUI. Editácia vytvorí nový záznam s rovnakým `Id`,
polohou a `CreatedAt`.

**Heš (`HashBits = 128`):** bity oboch súradníc (`BitConverter.DoubleToInt64Bits`) sa premiešajú bijektívnou
funkciou `mix64` (finalizér SplitMix64: posuny s XOR a násobenia nepárnou konštantou, každý krok je vratný):

- bity 0 až 63: `mix64(latBits ^ mix64(lonBits))`,
- bity 64 až 127: `mix64(lonBits)`.

Z druhej polovice sa dá spätne zistiť `lonBits` a potom z prvej `latBits`, zobrazenie je teda bijektívne. Celý
heš sa preto zhoduje len pri tej istej polohe. Prvých 64 bitov závisí od oboch súradníc, takže body s rovnakou
zemepisnou šírkou sa rozptýlia už v hornej časti trie.

**Zhoda kľúča:** rovnaké `Id`.

**Dôsledok:** na jednej polohe môžu byť 2 body s úplne rovnakým hešom, preto súbor P musí mať blokovací faktor
f ≥ 2 a limit `MaxSameHash = 2` (kap. 5).

### 3.2 `PoiIdRecord` (súbor I, 20 B)

| Pole | Typ | Bajty |
|---|---|---|
| `Id` | `int` | 4 |
| `Lat` | `double` | 8 |
| `Lon` | `double` | 8 |

**Heš (`HashBits = 32`):** priamo bity `Id`. Postupné id čítané od najnižšieho bitu dávajú takmer dokonale
vyvážený trie a rôzne id sa vždy líšia, kolízia teda nemôže nastať.

**Zhoda kľúča:** rovnaké `Id`.

## 4. Presnosť súradníc

Odpoveď vyučujúceho na fóre: hodnota sa uloží s presnosťou na 5 desatinných miest a ďalej sa pracuje len s ňou.
V schválenom príklade sa 48.123456789 uloží ako 48.12345, hodnota sa teda **oreže**, nezaokrúhli. Záporné
hodnoty sa orezávajú smerom k nule (−48.123456789 na −48.12345).

- **Vstup z formulára a z CSV** spracuje `Coordinates.Parse`: text sa prečíta ako `decimal` (invariantná kultúra,
  desatinná bodka), oreže sa v `decimal` na 5 miest a až potom sa prevedie na `double`. Orezanie priamo
  v `double` nie je spoľahlivé (`48.12345 * 100000` môže dať 4812344,999…).
- **Konštruktor `PoiRecord` a `PoiIdRecord`** hodnotu len zarovná na mriežku 0,00001
  (`Math.Round(x * 100000) / 100000`) a nahradí `-0.0` hodnotou `0.0` (rovnajú sa, ale majú iné bity, a teda aj
  iný heš). Zarovnanie je idempotentné, hodnota prečítaná z disku sa nezmení.
- **Generátor** tvorí priamo hodnoty na mriežke (celé číslo vydelené 100000).
- **Výpis:** `Coordinates.Format` s 5 desatinnými miestami a desatinnou bodkou, bez označenia stupňov.
- **Rozsah:** zemepisná šírka −90 až 90, zemepisná dĺžka −180 až 180.

Tá istá hodnota s 5 desatinnými miestami je tak v celom systéme vždy ten istý `double` a vyhľadanie podľa polohy
nájde bod bez ohľadu na to, odkiaľ prišiel.

## 5. Rozšírenia `DynamicHashFile<T>`

Rozšírenia sú všeobecné a nič nevedia o POI.

| Člen | Správanie | Čítania | Zápisy |
|---|---|---|---|
| `MaxSameHash` (konštruktor) | najviac k záznamov s rovnakým celým hešom; `Insert` vráti `false` aj pri naplnenom limite; vyžaduje f ≥ k | – | – |
| `FindAll(vzor)` | všetky záznamy v liste vzoru, ktoré majú rovnaký celý heš ako vzor | 0 – 1 | 0 |
| `Update(záznam)` | nájde blok, nahradí záznam s rovnakým kľúčom, zapíše blok; heš sa nesmie zmeniť | 0 – 1 | 0 – 1 |
| `GetAll()` | postupne prečíta všetky obsadené bloky (voľné preskočí) | 1 na obsadený blok | 0 |

Kontrola `MaxSameHash` prebehne v bloku, ktorý `Insert` aj tak číta, takže nestojí čítanie navyše. Pri
f ≥ `MaxSameHash` sa výnimka „Kolízia“ nemôže vyskytnúť: v plnom bloku je f + 1 záznamov a najviac k z nich má
rovnaký heš, záznamy sa teda dajú rozdeliť.

## 6. Moduly

```
Aus2.S2.App (WinForms, GUI)
    │  volá len fasádu a pomocné triedy POI
    ▼
Aus2.S2/Poi:  PoiDatabase ── PoiCsv, PoiGenerator, Coordinates
                  │
                  ▼  dva súbory
Aus2.S2:      DynamicHashFile<PoiRecord>, DynamicHashFile<PoiIdRecord>
                  │
                  ▼
              Block<T>, BlockFile (bloky na disku, voľné bloky v RAM), TrieNode (trie v RAM)

Aus2.S2.Tester: testy jadra aj POI, nezávislé od GUI
```

- `PoiDatabase` – operácie 1 až 5, počítadlo `nextId`, výpis oboch súborov, počítadlá čítaní a zápisov,
- `PoiCsv` – uloženie a načítanie CSV,
- `PoiGenerator` – naplnenie databázy cez operáciu 2,
- `Coordinates` – prevod textu na orezanú súradnicu a formát výpisu.

GUI neobsahuje žiadnu logiku práce so súbormi; prijíma texty z formulárov, volá fasádu a zobrazuje výsledky.

## 7. Fasáda `PoiDatabase`

Vytvorenie: priečinok, blokovací faktor súboru P (f ≥ 2) a súboru I (f ≥ 1). Nová databáza zmaže staré súbory
`poi-poloha.bin` a `poi-id.bin` v priečinku a vytvorí prázdne.

| Operácia | Metóda | Postup |
|---|---|---|
| 1. vyhľadanie podľa polohy | `FindByPosition(lat, lon)` | `P.FindAll(vzor polohy)`, vráti 0 až 2 body |
| 2. vytvorenie bodu | `Add(name, description, lat, lon)` | kontrola vstupu; `P.Insert(bod s id = nextId)`; pri `false` vráti `null` (na polohe sú už 2 body); `I.Insert(id, poloha)`; `nextId++` |
| 3. editácia | `Update(vybraný, name, description)` | GUI najprv zavolá `FindByPosition` a používateľ vyberie bod; nový záznam s rovnakým `Id`, polohou a `CreatedAt`, `UpdatedAt` = teraz; `P.Update`; súbor I sa nemení |
| 4. vyhľadanie podľa ID | `FindById(id)` | `I.Find(id)` dá polohu, `P.Find(id, poloha)` vráti bod |
| 5. vyradenie podľa ID | `Delete(id)` | `I.Delete(id)` vráti polohu, `P.Delete(id, poloha)` vráti vymazaný bod |

**Kontrola vstupu:** názov 1 až 10 znakov a nie len medzery, opis najviac 12 znakov, v názve ani opise nesmie byť
`;` ani koniec riadku (kvôli CSV), súradnice v povolenom rozsahu. Chybný vstup skončí `ArgumentException`
so slovenskou správou, ktorú GUI zobrazí.

**Poradie zápisov pri operácii 2:** najprv súbor P, kde sa overí limit 2 bodov na polohe, potom súbor I. Ak by
vloženie do I zlyhalo výnimkou, bod sa zo súboru P vymaže. `nextId` sa zvýši až po úspechu, odmietnutý bod id
nespotrebuje.

**Počítadlá:** fasáda sprístupní čítania a zápisy súborov P a I, aby GUI pri každej operácii ukázalo jej cenu.

## 8. Počty prístupov do súborov

Trie aj evidencia voľných blokov sú v operačnej pamäti, prístup k nim sa nepočíta. Uvoľnenie bloku a skrátenie
súboru nie sú blokové prenosy.

| Op. | Situácia | Čítania | Zápisy |
|---|---|---|---|
| 1 | list bez bloku | 0 | 0 |
| 1 | inak | 1 | 0 |
| 2 | chybný vstup | 0 | 0 |
| 2 | P: na polohe sú už 2 body (koniec) | 1 | 0 |
| 2 | P aj I zvlášť: list bez bloku / blok s voľným miestom / štiepenie | 0 / 1 / 1 | 1 / 1 / 2 |
| 2 | spolu pri úspechu | 0 až 2 | 2 až 4 |
| 3 | vyhľadanie (op. 1) + uloženie zmeny | 0 až 1 + 1 | 1 |
| 4 | list bez bloku v I | 0 | 0 |
| 4 | id v bloku nie je | 1 | 0 |
| 4 | nájdené | 2 | 0 |
| 5 | nenájdené | 0 až 1 | 0 |
| 5 | P aj I zvlášť: bez zlúčenia / zlúčenie s neprázdnym bratom / blok sa vyprázdni | 1 / 2 / 1 | 1 / 1 / 0 |
| 5 | spolu pri úspechu | 2 až 4 | 0 až 2 |

Mazanie stojí v jednom súbore najviac 2 čítania a 1 zápis: po prvom zlúčení s neprázdnym bratom má list presne f
záznamov, ďalej sa teda dá zlúčiť už len s prázdnymi listami, ktoré nemajú blok. Hodnoty overí tester
počítadlami.

## 9. CSV a generátor

**Formát:** hlavička `id;name;description;lat;lon;created_at;updated_at`, jeden bod na riadok, súradnice
s 5 desatinnými miestami a desatinnou bodkou, dátumy `yyyy-MM-dd HH:mm:ss`, kódovanie UTF-8.

**Uloženie:** `P.GetAll()` prejde všetky obsadené bloky súboru P; každý bod je tam práve raz.

**Načítanie:** vytvorí sa nová prázdna databáza s aktuálnymi blokovacími faktormi a body sa vložia s pôvodným id
a dátumami; `nextId = najväčšie id + 1`. Riadok s chybou (zlý počet polí, neplatná hodnota, duplicitné id, tretí bod
na polohe) sa preskočí a do zoznamu chýb sa zapíše jeho číslo a dôvod. Iná hlavička súbor odmietne celý.

**Generátor:** vytvorí zadaný počet bodov cez operáciu 2 s náhodnými polohami na mriežke 0,00001 v ohraničení SR
(ako `SlovakiaData` v S1), s náhodným názvom a opisom zo zoznamov. Časť bodov dostane polohu, na ktorej už jeden
bod je, aby sa overil limit 2 bodov na polohe. Seed sa dá zadať, aby sa beh dal zopakovať.

## 10. Uloženie dát

Trvalým úložiskom je CSV, ako to určuje zadanie. Trie je index v operačnej pamäti a neukladá sa. Program začína
novou prázdnou databázou; dáta sa načítajú z CSV a pri načítaní vznikne trie znova vkladaním. Pri zatvorení
programu sa ponúkne uloženie do CSV, ak sú neuložené zmeny (ako v S1).

Ak by sa neskôr požadovalo, aby databáza prežila reštart aj bez CSV, dá sa doplniť uloženie trie v preorder
do textového súboru bez zmeny zvyšku návrhu.

## 11. GUI (WinForms, prevzaté z S1)

- **Štart:** nová databáza – priečinok a blokovacie faktory súborov P a I.
- **Hlavné okno:** tlačidlá pre operácie 1 až 5, tabuľka výsledkov so všetkými údajmi bodu, generátor (počet,
  seed), uloženie a načítanie CSV, cena poslednej operácie (čítania a zápisy v P a I).
- **Výpis súborov:** záložky pre súbor P a súbor I so sekvenčným výpisom (hlavička, trie, bloky s ich atribútmi
  a záznamami, voľné bloky).
- **Zatvorenie:** pri neuložených zmenách otázka áno, nie, zrušiť.
- Všetko sa dá ovládať myšou; zadanie vstupu z klávesnice je vo formulároch.

## 12. Poradie implementácie

1. rozšírenia `DynamicHashFile`: `MaxSameHash`, `FindAll`, `Update`, `GetAll` – každé s pevným testom,
2. `Coordinates` a záznamy `PoiRecord`, `PoiIdRecord` – testy prevodu na bajty, orezania, `-0.0` a hešu,
3. `PoiDatabase` s operáciami 1 až 5 – náhodný tester proti referencii v operačnej pamäti vrátane počtov prístupov,
4. `PoiCsv` a `PoiGenerator` – test, že uloženie a načítanie vráti rovnaké body,
5. GUI `Aus2.S2.App`,
6. dokumentácia práce a dokumentácia použitia AI s obrázkami,
7. Release, spustiteľný súbor, overenie na .NET dostupnom na školských PC.

## 13. Otvorené otázky

- predvolené blokovacie faktory: malé kvôli čitateľnému výpisu, alebo blok približne 4 KB
  (P: f = 49, I: f = 204),
- podrobnosti GUI (rozloženie, predvolený priečinok databázy).
