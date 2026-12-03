using Avalonia.Controls;
using Avalonia.Interactivity;
using Krypto.Shared;

namespace U03_ADFGVX;

public partial class MainWindow : Window
{
    private const double AutoFilledOpacity = 0.4;

    public MainWindow()
    {
        InitializeComponent();

        MatrixBox.TextChanged += (_, _) => ShowTable();
        AdfgxCzechButton.IsCheckedChanged += OnVariantChanged;
        AdfgxEnglishButton.IsCheckedChanged += OnVariantChanged;
        AdfgvxButton.IsCheckedChanged += OnVariantChanged;
        RandomButton.IsCheckedChanged += OnModeChanged;
        ApplyMode();
    }

    private bool UseAdfgvx => AdfgvxButton.IsChecked == true;
    private bool IsCzech => AdfgxCzechButton.IsChecked == true;
    private bool IsRandomMode => RandomButton.IsChecked == true;

    private void OnEncryptClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            string input = InputBox.Text ?? "";
            OutputBox.Text = AdfgvxCipher.Encrypt(input, MatrixBox.Text ?? "", KeyBox.Text ?? "", UseAdfgvx, IsCzech);
            FilteredBox.Text = AdfgvxCipher.Filter(input, UseAdfgvx, IsCzech);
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
            OutputBox.Text = AdfgvxCipher.Decrypt(input, MatrixBox.Text ?? "", KeyBox.Text ?? "", UseAdfgvx, IsCzech);
            FilteredBox.Text = AdfgvxCipher.FilterCipherText(input);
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

    private void OnGenerateClick(object? sender, RoutedEventArgs e)
    {
        GenerateMatrix();
    }

    private void OnVariantChanged(object? sender, RoutedEventArgs e)
    {
        if (((RadioButton)sender!).IsChecked != true)
        {
            return;
        }

        // jiná varianta má jinou abecedu, náhodnou matici proto vytvoříme znovu
        if (IsRandomMode)
        {
            GenerateMatrix();
        }
        else
        {
            ShowTable();
        }
    }

    private void OnModeChanged(object? sender, RoutedEventArgs e)
    {
        ApplyMode();
    }

    private void ApplyMode()
    {
        MatrixBox.IsReadOnly = IsRandomMode;
        GenerateButton.IsEnabled = IsRandomMode;

        if (IsRandomMode)
        {
            GenerateMatrix();
        }
        else
        {
            ShowTable();
        }
    }

    private void GenerateMatrix()
    {
        MatrixBox.Text = AdfgvxCipher.GenerateTableText(UseAdfgvx, IsCzech);
    }

    private void ShowTable()
    {
        CharMatrix table = AdfgvxCipher.BuildTable(MatrixBox.Text ?? "", UseAdfgvx, IsCzech);
        string labels = AdfgvxCipher.GetLabels(UseAdfgvx);
        string missing = AdfgvxCipher.MissingCharacters(MatrixBox.Text ?? "", UseAdfgvx, IsCzech);

        // znaky za posledním zadaným se doplnily automaticky, ukážeme je světleji
        int enteredCount = table.Size * table.Size - missing.Length;

        TableGrid.Children.Clear();
        TableGrid.Columns = table.Size + 1;
        TableGrid.Rows = table.Size + 1;

        TableGrid.Children.Add(new Border());
        foreach (char label in labels)
        {
            TableGrid.Children.Add(CreateCell(label.ToString(), true, 1.0));
        }

        for (int row = 0; row < table.Size; row++)
        {
            TableGrid.Children.Add(CreateCell(labels[row].ToString(), true, 1.0));
            for (int column = 0; column < table.Size; column++)
            {
                double opacity = row * table.Size + column < enteredCount ? 1.0 : AutoFilledOpacity;
                TableGrid.Children.Add(CreateCell(table.CharAt(row, column).ToString(), false, opacity));
            }
        }

        if (missing.Length == 0)
        {
            RemainingText.Text = "Matice je úplná.";
        }
        else
        {
            RemainingText.Text = "Zbývá doplnit: " + missing + "\n(doplní se podle abecedy)";
        }
    }

    private static Border CreateCell(string text, bool isHeader, double opacity)
    {
        var cell = new Border { Child = new TextBlock { Text = text }, Opacity = opacity };
        cell.Classes.Add("cell");
        if (isHeader)
        {
            cell.Classes.Add("header");
        }

        return cell;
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
