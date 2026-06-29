using System.Collections.ObjectModel;
using UserManager.Data;
using UserManager.Models;

namespace UserManager.ViewModels;

public class UsersViewModel : ViewModelBase
{
    private readonly DatabaseService _db;
    private User? _selectedUser;

    public ObservableCollection<User> Users { get; } = new();

    public User? SelectedUser
    {
        get => _selectedUser;
        set => Set(ref _selectedUser, value);
    }

    public RelayCommand AddUserCommand { get; }
    public RelayCommand EditUserCommand { get; }
    public RelayCommand DeleteUserCommand { get; }

    public Func<string, bool>? ConfirmAction { get; set; }
    public event EventHandler<User?>? OpenUserDialog;

    public UsersViewModel(DatabaseService db)
    {
        _db = db;
        AddUserCommand = new RelayCommand(() => OpenUserDialog?.Invoke(this, null));
        EditUserCommand = new RelayCommand(
            () => OpenUserDialog?.Invoke(this, SelectedUser),
            () => SelectedUser != null);
        DeleteUserCommand = new RelayCommand(DeleteSelected,
            () => SelectedUser != null && !SelectedUser.Username.Equals("admin", StringComparison.OrdinalIgnoreCase));
        LoadUsers();
    }

    public void LoadUsers()
    {
        Users.Clear();
        foreach (var u in _db.GetAllUsers()) Users.Add(u);
    }

    private void DeleteSelected()
    {
        if (SelectedUser == null) return;
        if (ConfirmAction != null && !ConfirmAction($"Delete user '{SelectedUser.Username}'?")) return;
        _db.DeleteUser(SelectedUser.Id);
        LoadUsers();
    }

    public void SaveUser(User user, string? password, bool isNew)
    {
        if (isNew)
            _db.CreateUser(user, password!);
        else
            _db.UpdateUser(user, string.IsNullOrEmpty(password) ? null : password);
        LoadUsers();
    }
}
