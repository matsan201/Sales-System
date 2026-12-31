using Avalonia.Controls;
using Avalonia.Input;

namespace SalesSystem.UI.Views;

public partial class PosView : UserControl
{
    public PosView()
    {
        InitializeComponent();

        AttachedToVisualTree += (_, _) => BarcodeBox.Focus();
        KeyDown += OnViewKeyDown;
    }

    private void OnViewKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.F1)
        {
            BarcodeBox.Focus();
            BarcodeBox.SelectAll();
            e.Handled = true;
        }
    }
}