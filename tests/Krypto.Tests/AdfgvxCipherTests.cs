extern alias Adfgvx;

using Adfgvx::U03_ADFGVX;
using Krypto.Shared;
using Xunit;
using CharMatrix = Adfgvx::Krypto.Shared.CharMatrix;

namespace Krypto.Tests;

public class AdfgvxCipherTests
{
    // tabulka 5x5 z příkladu v komentáři třídy (v EN verzi je místo J písmeno I)
    private const string Table5 = "BTALPDHOZKQFVSNGICUXMREWY";

    // tabulka 6x6 a příklad z anglické Wikipedie, na kterou odkazuje zadání
    private const string Table6 = "NA1C3H8TB2OME5WRPD4F6G7I9J0KLQSUVXYZ";

    [Fact]
    public void EncryptsExampleFromComment()
    {
        Assert.Equal("DFX FAG", AdfgvxCipher.Encrypt("FAX", Table5, "DA", false, false));
        Assert.Equal("FAX", AdfgvxCipher.Decrypt("DFX FAG", Table5, "DA", false, false));
    }

    [Fact]
    public void EncryptsAdfgxExample()
    {
        string cipherText = AdfgvxCipher.Encrypt("attack at once", Table5, "CARGO", false, false);

        // mezery v otevřeném textu jsou značky, proto porovnáváme text bez mezer
        Assert.Equal("FAXDF ADDDG DGFFF AFAX AFAFX", AdfgvxCipher.Encrypt("attackatonce", Table5, "CARGO", false, false));
        Assert.Equal("ATTACK AT ONCE", AdfgvxCipher.Decrypt(cipherText, Table5, "CARGO", false, false));
    }

    [Fact]
    public void EncryptsAdfgvxExampleFromWikipedia()
    {
        string cipherText = AdfgvxCipher.Encrypt("ATTACKAT1200AM", Table6, "PRIVACY", true, false);

        Assert.Equal("DGDD DAGD DGAF ADDF DADV DVFA ADVX", cipherText);
        Assert.Equal("ATTACKAT1200AM", AdfgvxCipher.Decrypt(cipherText, Table6, "PRIVACY", true, false));
    }

    [Fact]
    public void KeepsSpacesAndDigitsInBothVariants()
    {
        string text = "Ahoj Pepo, sejdeme se v 5 u mostu.";
        string expected = "AHOJ PEPO SEJDEME SE V 5 U MOSTU";

        string adfgx = AdfgvxCipher.Encrypt(text, "", "KLIC", false, false);
        string adfgvx = AdfgvxCipher.Encrypt(text, "", "KLIC", true, false);

        Assert.Equal(expected.Replace('J', 'I'), AdfgvxCipher.Decrypt(adfgx, "", "KLIC", false, false));
        Assert.Equal(expected, AdfgvxCipher.Decrypt(adfgvx, "", "KLIC", true, false));
    }

    [Fact]
    public void DecryptReturnsFilteredTextForAllVariantsAndKeys()
    {
        string text = "Příliš žluťoučký kůň 0123456789 wxyz jabko";
        string[] keys = { "AB", "ZYX", "KLÍČ", "AAAA", "mississippi", "abcdefghijklmnopqrstuvwxyz" };

        foreach (string key in keys)
        {
            for (int variant = 0; variant < 3; variant++)
            {
                bool useAdfgvx = variant == 2;
                bool isCzech = variant == 0;
                string tableText = AdfgvxCipher.GenerateTableText(useAdfgvx, isCzech);
                string expected = TextFilter.DecodeMarkers(AdfgvxCipher.Filter(text, useAdfgvx, isCzech));

                string cipherText = AdfgvxCipher.Encrypt(text, tableText, key, useAdfgvx, isCzech);

                Assert.Equal(expected, AdfgvxCipher.Decrypt(cipherText, tableText, key, useAdfgvx, isCzech));
            }
        }
    }

    [Fact]
    public void SeparatesColumnsBySpaceAndUsesOnlyLabels()
    {
        string cipherText = AdfgvxCipher.Encrypt("Ahoj 5", "", "KLIC", false, true);

        Assert.Equal(4, cipherText.Split(' ').Length);
        foreach (char character in cipherText.Replace(" ", ""))
        {
            Assert.Contains(character, "ADFGX");
        }
    }

    [Fact]
    public void KeyLongerThanTextWorks()
    {
        string cipherText = AdfgvxCipher.Encrypt("A", Table5, "ABCDEFGHIJ", false, false);

        Assert.Equal("A", AdfgvxCipher.Decrypt(cipherText, Table5, "ABCDEFGHIJ", false, false));
    }

    [Fact]
    public void EmptyTextGivesEmptyResult()
    {
        Assert.Equal("", AdfgvxCipher.Encrypt("", "", "KLIC", true, false));
        Assert.Equal("", AdfgvxCipher.Decrypt("", "", "KLIC", true, false));
    }

    [Fact]
    public void RandomTableContainsEveryCharacterOnce()
    {
        string adfgx = AdfgvxCipher.GenerateTableText(false, false);
        string adfgvx = AdfgvxCipher.GenerateTableText(true, false);

        Assert.Equal(25, adfgx.Length);
        Assert.DoesNotContain('J', adfgx);
        Assert.Equal(36, adfgvx.Length);
        Assert.Equal(36, new string(adfgvx.Distinct().ToArray()).Length);
    }

    [Fact]
    public void ManualTableIsCompletedByAlphabet()
    {
        CharMatrix table = AdfgvxCipher.BuildTable("zy 9!", true, false);

        Assert.Equal('Z', table.CharAt(0, 0));
        Assert.Equal('Y', table.CharAt(0, 1));
        Assert.Equal('9', table.CharAt(0, 2));
        Assert.Equal('A', table.CharAt(0, 3));
        Assert.Equal('B', table.CharAt(0, 4));
    }

    [Fact]
    public void MissingCharactersShowWhatIsNotEnteredYet()
    {
        Assert.Equal("ABCDEFGHIJKLMNOPQRSTUVWX012345678", AdfgvxCipher.MissingCharacters("zy 9", true, false));
        Assert.Equal("CDEFGHIJKLMNOPQRSTUXYZ", AdfgvxCipher.MissingCharacters("ab w", false, true));
        Assert.Equal("", AdfgvxCipher.MissingCharacters(Table5, false, false));
    }

    [Theory]
    [InlineData("")]
    [InlineData("A")]
    [InlineData("1 !")]
    public void RejectsShortKey(string key)
    {
        Assert.Throws<ArgumentException>(() => AdfgvxCipher.Encrypt("AHOJ", "", key, false, false));
    }

    [Theory]
    [InlineData("ADFB")]
    [InlineData("ADF")]
    public void RejectsInvalidCipherText(string cipherText)
    {
        Assert.Throws<ArgumentException>(() => AdfgvxCipher.Decrypt(cipherText, "", "KLIC", false, false));
    }
}
