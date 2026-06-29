using UserManager.Data;
using UserManager.Models;

namespace UserManager.ViewModels;

public class LoginViewModel : ViewModelBase
{
    private readonly DatabaseService _db;
    private string _username = "";
    private string _errorMessage = "";

    public string Username { get => _username; set => Set(ref _username, value); }
    public string ErrorMessage { get => _errorMessage; set => Set(ref _errorMessage, value); }

    public User? LoggedInUser { get; private set; }
    public event EventHandler? LoginSucceeded;

    public LoginViewModel(DatabaseService db) => _db = db;

    public void TryLogin(string password)
    {
        ErrorMessage = "";
        if (string.IsNullOrWhiteSpace(Username))
        {
            ErrorMessage = "Username is required.";
            return;
        }
        var user = _db.ValidateLogin(Username.Trim(), password);
        if (user == null)
        {
            ErrorMessage = "Invalid username or password.";
            return;
        }
        LoggedInUser = user;
        LoginSucceeded?.Invoke(this, EventArgs.Empty);
    }
}
