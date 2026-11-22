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
  `// Kód vytvorený s pomocou AI, zdokumentované v kapitole AI-n`.
  Pri tvorbe dokumentácie sa `AI-n` nahradí skutočným číslom podkapitoly.

## Použité nástroje

| AI (model) | Prostredie | Záznamy |
|---|---|---|
| Claude Opus 5.5 (`claude-opus-5-5`, Anthropic) | aplikácia Claude, záložka Code (agent s prístupom k súborom a terminálu), Fedora Linux | AI-1 až AI-3 |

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
