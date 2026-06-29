using System.IO;
using Microsoft.Data.Sqlite;
using UserManager.Models;

namespace UserManager.Data;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService()
    {
        var dbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "UserManager", "users.db");
        Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
        _connectionString = $"Data Source={dbPath}";
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL UNIQUE COLLATE NOCASE,
                PasswordHash TEXT NOT NULL,
                Email TEXT NOT NULL,
                FullName TEXT NOT NULL,
                Role TEXT NOT NULL DEFAULT 'User',
                CreatedAt TEXT NOT NULL
            )";
        cmd.ExecuteNonQuery();

        cmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Username = 'admin' COLLATE NOCASE";
        if ((long)cmd.ExecuteScalar()! == 0)
        {
            cmd.CommandText = @"
                INSERT INTO Users (Username, PasswordHash, Email, FullName, Role, CreatedAt)
                VALUES ('admin', @hash, 'admin@example.com', 'Administrator', 'Admin', @now)";
            cmd.Parameters.AddWithValue("@hash", BCrypt.Net.BCrypt.HashPassword("Admin123!"));
            cmd.Parameters.AddWithValue("@now", DateTime.UtcNow.ToString("o"));
            cmd.ExecuteNonQuery();
        }
    }

    public User? ValidateLogin(string username, string password)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Users WHERE Username = @u COLLATE NOCASE";
        cmd.Parameters.AddWithValue("@u", username);
        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;
        var hash = reader.GetString(reader.GetOrdinal("PasswordHash"));
        return BCrypt.Net.BCrypt.Verify(password, hash) ? MapUser(reader) : null;
    }

    public List<User> GetAllUsers()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Users ORDER BY Username COLLATE NOCASE";
        using var reader = cmd.ExecuteReader();
        var list = new List<User>();
        while (reader.Read()) list.Add(MapUser(reader));
        return list;
    }

    public void CreateUser(User user, string plainPassword)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Users (Username, PasswordHash, Email, FullName, Role, CreatedAt)
            VALUES (@u, @h, @e, @f, @r, @now)";
        cmd.Parameters.AddWithValue("@u", user.Username);
        cmd.Parameters.AddWithValue("@h", BCrypt.Net.BCrypt.HashPassword(plainPassword));
        cmd.Parameters.AddWithValue("@e", user.Email);
        cmd.Parameters.AddWithValue("@f", user.FullName);
        cmd.Parameters.AddWithValue("@r", user.Role);
        cmd.Parameters.AddWithValue("@now", DateTime.UtcNow.ToString("o"));
        try { cmd.ExecuteNonQuery(); }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        { throw new InvalidOperationException("Username already exists."); }
    }

    public void UpdateUser(User user, string? newPassword)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        if (newPassword != null)
        {
            cmd.CommandText = @"
                UPDATE Users SET Username=@u, PasswordHash=@h, Email=@e, FullName=@f, Role=@r WHERE Id=@id";
            cmd.Parameters.AddWithValue("@h", BCrypt.Net.BCrypt.HashPassword(newPassword));
        }
        else
        {
            cmd.CommandText = @"
                UPDATE Users SET Username=@u, Email=@e, FullName=@f, Role=@r WHERE Id=@id";
        }
        cmd.Parameters.AddWithValue("@u", user.Username);
        cmd.Parameters.AddWithValue("@e", user.Email);
        cmd.Parameters.AddWithValue("@f", user.FullName);
        cmd.Parameters.AddWithValue("@r", user.Role);
        cmd.Parameters.AddWithValue("@id", user.Id);
        try { cmd.ExecuteNonQuery(); }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        { throw new InvalidOperationException("Username already exists."); }
    }

    public void DeleteUser(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Users WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static User MapUser(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("Id")),
        Username = r.GetString(r.GetOrdinal("Username")),
        PasswordHash = r.GetString(r.GetOrdinal("PasswordHash")),
        Email = r.GetString(r.GetOrdinal("Email")),
        FullName = r.GetString(r.GetOrdinal("FullName")),
        Role = r.GetString(r.GetOrdinal("Role")),
        CreatedAt = DateTime.Parse(r.GetString(r.GetOrdinal("CreatedAt")))
    };
}
