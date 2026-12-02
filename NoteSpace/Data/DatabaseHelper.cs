using Microsoft.Data.Sqlite;

namespace NoteSpace.Data;

/// <summary>
/// Mengatur koneksi dan pembuatan database SQLite (notespace.db).
/// Database dibuat otomatis saat aplikasi pertama kali dijalankan.
/// </summary>
public static class DatabaseHelper
{
    private static readonly string DatabaseFolder =
        Path.Combine(AppContext.BaseDirectory, "Database");

    public static string DatabasePath => Path.Combine(DatabaseFolder, "notespace.db");

    private static string ConnectionString => new SqliteConnectionStringBuilder
    {
        DataSource = DatabasePath,
        Mode = SqliteOpenMode.ReadWriteCreate
    }.ToString();

    /// <summary>Membuat koneksi baru. Pemanggil wajib memakai "using".</summary>
    public static SqliteConnection CreateConnection()
    {
        var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var pragma = connection.CreateCommand();
        pragma.CommandText = "PRAGMA foreign_keys = ON;";
        pragma.ExecuteNonQuery();

        return connection;
    }

    /// <summary>Membuat folder, file database, tabel, dan kategori awal bila belum ada.</summary>
    public static void Initialize()
    {
        Directory.CreateDirectory(DatabaseFolder);

        using var connection = CreateConnection();

        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Categories (
                    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                    CategoryName TEXT NOT NULL UNIQUE,
                    CreatedAt    TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Notes (
                    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title      TEXT NOT NULL,
                    Content    TEXT NOT NULL DEFAULT '',
                    CategoryId INTEGER NULL,
                    IsFavorite INTEGER NOT NULL DEFAULT 0,
                    IsDeleted  INTEGER NOT NULL DEFAULT 0,
                    CreatedAt  TEXT NOT NULL,
                    UpdatedAt  TEXT NOT NULL,
                    FOREIGN KEY (CategoryId) REFERENCES Categories(Id) ON DELETE SET NULL
                );

                CREATE INDEX IF NOT EXISTS IX_Notes_CategoryId ON Notes(CategoryId);
                CREATE INDEX IF NOT EXISTS IX_Notes_IsDeleted  ON Notes(IsDeleted);";
            cmd.ExecuteNonQuery();
        }

        SeedDefaultCategories(connection);
    }

    // Kategori bawaan, hanya dibuat jika tabel Categories masih kosong.
    private static void SeedDefaultCategories(SqliteConnection connection)
    {
        using (var check = connection.CreateCommand())
        {
            check.CommandText = "SELECT COUNT(*) FROM Categories;";
            if (Convert.ToInt32(check.ExecuteScalar()) > 0) return;
        }

        string[] defaults = { "Personal", "Work", "Study", "Ideas", "Important" };
        var now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        using var transaction = connection.BeginTransaction();
        foreach (var name in defaults)
        {
            using var cmd = connection.CreateCommand();
            cmd.Transaction = transaction;
            cmd.CommandText = "INSERT INTO Categories (CategoryName, CreatedAt) VALUES (@name, @createdAt);";
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@createdAt", now);
            cmd.ExecuteNonQuery();
        }
        transaction.Commit();
    }
}
