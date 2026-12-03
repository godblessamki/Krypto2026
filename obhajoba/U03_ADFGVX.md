# U03 – ADFGX / ADFGVX

Značení: 🟦 sdílené (viz `00_Sdileny_kod.md`), 🟨 opakuje se v jiné šifře, 🟥 jen tento úkol.
Čísla řádků jsou v `U03_ADFGVX/AdfgvxCipher.cs`.

## Jak šifra funguje

Šifra z 1. světové války. Šifruje se **ve dvou krocích**:

1. **Substituce (Polybiův čtverec).** Znaky jsou v tabulce 5×5 (**ADFGX**) nebo 6×6 (**ADFGVX**, obsahuje i číslice).
   Řádky a sloupce se označí písmeny `A D F G X` (u 6×6 `A D F G V X`). Každý znak textu se nahradí **dvojicí písmen**
   – popiskem svého řádku a popiskem svého sloupce.
2. **Transpozice sloupců.** Výsledek se zapíše po řádcích pod **klíčové slovo** (tolik sloupců, kolik má klíč písmen),
   sloupce se seřadí podle abecedního pořadí písmen klíče a čtou se **po sloupcích**.

Dešifrování jde pozpátku. Tabulku musí znát oba konce (proto se generuje a zobrazuje).

### Ruční příklad 1 (ADFGX, EN, klíč `DA`)

Tabulka (EN: J → I):

```
    A D F G X
A   B T A L P
D   D H O Z K
F   Q F V S N
G   G I C U X
X   M R E W Y
```

`FAX`: `F` je v řádku F, sloupci D → `FD`; `A` je v řádku A, sloupci F → `AF`; `X` je v řádku G, sloupci X → `GX`.
Po substituci: `FDAFGX`.

Pod klíč `DA` (2 sloupce):

```
D A
F D
A F
G X
```

Písmeno `A` je v abecedě první, takže se čte nejdřív jeho sloupec (`DFX`), pak sloupec `D` (`FAG`):
**`DFX FAG`**.

### Ruční příklad 2 (ADFGVX, klíč `PRIVACY`, příklad z Wikipedie)

Tabulka 6×6:

```
    A D F G V X
A   N A 1 C 3 H
D   8 T B 2 O M
F   E 5 W R P D
G   4 F 6 G 7 I
V   9 J 0 K L Q
X   S U V X Y Z
```

Text `ATTACKAT1200AM` → `AD DD DD AD AG VG AD DD AF DG VF VF AD DX` (28 písmen).

Pod klíč (7 sloupců):

```
P R I V A C Y
A D D D D D A
D A G V G A D
D D A F D G V
F V F A D D X
```

Pořadí podle abecedy: `A C I P R V Y`. Sloupce se přečtou v tomto pořadí:

| Písmeno klíče | A | C | I | P | R | V | Y |
|---|---|---|---|---|---|---|---|
| Sloupec | DGDD | DAGD | DGAF | ADDF | DADV | DVFA | ADVX |

Výsledek: **`DGDD DAGD DGAF ADDF DADV DVFA ADVX`** (shoduje se s Wikipedií, je v testech).

## Tok dat

```
Encrypt:  Filter → PrepareKey → BuildTable → Substitute → Transpose
Decrypt:  FilterCipherText → PrepareKey → BuildTable → ValidateCipherText → Untranspose → Unsubstitute → DecodeMarkers
```

## Kód metoda po metodě

### `GetLabels(useAdfgvx)` – ř. 24 🟥
Vrací popisky `"ADFGX"` nebo `"ADFGVX"`.

### `PrepareKey(key)` – ř. 35 🟨
`RemoveSpaces(TextFilter.Filter(key, false))`: jen písmena. Minimum jsou 2 písmena (`MinKeyLength`).
**Obdobná metoda je v U02** (tam nezkracuje a navíc nahrazuje chybějící písmeno).

### `Filter(plainText, useAdfgvx, isCzech)` – ř. 48 🟨
`TextFilter.Filter(…, true)` → `EncodeMarkers(…, !useAdfgvx)` → u 5×5 ještě `ReplaceMissingLetter`.
**Rozdíl od U01 a U02:** u 6×6 jsou číslice v tabulce, takže se **nepřepisují** na značky (`encodeDigits = false`).

### `FilterCipherText` – ř. 62 🟨
Identická s U01 a U02.

### `GetTableAlphabet(useAdfgvx, isCzech)` – ř. 124 🟥 (část 🟨)
- 6×6: `Alphabet.Letters + Alphabet.Digits` (36 znaků),
- 5×5: abeceda bez chybějícího písmene (`TextFilter.GetMissingLetter`, 🟦). **Stejný princip jako `BuildTable` v U02.**

### `PrepareTableText(tableText, …)` – ř. 136 🟥
Z ručně zadaných znaků nechá písmena a číslice, zahodí mezery a u 5×5 nahradí chybějící písmeno.

### `BuildTable(tableText, useAdfgvx, isCzech)` – ř. 75 🟨
`CharMatrix.BuildFromKey(preparedText, alphabet)` (🟦) → `new CharMatrix(…, tableSize)`.
Co uživatel nezadal, **doplní se podle abecedy**. **Stejný vzor jako `BuildTable` v U02.**

