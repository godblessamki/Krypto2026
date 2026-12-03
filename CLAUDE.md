# Krypto – úkoly z kryptografie (C# / Avalonia UI)

Tento repozitář obsahuje školní úkoly z kryptografie. Každý úkol = implementace šifry + GUI.
Zadání všech úkolů je ve složce `zadani/`. Tapeta pro vizuální styl je v `assets/`.

**Nejdůležitější cíl: kód musím umět obhájit u zkoušky.** Jednoduchost a čitelnost mají vždy
přednost před elegancí, výkonem nebo „best practices“.

Vyvíjím a testuji na **macOS**, aplikace ale musí jít spustit i na Windows → GUI je v **Avalonia UI**
(ne WinForms, ty na macOS neběží).

---

## 1. Postup práce

1. Nejdřív si přečti **všechna** zadání v `zadani/`. Nic nepiš.
2. Sepiš mi přehled:
   - seznam úkolů a co každý vyžaduje (šifrování, dešifrování, klíč, tabulka, speciální pravidla),
   - co se **opakuje napříč úkoly** (filtr textu, abeceda, matice/tabulka, převod čísel, mezery…),
   - nejasnosti v zadání → zeptej se, **nevymýšlej si pravidla**.
3. Navrhni obsah složky `_shared/` (společný kód + styl) a počkej na moje schválení.
4. Implementuj `_shared/` a první úkol jako vzor. Počkej na moje schválení vzhledu i kódu.
5. Pak **jeden úkol po druhém**. Po každém úkolu se zastav, shrň co jsi udělal a počkej na mě.

## 2. Každý úkol je STAND-ALONE

Každý úkol se odevzdává a spouští samostatně. Složka úkolu proto:
- má vlastní `.sln` a `.csproj`,
- **nereferencuje žádný jiný projekt v repu** (žádná sdílená knihovna, žádné `ProjectReference` mimo složku),
- obsahuje vlastní kopii sdíleného kódu, stylu i tapety,
- jde zkopírovat jinam / zazipovat a `dotnet run` funguje.

```
_shared/                     ← ZDROJ PRAVDY pro společný kód (nikdy se nekompiluje sám)
  Shared/
    TextFilter.cs            ← filtr textu
    Alphabet.cs              ← abeceda, převody znak ↔ index
    CharMatrix.cs            ← matice / tabulky (Polybiův čtverec, Playfair…)
  Styles/
    ViceCityTheme.axaml      ← barvy, gradient, styly tlačítek a polí
  Assets/
    wallpaper.jpg            ← tapeta (zmenšená, pro banner)
    Fonts/                   ← Paytone One (.ttf) + OFL.txt
scripts/
  sync-shared.sh             ← zkopíruje do úkolů soubory ze _shared podle jejich shared-files.txt
  check-shared.sh            ← ověří, že kopie ve všech úkolech jsou identické se _shared
U01_<NazevSifry>/
  U01_<NazevSifry>.sln
  U01_<NazevSifry>.csproj
  shared-files.txt           ← které soubory ze _shared úkol používá
  Shared/                    ← KOPIE z _shared (needitovat ručně!)
  Styles/                    ← KOPIE z _shared
  Assets/                    ← KOPIE z _shared
  <Nazev>Cipher.cs           ← čistá logika šifry, žádné UI
  MainWindow.axaml(.cs)      ← jen UI, volá metody z Cipher třídy
  App.axaml(.cs), Program.cs
U02_<NazevSifry>/
...
tests/
  Krypto.Tests/              ← xUnit, referencuje úkoly (úkoly o testech nevědí, zůstávají stand-alone)
```

## 3. Sdílený kód – musí být všude IDENTICKÝ

- Cokoliv, co potřebují 2+ úkoly, existuje **jednou** v `_shared/` a do úkolů se jen kopíruje skriptem.
- Úkol dostane jen soubory uvedené ve svém `shared-files.txt` (např. U01 neobsahuje RSA).
- Kopie v úkolech **nikdy needituj přímo**. Změna = upravit `_shared/` → spustit `scripts/sync-shared.sh`.
- Sdílené soubory používají **stejný namespace ve všech úkolech** (např. `Krypto.Shared`),
  aby byly kopie bajt po bajtu stejné. Specifický kód úkolu má namespace úkolu.
