namespace Krypto.Shared;

// Anglická abeceda A-Z a převody mezi znakem a jeho indexem (A = 0 ... Z = 25).
public static class Alphabet
{
    public const string Letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    public const string Digits = "0123456789";
    public const int Size = 26;

    public static int IndexOf(char letter)
    {
        return Letters.IndexOf(letter);
    }

    public static char CharAt(int index)
    {
        return Letters[index];
    }

    public static bool IsLetter(char character)
    {
        return Letters.Contains(character);
    }

    public static bool IsDigit(char character)
    {
        return Digits.Contains(character);
    }
}