### `GenerateTableText(useAdfgvx, isCzech)` – ř. 69 🟥
`CharMatrix.BuildRandom(GetTableAlphabet(…), new Random())` (🟦 Fisher-Yates). Náhodná tabulka jako řetězec.

### `MissingCharacters(tableText, …)` – ř. 90 🟥
Vrací znaky, které v ručně zadané tabulce ještě chybí (zobrazuje se v okně: „Zbývá: …“).

### `Encrypt` – ř. 98 🟥 (kostra 🟨)
Filtr → klíč → tabulka → `Substitute` → `Transpose`.

### `Decrypt` – ř. 109 🟥
Filtr šifrového textu → klíč → tabulka → `ValidateCipherText` → `Untranspose` → `Unsubstitute` → `DecodeMarkers` (🟦).

### `ValidateCipherText(cipherText, labels)` – ř. 148 🟥
Šifrový text smí obsahovat jen popisky (`ADFGX`/`ADFGVX`) a musí mít sudou délku (každý znak = 2 písmena).

### `Substitute(text, table, labels)` – ř. 165 🟥
Pro každý znak: `labels[table.RowOf(c)]` + `labels[table.ColumnOf(c)]`. Používá 🟦 `CharMatrix.RowOf/ColumnOf`.

### `Unsubstitute(text, table, labels)` – ř. 178 🟥
Po dvou písmenech: `row = labels.IndexOf(první)`, `column = labels.IndexOf(druhé)` → `table.CharAt(row, column)` (🟦).

### `GetColumnOrder(key)` – ř. 192 🟥
Vrátí pole: na pozici `rank` je číslo sloupce, který je v abecedním pořadí `rank`-tý. Pro každé `rank` smyčka najde
**nejmenší dosud nepoužité písmeno klíče**. Protože se porovnává přísně (`<`), při shodě vyhrává sloupec vlevo
(stejná písmena klíče jdou zleva doprava).

Pro `PRIVACY` vyjde `[4, 5, 2, 0, 1, 3, 6]` = `A C I P R V Y`.

### `Transpose(text, key)` – ř. 218 🟥
Pro každý sloupec v pořadí `GetColumnOrder` přečte znaky `column, column + k, column + 2k, …` (k = délka klíče)
a sloupce oddělí mezerou (zadání: „mezeru dle sloupců“). Prázdné sloupce (klíč delší než text) se vynechají.

### `Untranspose(cipherText, key)` – ř. 248 🟥 (nejtěžší metoda)
Ze známé délky `n` a délky klíče `k`:
- `shortColumnLength = n / k`,
- `longColumnCount = n % k`: **prvních `n % k` sloupců** (podle původní pozice v klíči) je o znak delších, protože do posledního neúplného řádku se dostaly jen ony.

Potom v pořadí `GetColumnOrder` načítá `columnLength` znaků a ukládá je do pole na pozici `row * k + column`,
čímž vrací text do původních řádků. Pro příklad `PRIVACY`: `n = 28`, `k = 7` → `n / k = 4`, `n % k = 0`, všechny sloupce mají 4 znaky.

## Kde se kód opakuje

| Co | Kde |
|---|---|
| `Filter` (`Filter` + `EncodeMarkers`) | 🟨 U01, U02; u 5×5 i `ReplaceMissingLetter` jako U02 |
| `FilterCipherText` | 🟨 identická v U01 a U02 |
| `PrepareKey` (`RemoveSpaces(Filter(...))`) | 🟨 obdoba v U02 |
| `BuildTable` (`BuildFromKey` + `new CharMatrix`) | 🟨 obdoba v U02 |
| `GetTableAlphabet` pro 5×5 | 🟨 stejný princip jako `BuildTable` v U02 |
| `RowOf`, `ColumnOf`, `CharAt`, `BuildFromKey`, `BuildRandom`, `MissingCharacters` | 🟦 `CharMatrix` |
| `DecodeMarkers`, `GetMissingLetter`, `ReplaceMissingLetter` | 🟦 `TextFilter` |

## Možné otázky

- **Proč dvě fáze?** Substituce zmatou písmena, transpozice rozbije dvojice (fractionation + transposition).
- **Jak se pozná délka sloupců při dešifrování?** Z délky šifrového textu a délky klíče (`n / k` a `n % k`).
- **Proč se šifrový text skládá jen z `A D F G (V) X`?** Historicky byla zvolena písmena, která se v Morseově abecedě dají dobře od sebe rozlišit, aby při přenosu vznikalo méně chyb.
- **Co když jsou v klíči stejná písmena?** Řadí se zleva doprava (`<` při hledání nejmenšího).
- **Jaký je rozdíl mezi ADFGX a ADFGVX?** Velikost tabulky (25 × 6 popisků proti 36) a že 6×6 obsahuje číslice přímo,
  takže se nepřepisují na značky.
- **Co když uživatel zadá jen část tabulky?** Zbytek se doplní podle abecedy; okno ukáže, co chybělo (světlejší buňky).
