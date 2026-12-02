using System.Globalization;
using NoteSpace.Models;

namespace NoteSpace.Data;

/// <summary>Akses data tabel Categories.</summary>
public class CategoryRepository
{
    public List<Category> GetAll()
    {
        using var connection = DatabaseHelper.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, CategoryName, CreatedAt FROM Categories ORDER BY CategoryName;";

        var result = new List<Category>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new Category
            {
                Id = reader.GetInt32(0),
                CategoryName = reader.GetString(1),
                CreatedAt = DateTime.ParseExact(reader.GetString(2), "yyyy-MM-dd HH:mm:ss",
                    CultureInfo.InvariantCulture)
            });
        }
        return result;
    }

    /// <summary>Semua kategori beserta jumlah catatan aktif di dalamnya.</summary>
    public List<Category> GetAllWithCounts()
    {
        using var connection = DatabaseHelper.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT c.Id, c.CategoryName, c.CreatedAt, COUNT(n.Id)
            FROM Categories c
            LEFT JOIN Notes n ON n.CategoryId = c.Id AND n.IsDeleted = 0
            GROUP BY c.Id, c.CategoryName, c.CreatedAt
            ORDER BY c.CategoryName;";

        var result = new List<Category>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new Category
            {
                Id = reader.GetInt32(0),
                CategoryName = reader.GetString(1),
                CreatedAt = DateTime.ParseExact(reader.GetString(2), "yyyy-MM-dd HH:mm:ss",
                    CultureInfo.InvariantCulture),
                NoteCount = reader.GetInt32(3)
            });
        }
        return result;
    }

    public int Add(string name)
    {
        using var connection = DatabaseHelper.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Categories (CategoryName, CreatedAt) VALUES (@name, @createdAt);
            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("@name", name);
        cmd.Parameters.AddWithValue("@createdAt",
            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Update(int id, string name)
    {
        using var connection = DatabaseHelper.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE Categories SET CategoryName = @name WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@name", name);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Menghapus kategori. Catatan di dalamnya otomatis menjadi tanpa kategori (ON DELETE SET NULL).</summary>
    public void Delete(int id)
    {
        using var connection = DatabaseHelper.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM Categories WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Cek nama kategori sudah dipakai (tidak peka huruf besar/kecil).</summary>
    public bool NameExists(string name, int excludeId = 0)
    {
        using var connection = DatabaseHelper.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Categories WHERE LOWER(CategoryName) = LOWER(@name) AND Id <> @id;";
        cmd.Parameters.AddWithValue("@name", name);
        cmd.Parameters.AddWithValue("@id", excludeId);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public int Count()
    {
        using var connection = DatabaseHelper.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Categories;";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    /// <summary>Jumlah catatan aktif per kategori (kategori kosong tetap tampil dengan 0).</summary>
    public List<CategoryCount> GetNoteCounts()
    {
        using var connection = DatabaseHelper.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT c.CategoryName, COUNT(n.Id)
            FROM Categories c
            LEFT JOIN Notes n ON n.CategoryId = c.Id AND n.IsDeleted = 0
            GROUP BY c.Id, c.CategoryName
            ORDER BY c.CategoryName;";

        var result = new List<CategoryCount>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new CategoryCount
            {
                CategoryName = reader.GetString(0),
                NoteCount = reader.GetInt32(1)
            });
        }
        return result;
    }
}
