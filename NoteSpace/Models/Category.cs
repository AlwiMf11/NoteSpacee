namespace NoteSpace.Models;

public class Category
{
    public int Id { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    // Jumlah catatan aktif, diisi oleh GetAllWithCounts() (hanya untuk tampilan)
    public int NoteCount { get; set; }

    public override string ToString() => CategoryName;
}
