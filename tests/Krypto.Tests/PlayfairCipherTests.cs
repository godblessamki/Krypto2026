extern alias Playfair;

using System.Text;
using Playfair::U02_Playfair;
using Xunit;
using CharMatrix = Playfair::Krypto.Shared.CharMatrix;

namespace Krypto.Tests;

public class PlayfairCipherTests
{
    [Fact]
    public void EncryptsExampleFromComment()
    {
        Assert.Equal("OBAF", PlayfairCipher.Encrypt("AHOJ", "MONARCHY", false));
        Assert.Equal("AHOI", PlayfairCipher.Decrypt("OBAF", "MONARCHY", false));
    }

    // příklad z anglické Wikipedie, na kterou odkazuje zadání
    [Fact]
    public void EncryptsExampleFromWikipedia()
    {
        string cipherText = PlayfairCipher.Encrypt("hidethegoldinthetreestump", "playfair example", false);

        Assert.Equal("BMODZ BXDNA BEKUD MUIXM MOUVI F", cipherText);
    }

    [Fact]
    public void BuildsTableFromKeyWithoutRepeatedLetters()
    {
        CharMatrix table = PlayfairCipher.BuildTable("Šašek 123!", true);

        // SASEK -> S A E K, potom zbytek abecedy bez W
        Assert.Equal("SAEKB", Row(table, 0));
        Assert.Equal("CDFGH", Row(table, 1));
        Assert.Equal("UVXYZ", Row(table, 4));
    }

    [Theory]
    [InlineData("AA", "AXAX")]
    [InlineData("XX", "XQXQ")]
    [InlineData("ABX", "ABXQ")]
    [InlineData("ABC", "ABCX")]
    [InlineData("BALLOON", "BALXLOON")]
    public void SplitsIntoBigrams(string text, string expected)
    {
        Assert.Equal(expected, PlayfairCipher.SplitIntoBigrams(text));
    }

    [Theory]
    [InlineData("AHOJ PEPO SEJDEME SE V 5 U MOSTU")]
    [InlineData("TAM A SEM A AUTO")]
    [InlineData("SEM AHOJ")]
    [InlineData("JSEM TAM ")]
    [InlineData("DEN 5 AN5")]
    [InlineData("KONEC 5")]
    [InlineData("55 1000 99")]
    [InlineData("ANNA MMM")]
    [InlineData("  ")]
    [InlineData("")]
    public void DecryptReturnsFilteredText(string text)
    {
        AssertRoundTrip(text, true);
        AssertRoundTrip(text, false);
    }

    // X a Q chybí záměrně: u nich nelze vždy poznat výplň od skutečného písmene
    [Fact]
    public void DecryptReturnsFilteredTextForRandomTexts()
    {
        string characters = "AEMNOFU 15";
        Random random = new Random(1);

        for (int attempt = 0; attempt < 20000; attempt++)
        {
            StringBuilder text = new StringBuilder();
            int length = random.Next(0, 15);
            for (int i = 0; i < length; i++)
            {
                text.Append(characters[random.Next(characters.Length)]);
            }

            AssertRoundTrip(text.ToString(), attempt % 2 == 0);
        }
    }

    [Fact]
    public void ReplacesMissingLetterByVersion()
    {
        Assert.Equal("VIV", PlayfairCipher.Decrypt(PlayfairCipher.Encrypt("WIW", "KLIC", true), "KLIC", true));
        Assert.Equal("IAI", PlayfairCipher.Decrypt(PlayfairCipher.Encrypt("JAJ", "KLIC", false), "KLIC", false));
    }

    [Theory]
    [InlineData("")]
    [InlineData("123 !?")]
    public void RejectsKeyWithoutLetters(string key)
    {
        Assert.Throws<ArgumentException>(() => PlayfairCipher.Encrypt("AHOJ", key, true));
    }

    [Theory]
    [InlineData("ABC")]
    [InlineData("AABC")]
    [InlineData("AW")]
    public void RejectsInvalidCipherText(string cipherText)
    {
        Assert.Throws<ArgumentException>(() => PlayfairCipher.Decrypt(cipherText, "KLIC", true));
    }

    private static void AssertRoundTrip(string text, bool isCzech)
    {
        string expected = isCzech ? text.Replace('W', 'V') : text.Replace('J', 'I');
        string cipherText = PlayfairCipher.Encrypt(text, "MONARCHY", isCzech);

        Assert.Equal(expected, PlayfairCipher.Decrypt(cipherText, "MONARCHY", isCzech));
    }

    private static string Row(CharMatrix table, int row)
    {
        StringBuilder result = new StringBuilder();
        for (int column = 0; column < table.Size; column++)
        {
            result.Append(table.CharAt(row, column));
        }

        return result.ToString();
    }
}
