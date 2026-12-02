using NoteSpace.Data;
using NoteSpace.Models;

namespace NoteSpace.Services;

/// <summary>Validasi input dan aturan sederhana untuk catatan.</summary>
public class NoteService
{
    private const int MaxTitleLength = 150;
    private readonly NoteRepository _repository = new();

    /// <summary>Mengembalikan pesan error, atau null jika input valid.</summary>
    public string? Validate(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return "Judul catatan wajib diisi.";
        if (title.Trim().Length > MaxTitleLength)
            return $"Judul maksimal {MaxTitleLength} karakter.";
        return null;
    }

    /// <summary>Menyimpan catatan baru (Id = 0) atau memperbarui catatan yang sudah ada.</summary>
    public void Save(Note note)
    {
        note.Title = note.Title.Trim();

        if (note.Id == 0)
            note.Id = _repository.Add(note);
        else
            _repository.Update(note);
    }

    public void MoveToTrash(int id) => _repository.MoveToTrash(id);

    public void SetFavorite(int id, bool isFavorite) => _repository.SetFavorite(id, isFavorite);

    public void Restore(int id) => _repository.Restore(id);

    public void DeletePermanently(int id) => _repository.DeletePermanently(id);
}
