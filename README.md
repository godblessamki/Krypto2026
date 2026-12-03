# Krypto2026

Školní úkoly z kryptografie. Každý úkol je **samostatná aplikace** v C# s grafickým rozhraním
([Avalonia UI](https://avaloniaui.net/) 11, .NET 10), která běží na macOS i Windows.
Šifry jsou naprogramované ručně, bez kryptografických knihoven.

## Úkoly

| Úkol | Šifra | Stav |
|---|---|---|
| [`U01_Affine`](U01_Affine) | Afinní šifra | hotovo |
| [`U02_Playfair`](U02_Playfair) | Playfair (CZ/EN tabulka 5×5) | hotovo |
| [`U03_ADFGVX`](U03_ADFGVX) | ADFGX a ADFGVX | hotovo |
| `U04_RSA` | RSA s blokovým šifrováním | připravuje se |
| `U05_Signature` | Elektronický podpis (RSA + SHA3-512) | připravuje se |
| `U06_Steganography` | Steganografie (LSB v obrázku) | bonus, připravuje se |

## Ukázky

### U01 – Afinní šifra
![Afinní šifra](docs/screenshots/u01-afinni.png)

### U02 – Playfair
![Playfair](docs/screenshots/u02-playfair.png)

### U03 – ADFGX / ADFGVX
![ADFGX](docs/screenshots/u03-adfgx.png)

![ADFGVX](docs/screenshots/u03-adfgvx.png)

Ruční zadání matice: zadané znaky jsou zvýrazněné, zbytek se doplní podle abecedy.

![ADFGVX, ruční matice](docs/screenshots/u03-adfgvx-rucni-matice.png)

## Co umí všechny aplikace

- **Zachovají mezery a čísla.** Mezera a číslice se před šifrováním dočasně přepíšou na značky z písmen
  (`XMEZERAX`, `XNUM?X`) a po dešifrování se vrátí zpět. Diakritika a speciální znaky se odstraní.
- Okno má všude stejné rozložení: vstup a filtrovaný text vlevo, klíč a parametry uprostřed, výstup vpravo,
  tlačítka **Zašifrovat**, **Dešifrovat** a **Vymazat** dole.
- Chyby (špatný klíč, neplatný šifrový text) se zobrazí ve stavovém řádku, aplikace nespadne.

## Spuštění

Potřebuješ [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). Z kořene repa:

```bash
dotnet run --project U01_Affine
dotnet run --project U02_Playfair
dotnet run --project U03_ADFGVX
```

Každou složku úkolu lze také zkopírovat jinam a spustit samostatně (`dotnet run` ve složce úkolu),
protože úkoly na sobě nezávisí.

V Rideru otevři soubor `.sln` ve složce úkolu (například `U01_Affine/U01_Affine.sln`).

## Testy

```bash
dotnet test tests/Krypto.Tests
```

Testy ověřují příklady z literatury (např. ADFGVX z Wikipedie), tvar `Decrypt(Encrypt(x)) = Filter(x)`,
okrajové případy (prázdný vstup, neplatný klíč, diakritika, čísla, mezery) a také to, že všechny úkoly
filtrují text a tvoří tabulky stejně.

## Struktura repa

```
_shared/            zdroj sdíleného kódu (filtr textu, abeceda, matice, styl, fonty)
U01_Affine/         samostatný projekt: AffineCipher.cs (logika), MainWindow (okno)
U02_Playfair/       samostatný projekt
U03_ADFGVX/         samostatný projekt
tests/Krypto.Tests/ xUnit testy všech úkolů
scripts/            sync-shared.sh, check-shared.sh
obhajoba/           podklady k obhajobě: vysvětlení šifer a kódu
docs/screenshots/   obrázky pro README
```

### Sdílený kód

Co potřebuje více úkolů, je jednou ve `_shared/` a do úkolů se kopíruje skriptem. Každý úkol má seznam
potřebných souborů v `shared-files.txt`.

```bash
scripts/sync-shared.sh     # zkopíruje sdílené soubory do úkolů
scripts/check-shared.sh    # ověří, že kopie jsou ve všech úkolech identické
```

Kopie v úkolech se needitují ručně, změny se dělají ve `_shared/`.

## Architektura

- **Backend** (`*Cipher.cs` a `Shared/`) neví nic o oknech. Je psaný jednoduše: krátké metody, jeden krok
  algoritmu na metodu, české komentáře a ručně spočítaný příklad na začátku každé třídy.
- **GUI** (`MainWindow.axaml`) jen čte vstupy, volá metody šifry a zobrazuje výsledek.

Podrobné vysvětlení šifer a kódu je ve složce [`obhajoba/`](obhajoba), nejdřív sdílený kód
([`00_Sdileny_kod.md`](obhajoba/00_Sdileny_kod.md)).

## Vzhled

Styl ve stylu GTA VI / Vice City je definovaný jednou ve `_shared/Styles/ViceCityTheme.axaml`: gradient z barev
západu slunce, poloprůhledná tmavá pole, tlačítka ve stylu Liquid Glass. Nadpisy a tlačítka používají font
[Paytone One](https://fonts.google.com/specimen/Paytone+One) (licence SIL OFL, soubor licence je v
`_shared/Assets/Fonts/`), ostatní text font Inter.

## Poznámky

- Zadání úkolů nejsou součástí repa.
- Elektronický podpis (U05) bude používat hash SHA3-512 z knihovny BouncyCastle. Samotné RSA a podpis jsou
  naprogramované ručně.
