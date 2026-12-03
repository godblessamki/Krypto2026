# Sdílený kód (`Shared/`) – naučit se jednou, platí ve všech úkolech

Tyhle soubory jsou **bajt po bajtu stejné** ve všech úkolech (zdroj je `_shared/Shared/`, do úkolů je kopíruje
`scripts/sync-shared.sh`). Proto je v ostatních souborech v `obhajoba/` jen označím a odkážu sem.

## Značení v celé složce `obhajoba/`

| Značka | Význam |
|---|---|
| 🟦 **SDÍLENÉ** | Kód ze `Shared/`, identický soubor ve všech úkolech. Vysvětlen v tomto souboru. |
| 🟨 **OPAKUJE SE** | Stejný nebo skoro stejný kód je i v jiné Cipher třídě (u každého napsáno kde). |
| 🟥 **JEN TENTO ÚKOL** | Jádro dané šifry. Tohle se u obhajoby ptají nejvíc. |

## Kdo co používá

| Soubor | U01 Afinní | U02 Playfair | U03 ADFGVX |
|---|:-:|:-:|:-:|
| `Alphabet.cs` | ✅ | ✅ | ✅ |
| `TextFilter.cs` | ✅ | ✅ | ✅ |
| `OutputFormat.cs` | ✅ | ✅ | ✅ |
| `MathUtils.cs` (`ModInverse`) | ✅ | – | – |
| `CharMatrix.cs` | – | ✅ | ✅ |

---

## `Alphabet.cs` 🟦

Abeceda A–Z a převod **znak ↔ index** (A = 0 … Z = 25).

| Člen | Co dělá |
|---|---|
| `Letters` | řetězec `"ABC…Z"` |
| `Digits` | řetězec `"0123456789"` |
| `Size` | konstanta 26 (žádné magické číslo v kódu šifer) |
| `IndexOf(char)` | pozice písmene v abecedě (`'H'` → 7) |
| `CharAt(int)` | písmeno na pozici (7 → `'H'`) |
| `IsLetter`, `IsDigit` | test, zda je znak písmeno A–Z / číslice |

---

## `TextFilter.cs` 🟦 (filtr textu, nejdůležitější sdílený soubor)

Zadání chce: odstranit diakritiku a balast, **zachovat mezery a čísla**. Šifry umí jen písmena, proto se
mezery a číslice dočasně přepíšou na **značky z písmen** a po dešifrování se vrátí.

### Postup (stejný ve všech šifrách)

```
vstup → Filter → EncodeMarkers → (ReplaceMissingLetter) → šifrování → … → DecodeMarkers → výstup
```

### `Filter(text, keepDigits)`

1. `\r\n` → `\n`, aby konec řádku z Windows nedal dvě mezery.
2. `ToUpperInvariant()` – velká písmena.
3. `Normalize(FormD)` – rozloží `Č` na `C` + samostatný háček. Háček není A–Z, takže ho smyčka zahodí.
4. Smyčka přes znaky: písmeno A–Z se ponechá, číslice jen když `keepDigits`, jakákoli bílá mezera
   (mezera, tabulátor, nový řádek) se změní na obyčejnou mezeru, vše ostatní (`!`, `.`, `-` …) zmizí.

Příklad: `"Ahoj Pepo, sejdeme se v 5 u mostu."` → `"AHOJ PEPO SEJDEME SE V 5 U MOSTU"`.

### `EncodeMarkers(text, encodeDigits)`

| Znak | Značka |
|---|---|
| mezera | `XMEZERAX` |
| číslice 0–9 (jen když `encodeDigits`) | `XNUM` + písmeno + `X`, kde písmeno je z `ABCDEFGHIK` (0 = A, 5 = F, 9 = K) |

`5` → `XNUMFX`. Písmeno J v seznamu **záměrně chybí**, protože v tabulce 5×5 se J mění na I
a značka by se rozbila. Žádná značka neobsahuje J, W ani Q.

### `DecodeMarkers(text)`

Opačný směr: `Replace("XMEZERAX", " ")` a potom cyklem přes číslice 0–9 `Replace("XNUM?X", číslice)`.

### `GetMissingLetter(isCzech)` a `ReplaceMissingLetter(text, isCzech)`

Tabulka 5×5 má 25 polí, abeceda 26 písmen, takže jedno chybí:

