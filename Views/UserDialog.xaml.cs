using System.Windows;
using System.Windows.Controls;
using UserManager.Models;

namespace UserManager.Views;

public partial class UserDialog : Window
{
    private readonly User? _editing;

    public User? ResultUser { get; private set; }
    public string? ResultPassword { get; private set; }

    public UserDialog(User? user)
    {
        InitializeComponent();
        _editing = user;
        Title = user == null ? "Add User" : "Edit User";
        TitleLabel.Text = user == null ? "Add User" : "Edit User";
        PasswordLabel.Text = user == null ? "Password" : "New Password (leave blank to keep)";

        if (user != null)
        {
            FullNameBox.Text  = user.FullName;
            UsernameBox.Text  = user.Username;
            EmailBox.Text     = user.Email;
            RoleBox.SelectedIndex = user.Role == "Admin" ? 1 : 0;
        }
        else
        {
            RoleBox.SelectedIndex = 0;
        }
    }

    private void OnSaveClick(object sender, RoutedEventArgs e)
    {
        ErrorLabel.Visibility = Visibility.Collapsed;

        var fullName = FullNameBox.Text.Trim();
        var username = UsernameBox.Text.Trim();
        var email    = EmailBox.Text.Trim();
        var password = PasswordBox.Password;
        var role     = ((ComboBoxItem)RoleBox.SelectedItem).Content.ToString()!;

        if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email))
        {
            ShowError("Full name, username, and email are required.");
            return;
        }
        if (_editing == null && string.IsNullOrEmpty(password))
        {
            ShowError("Password is required for new users.");
            return;
        }

        ResultUser = new User
        {
            Id       = _editing?.Id ?? 0,
            Username = username,
            Email    = email,
            FullName = fullName,
            Role     = role
        };
        ResultPassword = string.IsNullOrEmpty(password) ? null : password;
        DialogResult = true;
    }

    private void ShowError(string msg)
    {
        ErrorLabel.Text = msg;
        ErrorLabel.Visibility = Visibility.Visible;
    }
}
