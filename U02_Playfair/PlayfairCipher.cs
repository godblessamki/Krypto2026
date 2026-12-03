using System.Text;
using Krypto.Shared;

namespace U02_Playfair;

// Playfair je bigramová substituce: šifruje vždy dvojici písmen podle tabulky 5x5.
// Tabulka začíná klíčem (bez opakování) a pokračuje zbytkem abecedy; v CZ verzi se W nahrazuje V, v EN verzi J za I.
// Pravidla: stejný řádek -> písmena vpravo, stejný sloupec -> písmena pod, jinak rohy obdélníku (řádek zůstává).
// Dvě stejná písmena ve dvojici se rozdělí výplňovým X (u dvojice XX se použije Q), lichý text se jím doplní.
//
// Příklad (EN, klíč MONARCHY), tabulka po řádcích: MONAR CHYBD EFGIK LPQST UVWXZ
// AHOJ -> J=I -> bigramy AH OI -> oba tvoří obdélník -> OB AF -> šifrový text OBAF
public static class PlayfairCipher
{
    private const int TableSize = 5;
    private const int BigramLength = 2;
    private const char Filler = 'X';
    private const char SecondFiller = 'Q';

    // posun v tabulce: při šifrování o 1 dopředu, při dešifrování o 1 zpět (4 = -1 mod 5)
    private const int EncryptShift = 1;
    private const int DecryptShift = TableSize - 1;

    // Ošetření klíče: jen písmena, bez diakritiky, mezer a číslic.
    public static string PrepareKey(string key, bool isCzech)
    {
        string filteredKey = OutputFormat.RemoveSpaces(TextFilter.Filter(key, false));
        if (filteredKey.Length == 0)
        {
            throw new ArgumentException("Klíč musí obsahovat alespoň jedno písmeno.");
        }

        return TextFilter.ReplaceMissingLetter(filteredKey, isCzech);
    }

    public static CharMatrix BuildTable(string key, bool isCzech)
    {
        string preparedKey = PrepareKey(key, isCzech);

        // z 26 písmen jedno vypustíme, aby se abeceda vešla do 25 polí
        char missingLetter = TextFilter.GetMissingLetter(isCzech);
        string tableAlphabet = Alphabet.Letters.Replace(missingLetter.ToString(), "");

        return new CharMatrix(CharMatrix.BuildFromKey(preparedKey, tableAlphabet), TableSize);
    }

    // Otevřený text: stejný filtr a značky jako u afinní šifry, navíc náhrada chybějícího písmene.
    public static string Filter(string plainText, bool isCzech)
    {
        string filteredText = TextFilter.Filter(plainText, true);
        string encodedText = TextFilter.EncodeMarkers(filteredText, true);
        return TextFilter.ReplaceMissingLetter(encodedText, isCzech);
    }

    // Šifrový text: necháme jen písmena, mezery mezi pěticemi zahodíme.
    public static string FilterCipherText(string cipherText)
    {
        string filteredText = TextFilter.Filter(cipherText, false);
        return OutputFormat.RemoveSpaces(filteredText);
    }

    // Rozdělí text na dvojice; výsledek má vždy sudou délku a žádnou dvojici ze stejných písmen.
    public static string SplitIntoBigrams(string text)
    {
        StringBuilder bigrams = new StringBuilder();
        int position = 0;
        while (position < text.Length)
        {
            char first = text[position];
            bool hasNext = position + 1 < text.Length;

            if (hasNext && text[position + 1] != first)
            {
                bigrams.Append(first);
                bigrams.Append(text[position + 1]);
                position += BigramLength;
            }
            else
            {
                // stejná písmena nebo konec textu: doplníme výplň, druhé písmeno přijde do další dvojice
                bigrams.Append(first);
                bigrams.Append(FillerFor(first));
                position += 1;
            }
        }

        return bigrams.ToString();
    }

    // "ABCD" -> "AB CD" (pro zobrazení)
    public static string FormatBigrams(string bigrams)
    {
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < bigrams.Length; i++)
        {
            if (i > 0 && i % BigramLength == 0)
            {
                result.Append(' ');
            }

            result.Append(bigrams[i]);
        }

