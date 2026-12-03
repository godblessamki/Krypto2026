using System.Text;

namespace Krypto.Shared;

// Formátování šifrového textu.
public static class OutputFormat
{
    private const int GroupSize = 5;

    // "ABCDEFGHIJKL" -> "ABCDE FGHIJ KL"
    public static string GroupByFive(string text)
    {
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < text.Length; i++)
        {
            // před každou další pětici vložíme oddělovací mezeru
            if (i > 0 && i % GroupSize == 0)
            {
                result.Append(' ');
            }

            result.Append(text[i]);
        }

        return result.ToString();
    }

    public static string RemoveSpaces(string text)
    {
        return text.Replace(" ", "");
    }
}
