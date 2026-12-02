namespace NoteSpace.Models;

public class Note
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int? CategoryId { get; set; }
    public bool IsFavorite { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Diisi saat query JOIN dengan tabel Categories (hanya untuk tampilan)
    public string? CategoryName { get; set; }
}
