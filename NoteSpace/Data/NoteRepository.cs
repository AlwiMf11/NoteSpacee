using System.Globalization;
using System.Text;
using NoteSpace.Models;

namespace NoteSpace.Data;

/// <summary>Akses data tabel Notes. Semua query memakai parameter (@nama).</summary>
public class NoteRepository
{
    public List<Note> GetNotes(bool deleted = false, bool favoritesOnly = false,
        string? keyword = null, int? categoryId = null, int? limit = null)
    {
        var sql = new StringBuilder(@"
            SELECT n.Id, n.Title, n.Content, n.CategoryId, n.IsFavorite, n.IsDeleted,
                   n.CreatedAt, n.UpdatedAt, c.CategoryName
            FROM Notes n
            LEFT JOIN Categories c ON c.Id = n.CategoryId
            WHERE n.IsDeleted = @deleted");

        using var connection = DatabaseHelper.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.Parameters.AddWithValue("@deleted", deleted ? 1 : 0);

        if (favoritesOnly)
            sql.Append(" AND n.IsFavorite = 1");

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            // Karakter khusus LIKE (% _ \) di-escape agar dicari sebagai teks biasa
            sql.Append(" AND (n.Title LIKE @keyword ESCAPE '\\' OR n.Content LIKE @keyword ESCAPE '\\')");
            var escaped = keyword.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
            cmd.Parameters.AddWithValue("@keyword", "%" + escaped + "%");
        }

        if (categoryId.HasValue)
        {
            sql.Append(" AND n.CategoryId = @categoryId");
            cmd.Parameters.AddWithValue("@categoryId", categoryId.Value);
        }

        sql.Append(" ORDER BY n.UpdatedAt DESC");

        if (limit.HasValue)
        {
            sql.Append(" LIMIT @limit");
            cmd.Parameters.AddWithValue("@limit", limit.Value);
        }

        cmd.CommandText = sql.ToString();

        var result = new List<Note>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new Note
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Content = reader.GetString(2),
                CategoryId = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3),
                IsFavorite = reader.GetInt32(4) == 1,
                IsDeleted = reader.GetInt32(5) == 1,
                CreatedAt = ParseDate(reader.GetString(6)),
                UpdatedAt = ParseDate(reader.GetString(7)),
                CategoryName = reader.IsDBNull(8) ? null : reader.GetString(8)
            });
        }
        return result;
    }

    /// <summary>Jumlah catatan aktif (yang tidak ada di Trash).</summary>
    public int CountActive()
    {
        using var connection = DatabaseHelper.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Notes WHERE IsDeleted = 0;";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    /// <summary>Menyimpan catatan baru dan mengembalikan Id-nya.</summary>
    public int Add(Note note)
    {
        var now = DateTime.Now.ToString(DateFormat, CultureInfo.InvariantCulture);

        using var connection = DatabaseHelper.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Notes (Title, Content, CategoryId, IsFavorite, IsDeleted, CreatedAt, UpdatedAt)
            VALUES (@title, @content, @categoryId, 0, 0, @now, @now);
            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("@title", note.Title);
        cmd.Parameters.AddWithValue("@content", note.Content);
        cmd.Parameters.AddWithValue("@categoryId", (object?)note.CategoryId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@now", now);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    /// <summary>Mengubah judul, isi, dan kategori catatan, serta memperbarui UpdatedAt.</summary>
    public void Update(Note note)
    {
        var now = DateTime.Now.ToString(DateFormat, CultureInfo.InvariantCulture);

        using var connection = DatabaseHelper.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            UPDATE Notes
            SET Title = @title, Content = @content, CategoryId = @categoryId, UpdatedAt = @now
            WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@title", note.Title);
        cmd.Parameters.AddWithValue("@content", note.Content);
        cmd.Parameters.AddWithValue("@categoryId", (object?)note.CategoryId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@now", now);
        cmd.Parameters.AddWithValue("@id", note.Id);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Menghapus catatan secara "soft delete": dipindahkan ke Trash (IsDeleted = 1).</summary>
    public void MoveToTrash(int id)
    {
        using var connection = DatabaseHelper.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE Notes SET IsDeleted = 1 WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Menandai atau menghapus status favorit catatan.</summary>
    public void SetFavorite(int id, bool isFavorite)
    {
        using var connection = DatabaseHelper.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE Notes SET IsFavorite = @favorite WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@favorite", isFavorite ? 1 : 0);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Memulihkan catatan dari Trash.</summary>
    public void Restore(int id)
    {
        using var connection = DatabaseHelper.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE Notes SET IsDeleted = 0 WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Menghapus catatan secara permanen. Hanya berlaku untuk catatan yang sudah ada di Trash.</summary>
    public void DeletePermanently(int id)
    {
        using var connection = DatabaseHelper.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM Notes WHERE Id = @id AND IsDeleted = 1;";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private const string DateFormat = "yyyy-MM-dd HH:mm:ss";

    private static DateTime ParseDate(string value) =>
        DateTime.ParseExact(value, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
}
