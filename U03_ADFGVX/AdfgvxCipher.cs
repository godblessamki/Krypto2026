using System.Text;
using Krypto.Shared;

namespace U03_ADFGVX;

// ADFGX (tabulka 5x5) a ADFGVX (tabulka 6x6 s číslicemi) šifrují ve dvou krocích.
// 1) Substituce: každý znak se nahradí dvojicí písmen = popisek jeho řádku a sloupce v tabulce.
// 2) Transpozice: výsledek se zapíše po řádcích pod klíčové slovo a vypíše po sloupcích
//    v pořadí, v jakém jsou písmena klíče v abecedě. Dešifrování jde stejnými kroky pozpátku.
//
// Příklad (ADFGX, EN, tabulka BTALP DHOZK QFVSN GICUX MREWY, klíč DA):
// FAX -> F = řádek F, sloupec D = FD; A = řádek A, sloupec F = AF; X = řádek G, sloupec X = GX -> FDAFGX
// pod klíč DA po dvou písmenech: FD / AF / GX; písmeno A klíče je v abecedě první,
// takže se čte nejdřív jeho sloupec (DFX), potom sloupec D (FAG) -> šifrový text DFX FAG
public static class AdfgvxCipher
{
    private const string AdfgxLabels = "ADFGX";
    private const string AdfgvxLabels = "ADFGVX";
    private const int AdfgxTableSize = 5;
    private const int AdfgvxTableSize = 6;
    private const int MinKeyLength = 2;

    // Popisky řádků a sloupců tabulky.
    public static string GetLabels(bool useAdfgvx)
    {
        if (useAdfgvx)
        {
            return AdfgvxLabels;
        }

        return AdfgxLabels;
    }

    // Ošetření klíče: jen písmena, bez diakritiky, mezer a číslic.
    public static string PrepareKey(string key)
    {
        string filteredKey = OutputFormat.RemoveSpaces(TextFilter.Filter(key, false));
        if (filteredKey.Length < MinKeyLength)
        {
            throw new ArgumentException("Klíč musí mít alespoň 2 písmena.");
        }

        return filteredKey;
    }

    // Otevřený text: stejný filtr a značky jako u předchozích šifer.
    // V tabulce 6x6 jsou číslice, takže se na značky přepisují jen v tabulce 5x5.
    public static string Filter(string plainText, bool useAdfgvx, bool isCzech)
    {
        string filteredText = TextFilter.Filter(plainText, true);
        string encodedText = TextFilter.EncodeMarkers(filteredText, !useAdfgvx);

        if (useAdfgvx)
        {
            return encodedText;
        }

        return TextFilter.ReplaceMissingLetter(encodedText, isCzech);
    }

    // Šifrový text: necháme jen písmena, mezery mezi sloupci zahodíme.
    public static string FilterCipherText(string cipherText)
    {
        string filteredText = TextFilter.Filter(cipherText, false);
        return OutputFormat.RemoveSpaces(filteredText);
    }

    // Náhodná tabulka jako řetězec znaků po řádcích.
    public static string GenerateTableText(bool useAdfgvx, bool isCzech)
    {
        return CharMatrix.BuildRandom(GetTableAlphabet(useAdfgvx, isCzech), new Random());
    }

    // Tabulka z ručně zadaných znaků; co uživatel nezadal, se doplní podle abecedy.
    public static CharMatrix BuildTable(string tableText, bool useAdfgvx, bool isCzech)
    {
        string alphabet = GetTableAlphabet(useAdfgvx, isCzech);
        string preparedText = PrepareTableText(tableText, useAdfgvx, isCzech);

        int tableSize = AdfgxTableSize;
        if (useAdfgvx)
        {
            tableSize = AdfgvxTableSize;
        }

        return new CharMatrix(CharMatrix.BuildFromKey(preparedText, alphabet), tableSize);
    }

    // Znaky, které ještě v ručně zadané tabulce chybí.
    public static string MissingCharacters(string tableText, bool useAdfgvx, bool isCzech)
    {
        string alphabet = GetTableAlphabet(useAdfgvx, isCzech);
        string preparedText = PrepareTableText(tableText, useAdfgvx, isCzech);

        return CharMatrix.MissingCharacters(preparedText, alphabet);
    }

    public static string Encrypt(string plainText, string tableText, string key, bool useAdfgvx, bool isCzech)
    {
        string preparedText = Filter(plainText, useAdfgvx, isCzech);
        string preparedKey = PrepareKey(key);
        CharMatrix table = BuildTable(tableText, useAdfgvx, isCzech);

        string substitutedText = Substitute(preparedText, table, GetLabels(useAdfgvx));

        return Transpose(substitutedText, preparedKey);
    }

