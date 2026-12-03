# U02 – Playfair

Značení: 🟦 sdílené (viz `00_Sdileny_kod.md`), 🟨 opakuje se v jiné šifře, 🟥 jen tento úkol.
Čísla řádků jsou v `U02_Playfair/PlayfairCipher.cs`.

## Jak šifra funguje

Playfair je **bigramová substituce**: šifruje se vždy **dvojice písmen** najednou podle tabulky 5×5.

1. **Tabulka:** nejdřív klíč (každé písmeno jen jednou), pak zbytek abecedy. Abeceda má 26 písmen a v tabulce je
   25 polí, takže jedno chybí: **CZ verze W** (nahrazuje se V), **EN verze J** (nahrazuje se I).
2. **Dvojice:** text se rozdělí na dvojice. Když by ve dvojici byla stejná písmena, vloží se mezi ně výplň `X`
   (u `XX` výplň `Q`). Lichý konec se doplní také výplní.
3. **Tři pravidla** pro dvojici v tabulce:

| Situace | Šifrování | Dešifrování |
|---|---|---|
| stejný **řádek** | písmena **vpravo** (na konci tabulky se pokračuje zleva) | písmena vlevo |
| stejný **sloupec** | písmena **pod** (dole se pokračuje shora) | písmena nad |
| **obdélník** | každé písmeno si vezme **sloupec toho druhého** (řádek si ponechá) | totéž |

### Ruční příklad (EN, klíč MONARCHY)

Tabulka:

```
M O N A R
C H Y B D
E F G I K
L P Q S T
U V W X Z
```

`AHOJ` → J = I → `AHOI` → bigramy `AH` `OI`.
- `A` (řádek 0, sloupec 3), `H` (1, 1): jiný řádek i sloupec → obdélník: `A` → řádek 0, sloupec 1 = `O`; `H` → řádek 1, sloupec 3 = `B`. → **OB**
- `O` (0, 1), `I` (2, 3): obdélník: `O` → (0, 3) = `A`; `I` → (2, 1) = `F`. → **AF**

Výsledek `OBAF` (je v komentáři třídy i v testech). Další pravidla na stejné tabulce:
- stejný řádek: `MO` → `ON`; na okraji `AR` → `RM` (za `R` je znovu `M`),
- stejný sloupec: `MC` → `CE`.

### Výplně na příkladu `BALLOON`

`BA` `LX` `LO` `ON` (mezi `LL` se vloží `X`) → `BALXLOON`.

## Tok dat

```
Encrypt:  BuildTable → Filter → SplitIntoBigrams → TransformBigrams (posun +1) → GroupByFive
Decrypt:  BuildTable → FilterCipherText → ValidateCipherText → TransformBigrams (posun −1) → RemoveFillers → DecodeMarkers
```

## Kód metoda po metodě

### `PrepareKey(key, isCzech)` – ř. 25 🟨
`RemoveSpaces(TextFilter.Filter(key, false))` – jen písmena (zadání: ošetření platí i pro klíč). Prázdný klíč → chyba.
Potom `ReplaceMissingLetter` (🟦), aby klíč neobsahoval písmeno, které v tabulce není.
**Obdobná metoda `PrepareKey` je v U03** (tam bez náhrady písmene, klíč jen řadí sloupce).

### `BuildTable(key, isCzech)` – ř. 36 🟨
1. `PrepareKey`
2. `missingLetter = TextFilter.GetMissingLetter(isCzech)` (🟦) a vyřazení z abecedy
3. `new CharMatrix(CharMatrix.BuildFromKey(preparedKey, tableAlphabet), TableSize)` (🟦)

**Stejný vzor `BuildFromKey` + `new CharMatrix` je v U03 `BuildTable`.**

### `Filter(plainText, isCzech)` – ř. 48 🟨
`Filter` → `EncodeMarkers` → `ReplaceMissingLetter`. Stejný jako v U01, jen s náhradou písmene (a U03 5×5 dělá totéž).

### `FilterCipherText` – ř. 56 🟨
Identická s U01 a U03.

### `SplitIntoBigrams(text)` – ř. 63 🟥
`while` smyčka s pozicí. Vezme `first = text[position]`:
- když existuje další znak a **je jiný**, dvojice je `first + další`, posun o 2,
- jinak (stejné písmeno, nebo konec textu) dvojice je `first + FillerFor(first)` a **posun jen o 1**, takže druhé
  písmeno přijde do následující dvojice.

Výsledek má vždy sudou délku a žádná dvojice nemá dvě stejná písmena.

### `FillerFor(letter)` – ř. 128 🟥
Vrací `X`, ale u `X` vrací `Q` (kdyby se `XX` dělilo znovu pomocí `X`, vznikla by stejná dvojice).
To je „paradoxní situace“ ze zadání.