| Verze | Chybí | Nahrazuje se |
|---|---|---|
| CZ | `W` | `V` |
| EN | `J` | `I` |

### Známá omezení filtru (umět říct)

- Když uživatel napíše přímo `XMEZERAX`, po dešifrování z toho bude mezera.
- Diakritika se jen odstraní (`č` → `C`), nepřevádí se jinak.

---

## `OutputFormat.cs` 🟦

- `GroupByFive(text)`: `"ABCDEFGHIJKL"` → `"ABCDE FGHIJ KL"`. Před každý znak s indexem násobku 5 (kromě nuly) vloží mezeru.
- `RemoveSpaces(text)`: `Replace(" ", "")`. Používá se při čtení šifrového textu a při přípravě klíče.

---

## `MathUtils.cs` 🟦 (jen U01)

### `ModInverse(value, modulus)` – rozšířený Eukleidův algoritmus

Hledá `x`, pro které platí `(value · x) mod modulus = 1`. Vedle zbytků se počítají **koeficienty**,
které říkají, kolikrát je v daném zbytku obsažena hodnota `value`.

Ruční průchod pro `value = 3`, `modulus = 26`:

| Krok | podíl | zbytek | koeficient |
|---|---|---|---|
| start | – | 26, 3 | 0, 1 |
| 1 | 26 / 3 = 8 | 2 | 0 − 8·1 = −8 |
| 2 | 3 / 2 = 1 | 1 | 1 − 1·(−8) = 9 |
| 3 | 2 / 1 = 2 | 0 | −8 − 2·9 = −26 |

Smyčka končí, když je zbytek 0. Poslední nenulový zbytek je 1 (největší společný dělitel), takže inverze
existuje a je to koeficient z předchozího kroku: **9**. Kontrola: 3 · 9 = 27 = 1 (mod 26). Pokud je zbytek jiný než 1,
čísla jsou soudělná a metoda vyhodí výjimku. Záporný výsledek se přičtením modulu převede na kladný.

---

## `CharMatrix.cs` 🟦 (U02, U03)

Čtvercová tabulka znaků (5×5, 6×6). Je uložená jako **jeden řetězec po řádcích**, takže znak na řádku `r` a sloupci `c`
je na pozici `r · Size + c`.

| Člen | Co dělá |
|---|---|
| konstruktor | zkontroluje, že počet znaků je `size · size` |
| `CharAt(row, column)` | znak na souřadnicích |
| `RowOf(char)` / `ColumnOf(char)` | souřadnice znaku: `pozice / Size` a `pozice % Size` |
| `BuildFromKey(key, alphabet)` | pořadí znaků: nejdřív klíč, potom zbytek abecedy, **žádný znak dvakrát** |
| `BuildRandom(alphabet, random)` | náhodné pořadí abecedy |
| `MissingCharacters(entered, alphabet)` | znaky abecedy, které uživatel ještě nezadal |

### `BuildFromKey` – příklad

Klíč `MONARCHY`, abeceda bez J. Prochází se `"MONARCHY" + "ABCDEFGHIKLMNOPQRSTUVWXYZ"`:
znak se přidá, jen když je v abecedě **a** ještě nebyl použit. Výsledek: `MONARCHYBDEFGIKLPQSTUVWXZ`,
po řádcích `MONAR / CHYBD / EFGIK / LPQST / UVWXZ`.

### `BuildRandom` – Fisher-Yatesovo míchání

Od posledního místa k prvnímu se vybere náhodná pozice z ještě nezamíchané části (`0 … last`) a obsah se
prohodí s pozicí `last`. Každá permutace je stejně pravděpodobná a žádný znak se neztratí ani nezdvojí.

### `PositionOf` (soukromá)

Najde znak v řetězci. Když tam není, vyhodí českou chybu místo tichého vrácení `-1`.

---

## Co se u obhajoby ptají na sdílený kód

- **Proč značky z písmen?** Šifra pracuje jen s abecedou, ale zadání chce zachovat mezery a čísla.
- **Proč `FormD`?** Rozloží písmeno s diakritikou na základ + samostatnou diakritiku, kterou filtr zahodí.
- **Proč v `DigitLetters` chybí J?** V tabulkách, kde se J nahrazuje I, by se značka změnila.
- **Proč je kód ve `_shared/` a kopíruje se?** Každý úkol musí jít odevzdat a spustit samostatně, ale pravidla
  filtru musí být všude stejná.
