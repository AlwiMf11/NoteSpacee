using NoteSpace.Data;
using NoteSpace.Models;

namespace NoteSpace.Services;

public class DashboardService
{
    private readonly NoteRepository _notes = new();
    private readonly CategoryRepository _categories = new();

    public DashboardSummary GetSummary() => new()
    {
        TotalNotes = _notes.CountActive(),
        TotalCategories = _categories.Count(),
        RecentNotes = _notes.GetNotes(limit: 5),
        CategoryCounts = _categories.GetNoteCounts()
    };
}
