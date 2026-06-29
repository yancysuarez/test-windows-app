using System.Windows;
using UserManager.Data;
using UserManager.ViewModels;

namespace UserManager.Views;

public partial class LoginWindow : Window
{
    private readonly LoginViewModel _vm;
    private readonly DatabaseService _db;

    public LoginWindow()
    {
        InitializeComponent();
        _db = new DatabaseService();
        _vm = new LoginViewModel(_db);
        DataContext = _vm;
        _vm.LoginSucceeded += (_, _) =>
        {
            new MainWindow(_vm.LoggedInUser!, _db).Show();
            Close();
        };
    }

    private void OnLoginClick(object sender, RoutedEventArgs e)
        => _vm.TryLogin(PasswordBox.Password);
}