        return result.ToString();
    }

    public static string Encrypt(string plainText, string key, bool isCzech)
    {
        CharMatrix table = BuildTable(key, isCzech);
        string bigrams = SplitIntoBigrams(Filter(plainText, isCzech));

        string cipherText = TransformBigrams(bigrams, table, EncryptShift);

        return OutputFormat.GroupByFive(cipherText);
    }

    public static string Decrypt(string cipherText, string key, bool isCzech)
    {
        CharMatrix table = BuildTable(key, isCzech);
        string preparedText = FilterCipherText(cipherText);
        ValidateCipherText(preparedText);

        string bigrams = TransformBigrams(preparedText, table, DecryptShift);

        return TextFilter.DecodeMarkers(RemoveFillers(bigrams));
    }

    private static char FillerFor(char letter)
    {
        // X nemůžeme rozdělit zase písmenem X, vznikla by stejná dvojice
        if (letter == Filler)
        {
            return SecondFiller;
        }

        return Filler;
    }

    private static void ValidateCipherText(string cipherText)
    {
        if (cipherText.Length % BigramLength != 0)
        {
            throw new ArgumentException("Šifrový text musí mít sudý počet písmen.");
        }

        for (int i = 0; i < cipherText.Length; i += BigramLength)
        {
            if (cipherText[i] == cipherText[i + 1])
            {
                throw new ArgumentException("Šifrový text Playfair nemůže obsahovat dvojici stejných písmen.");
            }
        }
    }

    // Tři pravidla Playfair. Šifrování a dešifrování se liší jen směrem posunu.
    private static string TransformBigrams(string bigrams, CharMatrix table, int shift)
    {
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < bigrams.Length; i += BigramLength)
        {
            int firstRow = table.RowOf(bigrams[i]);
            int firstColumn = table.ColumnOf(bigrams[i]);
            int secondRow = table.RowOf(bigrams[i + 1]);
            int secondColumn = table.ColumnOf(bigrams[i + 1]);

            if (firstRow == secondRow)
            {
                // stejný řádek: posun do strany, modulo kvůli přechodu z konce na začátek
                result.Append(table.CharAt(firstRow, (firstColumn + shift) % TableSize));
                result.Append(table.CharAt(secondRow, (secondColumn + shift) % TableSize));
            }
            else if (firstColumn == secondColumn)
            {
                // stejný sloupec: posun dolů (nahoru)
                result.Append(table.CharAt((firstRow + shift) % TableSize, firstColumn));
                result.Append(table.CharAt((secondRow + shift) % TableSize, secondColumn));
            }
            else
            {
                // obdélník: každé písmeno zůstane ve svém řádku a vezme si sloupec toho druhého
                result.Append(table.CharAt(firstRow, secondColumn));
                result.Append(table.CharAt(secondRow, firstColumn));
            }
        }

        return result.ToString();
    }

    // Po dešifrování odstraní výplně: druhé písmeno dvojice, které je výplní prvního
    // a za kterým následuje znovu první písmeno (nebo konec textu).
    private static string RemoveFillers(string bigrams)
    {
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < bigrams.Length; i += BigramLength)
        {
            char first = bigrams[i];
            char second = bigrams[i + 1];
            int nextPosition = i + BigramLength;

            bool isLastBigram = nextPosition == bigrams.Length;
            bool splitsDoubleLetter = !isLastBigram && bigrams[nextPosition] == first;

            bool isFiller = second == FillerFor(first)
                && (isLastBigram || splitsDoubleLetter)
                && !IsPartOfMarker(bigrams, i + 1);

            result.Append(first);
            if (!isFiller)
            {
                result.Append(second);
            }
        }

        return result.ToString();
    }

    // Značky mezer a číslic začínají i končí písmenem X. Takové X není výplň a nesmí se smazat,
    // např. "TAM " -> TAMXMEZERAX, kde by dvojice MX před M vypadala jako rozdělené MM.
    private static bool IsPartOfMarker(string text, int position)
    {
        if (ContainsAt(text, TextFilter.EncodeMarkers(" ", false), position))
        {
            return true;
        }

        foreach (char digit in Alphabet.Digits)
        {
            if (ContainsAt(text, TextFilter.EncodeMarkers(digit.ToString(), true), position))
            {
                return true;
            }
        }

        return false;
    }

    // Leží znak na pozici position uvnitř některého výskytu značky?
    private static bool ContainsAt(string text, string marker, int position)
    {
        for (int start = position - marker.Length + 1; start <= position; start++)
        {
            bool fitsIntoText = start >= 0 && start + marker.Length <= text.Length;
            if (fitsIntoText && text.Substring(start, marker.Length) == marker)
            {
                return true;
            }
        }

        return false;
    }
}