### `FormatBigrams` – ř. 91 🟨
Zobrazení `ABCD` → `AB CD` (pro filtrovaný text v okně). **Stejnou myšlenku jako `GroupByFive`** (🟦), jen se
skupinou po dvou.

### `Encrypt` – ř. 107 🟥 (kostra 🟨)
`BuildTable` → `SplitIntoBigrams(Filter(...))` → `TransformBigrams(…, EncryptShift)` → `GroupByFive` (🟦).

### `Decrypt` – ř. 117 🟥
`BuildTable` → `FilterCipherText` → `ValidateCipherText` → `TransformBigrams(…, DecryptShift)` → `RemoveFillers`
→ `DecodeMarkers` (🟦).

### `ValidateCipherText` – ř. 139 🟥
Vyhodí chybu, když má šifrový text lichou délku nebo když je ve dvojici dvakrát stejné písmeno. Takovou dvojici Playfair
nikdy nevytvoří, takže jde o poškozený vstup. Písmeno, které v tabulce není (např. W v CZ), odhalí až `CharMatrix.PositionOf`.

### `TransformBigrams(bigrams, table, shift)` – ř. 156 🟥 (jádro šifry)
Smyčka po dvojicích. Zjistí řádek a sloupec obou písmen (`RowOf`, `ColumnOf` z 🟦 `CharMatrix`) a podle situace:
- **stejný řádek:** `CharAt(row, (column + shift) % 5)`,
- **stejný sloupec:** `CharAt((row + shift) % 5, column)`,
- **obdélník:** `CharAt(firstRow, secondColumn)` a `CharAt(secondRow, firstColumn)`.

`EncryptShift = 1`, `DecryptShift = TableSize − 1 = 4`. Posun o 4 je v modulu 5 totéž co posun o −1, takže jedna metoda
dělá obojí a modulo řeší přechod přes okraj. Obdélník je symetrický, proto pro něj posun nehraje roli.

### `RemoveFillers(bigrams)` – ř. 191 🟥
Po dešifrování je potřeba výplně odstranit (jinak by se rozbily značky mezer). U dvojice `(first, second)`
je `second` výplň, když **současně**:
1. `second == FillerFor(first)`,
2. dvojice je **poslední**, nebo další dvojice **začíná znovu písmenem `first`** (to je typický rozdělený dvojitý znak),
3. `second` **není součástí značky** (`IsPartOfMarker`).

### `IsPartOfMarker` a `ContainsAt` – ř. 219, 238 🟥
Značky mezer a čísel obsahují `X`. Příklad: `TAM ` → `TAMXMEZERAX`. Dvojice `MX` následovaná `M` by
vypadala jako rozdělené `MM`, takže by se `X` smazalo a rozbila by se mezera. Proto se před smazáním prověří, zda
pozice leží uvnitř nějaké značky. Značky se získávají přes `TextFilter.EncodeMarkers`, takže zůstávají na jednom místě.

## Kde se kód opakuje

| Co | Kde |
|---|---|
| `Filter` (+ náhrada písmene) | 🟨 U01, U03 (U03 jen pro 5×5) |
| `FilterCipherText` | 🟨 identická v U01 a U03 |
| `PrepareKey` (`RemoveSpaces(Filter(...))`) | 🟨 obdoba v U03 |
| `BuildTable` (`BuildFromKey` + `new CharMatrix`) | 🟨 obdoba v U03 |
| `FormatBigrams` | 🟨 podobá se 🟦 `GroupByFive` |
| `RowOf`, `ColumnOf`, `CharAt`, `BuildFromKey` | 🟦 `CharMatrix` (sdílí i U03) |

## Známá omezení (umět říct)

- Po dešifrování může zmizet **skutečné `X`**, pokud vyjde jako výplň (např. text končí na `X` v sudé pozici,
  nebo `AXA` zarovnané do dvojice). Totéž vzácně u `Q` mezi mezerami. To vychází z podstaty šifry, výplň nelze odlišit od písmene.
- Wikipedia příklad (`hidethegoldinthetreestump`, klíč `playfair example`) se shoduje: `BMODZ BXDNA BEKUD MUIXM MOUVI F`.

## Možné otázky

- **Proč tabulka 5×5 a ne 6×6?** Tradiční Playfair, 25 polí, proto se jedno písmeno sloučí.
- **Proč `X` jako výplň a co když je text už `XX`?** Použije se `Q`.
- **Proč `% TableSize` a posun 4 při dešifrování?** Jedna metoda pro oba směry; −1 ≡ 4 (mod 5).
- **Je to bezpečnější než afinní šifra?** Ano, šifruje dvojice (25 · 24 = 600 možných bigramů místo 26 písmen), ale
  pořád jde prolomit statistikou bigramů.
