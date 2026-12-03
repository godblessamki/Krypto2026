extern alias Playfair;
extern alias Adfgvx;

using Adfgvx::U03_ADFGVX;
using Krypto.Shared;
using Playfair::U02_Playfair;
using U01_Affine;
using Xunit;

namespace Krypto.Tests;

// Ověřuje, že U01, U02 a U03 filtrují text i tvoří tabulky stejně.
public class CrossTaskConsistencyTests
{
    private static readonly string[] Texts =
    {
        "Ahoj Pepo, sejdeme se v 5 u mostu.",
        "Příliš žluťoučký kůň úpěl ďábelské ódy 0123456789",
        "wow jabko JAVA",
        "  \t\n tabulátory\r\nřádky",
        "XX QQ X",
        "!!!",
        ""
    };

    private static readonly string[] TextsWithoutDigits =
    {
        "Ahoj Pepo, sejdeme se u mostu.",
        "Příliš žluťoučký kůň úpěl ďábelské ódy",
        "  \t\n tabulátory\r\nřádky",
        "XX QQ X",
        "!!!",
        ""
    };

    private static readonly string[] Keys =
    {
        "MONARCHY", "playfair example", "Šašek 123!", "wow jabko", "zzzz", "A"
    };

    [Fact]
    public void PlayfairAndAdfgxFilterPlainTextTheSame()
    {
        foreach (string text in Texts)
        {
            Assert.Equal(PlayfairCipher.Filter(text, true), AdfgvxCipher.Filter(text, false, true));
            Assert.Equal(PlayfairCipher.Filter(text, false), AdfgvxCipher.Filter(text, false, false));
        }
    }

    [Fact]
    public void AffineFiltersTheSameAsPlayfairBeforeLetterIsMerged()
    {
        foreach (string text in Texts)
        {
            Assert.Equal(AffineCipher.Filter(text).Replace('W', 'V'), PlayfairCipher.Filter(text, true));
            Assert.Equal(AffineCipher.Filter(text).Replace('J', 'I'), PlayfairCipher.Filter(text, false));
        }
    }

    [Fact]
    public void AffineAndAdfgvxFilterTheSameWhenThereAreNoDigits()
    {
        foreach (string text in TextsWithoutDigits)
        {
            Assert.Equal(AffineCipher.Filter(text), AdfgvxCipher.Filter(text, true, true));
        }
    }

    [Fact]
    public void AllThreeFilterCipherTextTheSame()
    {
        string[] cipherTexts = { "abc DEF-12 ghi\n", "ADFGX ADFGX", "", "čř!?" };

        foreach (string cipherText in cipherTexts)
        {
            Assert.Equal(AffineCipher.FilterCipherText(cipherText), PlayfairCipher.FilterCipherText(cipherText));
            Assert.Equal(AffineCipher.FilterCipherText(cipherText), AdfgvxCipher.FilterCipherText(cipherText));
        }
    }

    [Fact]
    public void PlayfairAndAdfgxBuildTheSameTable()
    {
        foreach (string key in Keys)
        {
            foreach (bool isCzech in new[] { true, false })
            {
                var playfairTable = PlayfairCipher.BuildTable(key, isCzech);
                var adfgxTable = AdfgvxCipher.BuildTable(key, false, isCzech);

                for (int row = 0; row < 5; row++)
                {
                    for (int column = 0; column < 5; column++)
                    {
                        char letter = playfairTable.CharAt(row, column);

                        Assert.Equal(letter, adfgxTable.CharAt(row, column));
                        Assert.Equal(row, adfgxTable.RowOf(letter));
                        Assert.Equal(column, adfgxTable.ColumnOf(letter));
                        Assert.Equal(row, playfairTable.RowOf(letter));
                        Assert.Equal(column, playfairTable.ColumnOf(letter));
                    }
                }
            }
        }
    }

    [Fact]
    public void SharedFilterHandlesMissingLetter()
    {
        Assert.Equal('W', TextFilter.GetMissingLetter(true));
        Assert.Equal('J', TextFilter.GetMissingLetter(false));
        Assert.Equal("VIV JI", TextFilter.ReplaceMissingLetter("WIW JI", true));
        Assert.Equal("WII II", TextFilter.ReplaceMissingLetter("WIJ JI", false));
    }
}
