using Avalonia.Controls;

namespace SalesSystem.UI.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        Opened += (_, _) => UsernameBox.Focus();
    }
}