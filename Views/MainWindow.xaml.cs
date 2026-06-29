using System.Windows;
using UserManager.Data;
using UserManager.Models;
using UserManager.ViewModels;

namespace UserManager.Views;

public partial class MainWindow : Window
{
    private readonly UsersViewModel _vm;
    private readonly DatabaseService _db;

    public MainWindow(User currentUser, DatabaseService db)
    {
        InitializeComponent();
        _db = db;
        _vm = new UsersViewModel(db);
        DataContext = _vm;
        SessionLabel.Text = $"{currentUser.FullName}  ·  {currentUser.Role}";
        _vm.ConfirmAction = msg =>
            MessageBox.Show(msg, "Confirm Delete", MessageBoxButton.YesNo,
                MessageBoxImage.Warning) == MessageBoxResult.Yes;
        _vm.OpenUserDialog += OnOpenUserDialog;
    }

    private void OnOpenUserDialog(object? sender, User? user)
    {
        var dialog = new UserDialog(user) { Owner = this };
        if (dialog.ShowDialog() != true) return;
        try
        {
            _vm.SaveUser(dialog.ResultUser!, dialog.ResultPassword, user == null);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void OnLogoutClick(object sender, RoutedEventArgs e)
    {
        new LoginWindow().Show();
        Close();
    }
}