    public static string Decrypt(string cipherText, string tableText, string key, bool useAdfgvx, bool isCzech)
    {
        string preparedText = FilterCipherText(cipherText);
        string preparedKey = PrepareKey(key);
        CharMatrix table = BuildTable(tableText, useAdfgvx, isCzech);
        string labels = GetLabels(useAdfgvx);
        ValidateCipherText(preparedText, labels);

        string substitutedText = Untranspose(preparedText, preparedKey);
        string plainText = Unsubstitute(substitutedText, table, labels);

        return TextFilter.DecodeMarkers(plainText);
    }

    // Abeceda tabulky: 5x5 má 25 písmen (jedno chybí), 6x6 má všech 26 písmen a 10 číslic.
    private static string GetTableAlphabet(bool useAdfgvx, bool isCzech)
    {
        if (useAdfgvx)
        {
            return Alphabet.Letters + Alphabet.Digits;
        }

        char missingLetter = TextFilter.GetMissingLetter(isCzech);

        return Alphabet.Letters.Replace(missingLetter.ToString(), "");
    }

    private static string PrepareTableText(string tableText, bool useAdfgvx, bool isCzech)
    {
        string filteredText = OutputFormat.RemoveSpaces(TextFilter.Filter(tableText, true));

        if (useAdfgvx)
        {
            return filteredText;
        }

        return TextFilter.ReplaceMissingLetter(filteredText, isCzech);
    }

    private static void ValidateCipherText(string cipherText, string labels)
    {
        foreach (char letter in cipherText)
        {
            if (!labels.Contains(letter))
            {
                throw new ArgumentException("Šifrový text smí obsahovat jen písmena " + labels + ".");
            }
        }

        if (cipherText.Length % 2 != 0)
        {
            throw new ArgumentException("Šifrový text musí mít sudý počet písmen.");
        }
    }

    // Substituce: znak -> popisek jeho řádku + popisek jeho sloupce.
    private static string Substitute(string text, CharMatrix table, string labels)
    {
        StringBuilder result = new StringBuilder();
        foreach (char character in text)
        {
            result.Append(labels[table.RowOf(character)]);
            result.Append(labels[table.ColumnOf(character)]);
        }

        return result.ToString();
    }

    // Opačný krok: dvojice písmen (řádek, sloupec) -> znak z tabulky.
    private static string Unsubstitute(string text, CharMatrix table, string labels)
    {
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < text.Length; i += 2)
        {
            int row = labels.IndexOf(text[i]);
            int column = labels.IndexOf(text[i + 1]);
            result.Append(table.CharAt(row, column));
        }

        return result.ToString();
    }

    // Pořadí sloupců podle abecedy klíče. Stejná písmena klíče jdou za sebou zleva doprava.
    private static int[] GetColumnOrder(string key)
    {
        int[] columnOrder = new int[key.Length];
        bool[] isUsed = new bool[key.Length];

        for (int rank = 0; rank < key.Length; rank++)
        {
            // hledáme nejmenší dosud nepoužité písmeno klíče
            int smallestColumn = -1;
            for (int column = 0; column < key.Length; column++)
            {
                bool isSmaller = smallestColumn == -1 || key[column] < key[smallestColumn];
                if (!isUsed[column] && isSmaller)
                {
                    smallestColumn = column;
                }
            }

            isUsed[smallestColumn] = true;
            columnOrder[rank] = smallestColumn;
        }

        return columnOrder;
    }

    // Transpozice: text po řádcích pod klíč, výpis po sloupcích, sloupce oddělené mezerou.
    private static string Transpose(string text, string key)
    {
        int[] columnOrder = GetColumnOrder(key);

        StringBuilder result = new StringBuilder();
        foreach (int column in columnOrder)
        {
            // sloupec obsahuje každý key.Length-tý znak textu, od pozice column
            StringBuilder columnText = new StringBuilder();
            for (int position = column; position < text.Length; position += key.Length)
            {
                columnText.Append(text[position]);
            }

            if (columnText.Length > 0)
            {
                if (result.Length > 0)
                {
                    result.Append(' ');
                }

                result.Append(columnText);
            }
        }

        return result.ToString();
    }

    // Opačná transpozice: ze známé délky textu spočítáme, jak dlouhý byl každý sloupec,
    // a znaky vrátíme na jejich původní místo v řádcích.
    private static string Untranspose(string cipherText, string key)
    {
        int[] columnOrder = GetColumnOrder(key);
        int shortColumnLength = cipherText.Length / key.Length;
        int longColumnCount = cipherText.Length % key.Length;

        char[] text = new char[cipherText.Length];
        int readPosition = 0;
        foreach (int column in columnOrder)
        {
            // posledního řádku se dostalo jen prvním sloupcům, proto jsou ty o znak delší
            int columnLength = shortColumnLength;
            if (column < longColumnCount)
            {
                columnLength++;
            }

            for (int row = 0; row < columnLength; row++)
            {
                text[row * key.Length + column] = cipherText[readPosition];
                readPosition++;
            }
        }

        return new string(text);
    }
}
