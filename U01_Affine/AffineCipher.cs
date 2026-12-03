using System.Numerics;
using System.Text;
using Krypto.Shared;

namespace U01_Affine;

// Afinní šifra je monoalfabetická substituce: písmenům A-Z přiřadíme čísla 0-25.
// Šifrování: y = (a * x + b) mod 26. Dešifrování: x = aInverse * (y - b) mod 26.
// Číslo a musí být nesoudělné s 26, jinak by k němu neexistovala inverze a text by nešel dešifrovat.
//
// Příklad (a = 3, b = 5): AHOJ -> indexy 0 7 14 9 -> (3x + 5) mod 26 = 5 0 21 6 -> FAVG
// Dešifrování: aInverse = 9, protože 3 * 9 = 27 = 1 (mod 26).
public static class AffineCipher
{
    private const int MaxB = Alphabet.Size - 1;

    // Ošetření klíče.
    public static void ValidateKey(int a, int b)
    {
        if (a < 1 || a >= Alphabet.Size || BigInteger.GreatestCommonDivisor(a, Alphabet.Size) != 1)
        {
            throw new ArgumentException("Klíč a musí být jedno z čísel 1, 3, 5, 7, 9, 11, 15, 17, 19, 21, 23, 25 (nesoudělné s 26).");
        }

        if (b < 0 || b > MaxB)
        {
            throw new ArgumentException("Klíč b musí být číslo od 0 do 25.");
        }
    }

    // Otevřený text: odstraníme balast a mezery i číslice přepíšeme na značky z písmen.
    public static string Filter(string plainText)
    {
        string filteredText = TextFilter.Filter(plainText, true);
        return TextFilter.EncodeMarkers(filteredText, true);
    }

    // Šifrový text: necháme jen písmena, mezery mezi pěticemi zahodíme.
    public static string FilterCipherText(string cipherText)
    {
        string filteredText = TextFilter.Filter(cipherText, false);
        return OutputFormat.RemoveSpaces(filteredText);
    }

    public static string Encrypt(string plainText, int a, int b)
    {
        ValidateKey(a, b);
        string preparedText = Filter(plainText);

        StringBuilder cipherText = new StringBuilder();
        foreach (char letter in preparedText)
        {
            cipherText.Append(EncryptLetter(letter, a, b));
        }

        return OutputFormat.GroupByFive(cipherText.ToString());
    }

    public static string Decrypt(string cipherText, int a, int b)
    {
        ValidateKey(a, b);
        string preparedText = FilterCipherText(cipherText);
        int inverseA = (int)MathUtils.ModInverse(a, Alphabet.Size);

        StringBuilder plainText = new StringBuilder();
        foreach (char letter in preparedText)
        {
            plainText.Append(DecryptLetter(letter, inverseA, b));
        }

        return TextFilter.DecodeMarkers(plainText.ToString());
    }

    // Šifrová abeceda: čím se nahradí A, B, C ... Z.
    public static string BuildCipherAlphabet(int a, int b)
    {
        ValidateKey(a, b);

        StringBuilder cipherAlphabet = new StringBuilder();
        foreach (char letter in Alphabet.Letters)
        {
            cipherAlphabet.Append(EncryptLetter(letter, a, b));
        }

        return cipherAlphabet.ToString();
    }

    private static char EncryptLetter(char letter, int a, int b)
    {
        int plainIndex = Alphabet.IndexOf(letter);
        int cipherIndex = (a * plainIndex + b) % Alphabet.Size;
        return Alphabet.CharAt(cipherIndex);
    }

    private static char DecryptLetter(char letter, int inverseA, int b)
    {
        int cipherIndex = Alphabet.IndexOf(letter);

        // přičtení 26 zajistí, že číslo před operací modulo nebude záporné
        int plainIndex = inverseA * (cipherIndex - b + Alphabet.Size) % Alphabet.Size;
        return Alphabet.CharAt(plainIndex);
    }
}
