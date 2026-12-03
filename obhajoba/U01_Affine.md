# U01 – Afinní šifra

Značení: 🟦 sdílené (viz `00_Sdileny_kod.md`), 🟨 opakuje se v jiné šifře, 🟥 jen tento úkol.
Čísla řádků jsou v `U01_Affine/AffineCipher.cs`.

## Jak šifra funguje

Afinní šifra je **monoalfabetická substituce**: každé písmeno se vždy nahradí stejným písmenem.
Písmenům A–Z se přiřadí čísla 0–25 a šifruje se vzorcem

```
ŠT = (a · OT + b) mod 26
```

- `b` je posun (jako u Caesarovy šifry),
- `a` je násobek. Musí být **nesoudělné s 26**, tedy `gcd(a, 26) = 1`. Jinak by se dvě různá písmena zašifrovala
  stejně a text by nešel dešifrovat. Povolená `a`: 1, 3, 5, 7, 9, 11, 15, 17, 19, 21, 23, 25 (12 hodnot).
- Dešifrování: `OT = a⁻¹ · (ŠT − b) mod 26`, kde `a⁻¹` je **modulární inverze** (`a · a⁻¹ ≡ 1 mod 26`).

### Ruční příklad (a = 3, b = 5)

| Písmeno | index x | 3x + 5 | mod 26 | výsledek |
|---|---|---|---|---|
| A | 0 | 5 | 5 | F |
| H | 7 | 26 | 0 | A |
| O | 14 | 47 | 21 | V |
| J | 9 | 32 | 6 | G |

`AHOJ` → `FAVG` (stejný příklad je v komentáři třídy i v testech).

Dešifrování: `a⁻¹ = 9`, protože 3 · 9 = 27 = 1 (mod 26). Například `V` (21): 9 · (21 − 5 + 26) = 9 · 42 = 378,
378 mod 26 = 14 → `O`. ✅

## Tok dat

```
Encrypt:  Filter → ValidateKey → pro každé písmeno EncryptLetter → GroupByFive
Decrypt:  FilterCipherText → ValidateKey → ModInverse → pro každé písmeno DecryptLetter → DecodeMarkers
```

## Kód metoda po metodě

### `ValidateKey(a, b)` – ř. 18 🟥
Ošetření klíče podle zadání. Vyhodí `ArgumentException` s českou zprávou, když:
- `a` není v rozsahu 1–25 nebo `BigInteger.GreatestCommonDivisor(a, 26) != 1`,
- `b` není v rozsahu 0–25.

`BigInteger.GreatestCommonDivisor` je povolená matematika (nešifruje nic).

### `Filter(plainText)` – ř. 32 🟨
Dvě volání: `TextFilter.Filter(text, true)` (🟦) a `TextFilter.EncodeMarkers(…, true)` (🟦).
**Stejný vzor je v U02 a U03** (tam se přidá náhrada chybějícího písmene).

### `FilterCipherText(cipherText)` – ř. 39 🟨
`TextFilter.Filter(…, false)` a `RemoveSpaces`. **Řádek po řádku identická metoda je i v U02 a U03** (v každé Cipher třídě
zvlášť). Z šifrového textu zahodí číslice i mezery mezi pěticemi.

### `Encrypt` – ř. 45 🟥 (kostra 🟨)
1. `ValidateKey`
2. `Filter` → text se značkami
3. `foreach` přes písmena → `EncryptLetter`
4. `OutputFormat.GroupByFive` (🟦) → pětice oddělené mezerou

### `Decrypt` – ř. 59 🟥
1. `ValidateKey`
2. `FilterCipherText`
3. `inverseA = MathUtils.ModInverse(a, 26)` (🟦)
4. `foreach` přes písmena → `DecryptLetter`
5. `TextFilter.DecodeMarkers` (🟦) vrátí mezery a čísla

### `EncryptLetter` – ř. 88 🟥
`plainIndex = Alphabet.IndexOf(letter)`, `cipherIndex = (a * plainIndex + b) % 26`, výsledek `Alphabet.CharAt`.
Modulo zajistí, že se za `Z` pokračuje od `A`.

### `DecryptLetter` – ř. 95 🟥
`plainIndex = inverseA * (cipherIndex - b + 26) % 26`. **Přičtení 26 je kvůli tomu, aby výraz před modulem
nebyl záporný** (v C# je `-3 % 26` rovno `-3`, ne 23).

### `BuildCipherAlphabet(a, b)` – ř. 75 🟥
Zašifruje každé písmeno A–Z. Slouží jen k zobrazení „šifrové abecedy“ v okně (pro `a=3, b=5`: `FILORUXADGJMPSVYBEHKNQTWZC`).

## Kde se kód opakuje

| Co | Kde |
|---|---|
| `Filter`: `TextFilter.Filter` + `EncodeMarkers` | 🟨 U02 `Filter`, U03 `Filter` |
| `FilterCipherText` | 🟨 identická v U02 i U03 |
| `GroupByFive` na výstupu | 🟦 sdílené, používá U02 (U03 dělí podle sloupců) |
| `Alphabet`, `TextFilter`, `OutputFormat`, `MathUtils` | 🟦 sdílené |

## Okrajové případy, které se testují

- prázdný vstup → prázdný výstup,
- neplatné `a` (0, 2, 13, 27) a `b` (−1, 26) → výjimka,
- diakritika, čísla, mezery, speciální znaky (`Ahoj Pepo, sejdeme se v 5 u mostu.` ↔ `AHOJ PEPO SEJDEME SE V 5 U MOSTU`),
- `Decrypt(Encrypt(x))` pro všech 12 hodnot `a` a všech 26 hodnot `b`.

## Možné otázky

- **Proč musí být `a` nesoudělné s 26?** Bez inverze nejde dešifrovat, šifra by nebyla vzájemně jednoznačná.
- **Kolik je všech klíčů?** 12 · 26 = 312.
- **Jak najdeš inverzi?** Rozšířený Eukleidův algoritmus (`MathUtils.ModInverse`), ruční průchod je v `00_Sdileny_kod.md`.
- **Je šifra bezpečná?** Ne, je to monoalfabetická substituce: lze ji prolomit frekvenční analýzou, nebo jen
  vyzkoušením 312 klíčů.
- **Co dělá `GroupByFive`?** Jen vzhled; dešifrování mezery zahodí.
