using Avalonia.Controls;
using Avalonia.Interactivity;
using Krypto.Shared;

namespace U01_Affine;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        PlainAlphabetText.Text = Alphabet.Letters;
        KeyABox.TextChanged += (_, _) => ShowCipherAlphabet();
        KeyBBox.TextChanged += (_, _) => ShowCipherAlphabet();
        ShowCipherAlphabet();
    }

    private void OnEncryptClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            (int a, int b) = ReadKey();
            string input = InputBox.Text ?? "";
            OutputBox.Text = AffineCipher.Encrypt(input, a, b);
            FilteredBox.Text = AffineCipher.Filter(input);
            ShowStatus("Zašifrováno.", false);
        }
        catch (ArgumentException exception)
        {
            ShowError(exception.Message);
        }
    }

    private void OnDecryptClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            (int a, int b) = ReadKey();
            string input = InputBox.Text ?? "";
            OutputBox.Text = AffineCipher.Decrypt(input, a, b);
            FilteredBox.Text = AffineCipher.FilterCipherText(input);
            ShowStatus("Dešifrováno.", false);
        }
        catch (ArgumentException exception)
        {
            ShowError(exception.Message);
        }
    }

    private void OnClearClick(object? sender, RoutedEventArgs e)
    {
        InputBox.Text = "";
        FilteredBox.Text = "";
        OutputBox.Text = "";
        ShowStatus("Připraveno.", false);
    }

    private (int, int) ReadKey()
    {
        if (!int.TryParse(KeyABox.Text, out int a) || !int.TryParse(KeyBBox.Text, out int b))
        {
            throw new ArgumentException("Klíče a, b musí být celá čísla.");
        }

        return (a, b);
    }

    private void ShowCipherAlphabet()
    {
        try
        {
            (int a, int b) = ReadKey();
            CipherAlphabetText.Text = AffineCipher.BuildCipherAlphabet(a, b);
            ShowStatus("Připraveno.", false);
        }
        catch (ArgumentException exception)
        {
            CipherAlphabetText.Text = "–";
            ShowStatus(exception.Message, true);
        }
    }

    private void ShowError(string message)
    {
        OutputBox.Text = "";
        FilteredBox.Text = "";
        ShowStatus(message, true);
    }

    private void ShowStatus(string message, bool isError)
    {
        StatusText.Text = message;
        StatusText.Classes.Set("error", isError);
    }
}