- Po každé změně spusť `scripts/check-shared.sh` (diff všech kopií proti `_shared/`) – musí projít.
- Jakmile je `_shared/` schválený, **neměň ho bez mého souhlasu**. Pokud nový úkol potřebuje změnu,
  napiš proč a co by se změnilo, a počkej.
- Filtr textu implementuj přesně podle zadání (diakritika, velká písmena, mezery, čísla, speciální znaky).
  Pokud se pravidla mezi úkoly liší, použij jednoduché parametry filtru, ne druhou verzi filtru.

## 4. Backend kód – TOHLE OBHAJUJI

Obhajuji **jen backend**: Cipher třídy a sdílený kód v `Shared/` (filtr, abeceda, matice).
Tenhle kód se musím naučit a vysvětlit, takže musí být co nejjednodušší a nejčitelnější.

- Kód má číst jako postup ze zadání / z přednášky: jeden krok algoritmu = jedna krátká metoda
  s jasným názvem (`Filter`, `BuildTable`, `PrepareKey`, `Encrypt`, `Decrypt`).
- Jednoduché `for`/`foreach` cykly a `if`. LINQ jen triviální (`ToUpper`, `Contains`), žádné řetězení.
- Žádné: async, dependency injection, generika, rozhraní/abstraktní třídy, dědičnost mezi šiframi,
  extension metody, reflection, regexy, bitové triky, `yield`, tuply s více než 2 prvky, pattern matching navíc.
- Popisné názvy proměnných (`shiftedIndex`, `row`, `column`), žádné `i2`, `tmp`, `x`.
  Indexy `i`/`j` jen v jednoduchých cyklech.
