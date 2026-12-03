using System.Text;

namespace Krypto.Shared;

// Čtvercová šifrovací tabulka znaků (např. 5x5), plněná po řádcích.
public class CharMatrix
{
    private readonly string characters;

    public int Size { get; }

    public CharMatrix(string characters, int size)
    {
        if (characters.Length != size * size)
        {
            throw new ArgumentException("Počet znaků neodpovídá velikosti tabulky.");
        }

        this.characters = characters;
        Size = size;
    }

    public char CharAt(int row, int column)
    {
        // tabulka je uložená jako jeden řetězec, každý řádek má Size znaků
        return characters[row * Size + column];
    }

    public int RowOf(char character)
    {
        return PositionOf(character) / Size;
    }

    public int ColumnOf(char character)
    {
        return PositionOf(character) % Size;
    }

    // Pořadí znaků v tabulce: nejdřív klíč, potom zbytek abecedy, žádný znak dvakrát.
    public static string BuildFromKey(string key, string alphabet)
    {
        StringBuilder result = new StringBuilder();
        foreach (char character in key + alphabet)
        {
            bool isInAlphabet = alphabet.Contains(character);
            bool isAlreadyUsed = result.ToString().Contains(character);

            if (isInAlphabet && !isAlreadyUsed)
            {
                result.Append(character);
            }
        }

        return result.ToString();
    }

    // Náhodné pořadí znaků abecedy (Fisher-Yatesovo míchání).
    public static string BuildRandom(string alphabet, Random random)
    {
        char[] characters = alphabet.ToCharArray();

        // od konce vybereme náhodné místo z dosud nezamíchané části a znaky prohodíme
        for (int last = characters.Length - 1; last > 0; last--)
        {
            int randomPosition = random.Next(last + 1);

            char kept = characters[last];
            characters[last] = characters[randomPosition];
            characters[randomPosition] = kept;
        }

        return new string(characters);
    }

    // Znaky abecedy, které uživatel do tabulky ještě nezadal.
    public static string MissingCharacters(string entered, string alphabet)
    {
        StringBuilder missing = new StringBuilder();
        foreach (char character in alphabet)
        {
            if (!entered.Contains(character))
            {
                missing.Append(character);
            }
        }

        return missing.ToString();
    }

    private int PositionOf(char character)
    {
        int position = characters.IndexOf(character);
        if (position < 0)
        {
            throw new ArgumentException($"Znak {character} v šifrovací tabulce není.");
        }

        return position;
    }
}
