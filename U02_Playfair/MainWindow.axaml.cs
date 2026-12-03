using Avalonia.Controls;
using Avalonia.Interactivity;
using Krypto.Shared;

namespace U02_Playfair;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        KeyBox.TextChanged += (_, _) => ShowTable();
        CzechButton.IsCheckedChanged += (_, _) => ShowTable();
        ShowTable();
    }

    private bool IsCzech => CzechButton.IsChecked == true;

    private void OnEncryptClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            string input = InputBox.Text ?? "";
            OutputBox.Text = PlayfairCipher.Encrypt(input, KeyBox.Text ?? "", IsCzech);
            string bigrams = PlayfairCipher.SplitIntoBigrams(PlayfairCipher.Filter(input, IsCzech));
            FilteredBox.Text = PlayfairCipher.FormatBigrams(bigrams);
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
            string input = InputBox.Text ?? "";
            OutputBox.Text = PlayfairCipher.Decrypt(input, KeyBox.Text ?? "", IsCzech);
            FilteredBox.Text = PlayfairCipher.FormatBigrams(PlayfairCipher.FilterCipherText(input));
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

    private void ShowTable()
    {
        TableGrid.Children.Clear();
        try
        {
            CharMatrix table = PlayfairCipher.BuildTable(KeyBox.Text ?? "", IsCzech);
            for (int row = 0; row < table.Size; row++)
            {
                for (int column = 0; column < table.Size; column++)
                {
                    var letter = new TextBlock { Text = table.CharAt(row, column).ToString() };
                    var cell = new Border { Child = letter };
                    cell.Classes.Add("cell");
                    TableGrid.Children.Add(cell);
                }
            }

            ShowStatus("Připraveno.", false);
        }
        catch (ArgumentException exception)
        {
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
