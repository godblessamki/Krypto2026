using Krypto.Shared;
using U01_Affine;
using Xunit;

namespace Krypto.Tests;

public class AffineCipherTests
{
    [Fact]
    public void EncryptsExampleFromAssignment()
    {
        Assert.Equal("F", AffineCipher.Encrypt("A", 3, 5));
    }

    [Fact]
    public void EncryptsExampleFromComment()
    {
        Assert.Equal("FAVG", AffineCipher.Encrypt("AHOJ", 3, 5));
        Assert.Equal("AHOJ", AffineCipher.Decrypt("FAVG", 3, 5));
    }

    [Fact]
    public void KeepsSpacesAndDigits()
    {
        string cipherText = AffineCipher.Encrypt("Ahoj Pepo, sejdeme se v 5 u mostu.", 3, 5);

        Assert.Equal("AHOJ PEPO SEJDEME SE V 5 U MOSTU", AffineCipher.Decrypt(cipherText, 3, 5));
    }

    [Fact]
    public void DecryptReturnsFilteredTextForEveryValidKey()
    {
        string text = "Příliš žluťoučký kůň 0123456789\nwxyz";
        string expected = TextFilter.Filter(text, true);
        int[] validA = { 1, 3, 5, 7, 9, 11, 15, 17, 19, 21, 23, 25 };

        foreach (int a in validA)
        {
            for (int b = 0; b < Alphabet.Size; b++)
            {
                string cipherText = AffineCipher.Encrypt(text, a, b);
                Assert.Equal(expected, AffineCipher.Decrypt(cipherText, a, b));
            }
        }
    }

    [Fact]
    public void GroupsOutputByFive()
    {
        Assert.Equal("ABCDE FGHIJ KL", AffineCipher.Encrypt("abcdefghijkl", 1, 0));
    }

    [Fact]
    public void FilterRemovesDiacriticsAndSpecialCharacters()
    {
        Assert.Equal("CRZ ", TextFilter.Filter("čř!ž.-\r\n", true));
    }

    [Fact]
    public void FilterReplacesSpaceAndDigitWithMarkers()
    {
        Assert.Equal("AXMEZERAXXNUMFX", AffineCipher.Filter("a 5"));
    }

    [Fact]
    public void EmptyTextGivesEmptyResult()
    {
        Assert.Equal("", AffineCipher.Encrypt("", 3, 5));
        Assert.Equal("", AffineCipher.Decrypt("", 3, 5));
    }

    [Theory]
    [InlineData(0, 5)]
    [InlineData(2, 5)]
    [InlineData(13, 5)]
    [InlineData(27, 5)]
    [InlineData(3, -1)]
    [InlineData(3, 26)]
    public void RejectsInvalidKey(int a, int b)
    {
        Assert.Throws<ArgumentException>(() => AffineCipher.Encrypt("AHOJ", a, b));
        Assert.Throws<ArgumentException>(() => AffineCipher.Decrypt("FAVG", a, b));
    }
}
