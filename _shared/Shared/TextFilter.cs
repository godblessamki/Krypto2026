using System.Text;

namespace Krypto.Shared;

// Úprava textu před šifrováním a po dešifrování.
public static class TextFilter
{
    private const string SpaceMarker = "XMEZERAX";
    private const string DigitMarkerStart = "XNUM";
    private const string DigitMarkerEnd = "X";

    // Písmeno na pozici 0-9 zastupuje číslici (0 = A, 5 = F, 9 = K).
    // Chybí J, aby značky fungovaly i v tabulkách, kde se J nahrazuje za I.
    private const string DigitLetters = "ABCDEFGHIK";

    // Ponechá jen písmena A-Z, mezery a případně číslice. Vše ostatní zahodí.
    public static string Filter(string text, bool keepDigits)
    {
        // konec řádku z Windows jsou dva znaky, ale má z něj být jen jedna mezera
        string unifiedText = text.Replace("\r\n", "\n");

        // FormD rozloží např. "Č" na "C" + samostatný háček; háček pak neprojde filtrem
        string decomposedText = unifiedText.ToUpperInvariant().Normalize(NormalizationForm.FormD);

        StringBuilder result = new StringBuilder();
        foreach (char character in decomposedText)
        {
            if (Alphabet.IsLetter(character))
            {
                result.Append(character);
            }
            else if (keepDigits && Alphabet.IsDigit(character))
            {
                result.Append(character);
            }
            else if (char.IsWhiteSpace(character))
            {
                // nový řádek i tabulátor bereme jako mezeru
                result.Append(' ');
            }
        }

        return result.ToString();
    }

    // Šifra umí jen písmena, proto mezery (a číslice) přepíšeme na značky složené z písmen.
    public static string EncodeMarkers(string text, bool encodeDigits)
    {
        StringBuilder result = new StringBuilder();
        foreach (char character in text)
        {
            if (character == ' ')
            {
                result.Append(SpaceMarker);
            }
            else if (encodeDigits && Alphabet.IsDigit(character))
            {
                int digit = Alphabet.Digits.IndexOf(character);
                result.Append(DigitMarkerStart + DigitLetters[digit] + DigitMarkerEnd);
            }
            else
            {
                result.Append(character);
            }
        }

        return result.ToString();
    }

    // Tabulka 5x5 má jen 25 polí, proto jedno písmeno abecedy chybí: v CZ verzi W, v EN verzi J.
    public static char GetMissingLetter(bool isCzech)
    {
        if (isCzech)
        {
            return 'W';
        }

        return 'J';
    }

    // Chybějící písmeno se v textu nahradí podobným: W za V (CZ), J za I (EN).
    public static string ReplaceMissingLetter(string text, bool isCzech)
    {
        if (isCzech)
        {
            return text.Replace('W', 'V');
        }

        return text.Replace('J', 'I');
    }

    // Opačný krok po dešifrování: značky vrátíme zpět na mezery a číslice.
    public static string DecodeMarkers(string text)
    {
        string result = text.Replace(SpaceMarker, " ");

        for (int digit = 0; digit < Alphabet.Digits.Length; digit++)
        {
            string marker = DigitMarkerStart + DigitLetters[digit] + DigitMarkerEnd;
            result = result.Replace(marker, Alphabet.Digits[digit].ToString());
        }

        return result;
    }
}
