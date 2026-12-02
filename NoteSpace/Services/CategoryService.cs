using NoteSpace.Data;
using NoteSpace.Models;

namespace NoteSpace.Services;

/// <summary>Validasi dan operasi untuk kategori.</summary>
public class CategoryService
{
    private const int MaxNameLength = 50;
    private readonly CategoryRepository _repository = new();

    public List<Category> GetAllWithCounts() => _repository.GetAllWithCounts();

    /// <summary>Mengembalikan pesan error, atau null jika nama valid.</summary>
    public string? Validate(string name, int excludeId = 0)
    {
        name = name.Trim();
        if (name.Length == 0)
            return "Nama kategori wajib diisi.";
        if (name.Length > MaxNameLength)
            return $"Nama kategori maksimal {MaxNameLength} karakter.";
        if (_repository.NameExists(name, excludeId))
            return "Kategori dengan nama tersebut sudah ada.";
        return null;
    }

    public void Add(string name) => _repository.Add(name.Trim());

    public void Update(int id, string name) => _repository.Update(id, name.Trim());

    public void Delete(int id) => _repository.Delete(id);
}
