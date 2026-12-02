namespace NoteSpace.Models;

public class CategoryCount
{
    public string CategoryName { get; set; } = string.Empty;
    public int NoteCount { get; set; }
}

public class DashboardSummary
{
    public int TotalNotes { get; set; }
    public int TotalCategories { get; set; }
    public List<Note> RecentNotes { get; set; } = new();
    public List<CategoryCount> CategoryCounts { get; set; } = new();
}