- Žádná magická čísla – `const int AlphabetSize = 26;` apod.
- Identifikátory anglicky, **komentáře česky** – vysvětluj *proč* a jak krok souvisí s algoritmem
  (např. „// posun o klíč, modulo 26 aby se za Z pokračovalo od A“).
- Na začátku každé Cipher třídy komentář: jak šifra funguje ve 3–5 větách + krátký ručně spočítaný
  příklad (vstup → klíč → výstup).
- Neplatný vstup řeš jednoduchou validací s čitelnou chybovou hláškou (výjimka s českou zprávou je OK).
- Backend nesmí nic vědět o UI (žádné Avalonia typy v Cipher třídách ani v `Shared/`).
- Žádný mrtvý kód, zakomentované bloky ani TODO.
- Konzistence mezi úkoly: stejné názvy metod, stejné pořadí kroků
  (filtr → příprava klíče → šifrování/dešifrování → formátování výstupu) a stejná struktura tříd.
  Když se naučím jednu šifru, ostatní musí „vypadat stejně“.
- Když stojíš před volbou „kratší a chytřejší“ vs. „delší a zřejmější“, vždy vyber zřejmější.

## 4a. Knihovny – co se smí a nesmí

**ZAKÁZÁNO: knihovny a metody, které přímo šifrují.** Šifry i podpis (RSA) se píšou ručně podle zadání.
- Nepoužívej `System.Security.Cryptography.RSA`, `Aes`, `ECDsa` ani žádné jiné hotové šifry/podpisy.
- Žádné jiné NuGet balíčky s kryptografií.
- Jediná výjimka: **BouncyCastle jen pro hash SHA3-512** (`Sha3Digest`) u elektronického podpisu (U05).
  .NET na macOS SHA3 neumí. Nic jiného z BouncyCastle se nepoužívá.

**POVOLENO: matematické algoritmy a pomocné nástroje.**
- `System.Numerics.BigInteger` včetně `ModPow`, `GreatestCommonDivisor`, `Pow`.
- Matematické pomocné algoritmy: rozšířený Eukleidův algoritmus (modulární inverze),
  Miller-Rabin (test prvočíselnosti), generování prvočísel, rychlé umocňování apod.
  Pokud je .NET nemá vestavěné, napiš je sám – jednoduše, jako samostatné čitelné metody
  s komentářem, co dělají (budu je obhajovat).
- Generátor náhodných čísel (`Random` / `RandomNumberGenerator`) pro generování klíčů.

Pravidlo: knihovna smí počítat **matematiku a hash**, ale nesmí za mě **šifrovat, dešifrovat, podepisovat ani ověřovat podpis**.

## 5. GUI (Avalonia) – neobhajuji, hlavní je JEDNOTNOST

GUI kód neobhajuji, takže tady nemusí být kód extra jednoduchý. Priorita je, aby **všechny aplikace
vypadaly a chovaly se skoro stejně** a lišily se jen ovládacími prvky specifickými pro danou šifru.

- Struktura jako `dotnet new avalonia.app`, ale Avalonia 11.3.6 a .NET 10 (nainstalovaná šablona je pro Avalonii 12,
  takže nový úkol vychází z U01). Code-behind stačí, MVVM není potřeba.
- GUI jen čte vstupy → volá Cipher třídu → zobrazuje výsledek. **Žádná logika šifry v GUI.**
- Všechny úkoly mají **stejný `MainWindow.axaml`** až na panel s klíčem/parametry a případnou tabulku.
  Rozložení zkopíruj z U01 a měň jen to nutné. Co jde, patří do sdíleného `ViceCityTheme.axaml`.
- Chyby z backendu (výjimky) zachyť a zobraz ve stavovém řádku okna, aplikace nesmí spadnout.

Společné rozložení:
- nahoře banner s tapetou a název šifry,
- vlevo: vstupní text, pod ním filtrovaný text (read-only),
- uprostřed: panel s klíčem/parametry (jediná část, která se mezi úkoly mění),
- tlačítka **Zašifrovat** / **Dešifrovat** / **Vymazat** vždy na stejném místě,
- vpravo: výstup (read-only); u šifer s maticí jednoduchá mřížka (`UniformGrid` s `TextBlock`y –
  nepoužívej DataGrid, je to další balíček),
- stejná velikost okna, fonty, okraje a rozestupy ve všech úkolech.

### Vizuální styl – GTA VI / Vice City
- Prohlédni si tapetu v `assets/` a **odvoď z ní paletu** (západ slunce: magenta/růžová → oranžová
  → fialová, tyrkysové akcenty). Barvy definuj jako zdroje v `ViceCityTheme.axaml`.
- Pozadí okna: diagonální `LinearGradientBrush` přímo v XAML.
- Čitelnost má přednost: textová pole a panely tmavé poloprůhledné s bílým textem,
  tapetu nedávej pod text – jen jako banner v hlavičce.
- Tlačítka ve stylu **Liquid Glass** (jako na iPhonu): průhledná barevná výplň z palety (hlavní magenta,
  `secondary` oranžová s tmavým textem), odlesk na horním okraji, světlý obrys, měkký stín, plně zaoblená.
  Hover (jasnější, lehce větší) a stisk (lehce menší) přes `:pointerover` a `:pressed`
  v `ViceCityTheme.axaml`. Skutečný backdrop blur Avalonia 11 nemá, sklo se napodobuje vrstvami průhlednosti.
- Fonty: **Paytone One** (Google Fonts, licence OFL) pro banner, nadpisy panelů a tlačítka, **Inter** ze šablony
  pro všechen ostatní text (pole, popisky, výstup). Lilita One nemá české háčky a u Titan One splývá „í“ s „i“
  (čárka je ve stejné výšce jako tečka), proto se nepoužívají. Nový font se musí ověřit na vykresleném okně.
  Soubory fontu a `OFL.txt` jsou v `_shared/Assets/Fonts/` a patří do `shared-files.txt` každého úkolu.

## 6. Ověření

- Po každé změně `dotnet build` daného úkolu bez warningů a `scripts/check-shared.sh` bez rozdílů.
- Ověř stand-alone: zkopíruj složku úkolu do dočasného adresáře mimo repo a spusť tam `dotnet build`.
- Testy v `tests/Krypto.Tests`:
  - `Decrypt(Encrypt(x)) == Filter(x)`,
  - příklady ze zadání (pokud tam jsou),
  - okrajové případy: prázdný vstup, neplatný klíč, diakritika, čísla, mezery.
- Testy piš stejně jednoduše jako zbytek kódu.

## 7. Komunikace

- Odpovídej česky, stručně.
- Když si nejsi jistý výkladem zadání, zeptej se dřív, než to naprogramuješ.
- Po dokončení úkolu napiš krátké „jak to obhájit“: 3–5 bodů, co se v kódu děje a kde.
