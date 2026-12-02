using NoteSpace.Models;

namespace NoteSpace.Controls;

/// <summary>
/// Kartu ringkas satu catatan. Mode normal: bintang favorit bisa diklik.
/// Mode Trash: tampil tombol Restore dan Delete.
/// </summary>
public class NoteCard : RoundedPanel
{
    public Note Note { get; }

    public event Action<Note>? CardClicked;
    public event Action<Note>? FavoriteClicked;
    public event Action<Note>? RestoreClicked;
    public event Action<Note>? DeleteForeverClicked;

    public NoteCard(Note note, bool trashMode = false)
    {
        Note = note;
        Size = new Size(300, 150);
        Margin = new Padding(0, 0, 16, 16);

        var title = new Label
        {
            Text = note.Title,
            Font = Theme.Heading,
            ForeColor = Theme.Navy,
            BackColor = Theme.Card,
            AutoEllipsis = true,
            Location = new Point(16, 14),
            Size = new Size(Width - 60, 24)
        };

        var star = new Label
        {
            Text = note.IsFavorite ? "★" : (trashMode ? string.Empty : "☆"),
            Font = new Font("Segoe UI", 13F),
            ForeColor = note.IsFavorite ? Theme.Star : Color.FromArgb(203, 213, 225),
            BackColor = Theme.Card,
            AutoSize = true,
            Location = new Point(Width - 40, 10)
        };

        var snippet = new Label
        {
            Text = MakeSnippet(note.Content),
            Font = Theme.Body,
            ForeColor = Theme.TextMuted,
            BackColor = Theme.Card,
            Location = new Point(16, 46),
            Size = new Size(Width - 32, 56)
        };

        var date = new Label
        {
            Text = note.UpdatedAt.ToString("dd MMM yyyy"),
            Font = Theme.Small,
            ForeColor = Theme.TextMuted,
            BackColor = Theme.Card,
            TextAlign = ContentAlignment.MiddleRight,
            Location = new Point(Width - 116, 114),
            Size = new Size(100, 22)
        };

        Controls.AddRange(new Control[] { title, star, snippet, date });

        if (trashMode)
        {
            var restore = CreateActionLabel("↩ Restore", Theme.Accent, new Point(16, 114));
            var delete = CreateActionLabel("Delete", Color.FromArgb(220, 38, 38), new Point(100, 114));
            restore.Click += (_, _) => RestoreClicked?.Invoke(Note);
            delete.Click += (_, _) => DeleteForeverClicked?.Invoke(Note);
            Controls.Add(restore);
            Controls.Add(delete);
            return; // di Trash, klik kartu tidak membuka detail
        }

        if (!string.IsNullOrEmpty(note.CategoryName))
        {
            Controls.Add(new Label
            {
                Text = note.CategoryName,
                Font = Theme.Small,
                ForeColor = Theme.AccentHover,
                BackColor = Theme.Chip,
                AutoSize = true,
                Padding = new Padding(8, 2, 8, 2),
                Location = new Point(16, 112)
            });
        }

        // Klik bintang = ubah favorit. Klik bagian lain = buka detail.
        star.Cursor = Cursors.Hand;
        star.Click += (_, _) => FavoriteClicked?.Invoke(Note);

        Cursor = Cursors.Hand;
        Click += (_, _) => CardClicked?.Invoke(Note);
        foreach (Control child in Controls)
        {
            if (child == star) continue;
            child.Cursor = Cursors.Hand;
            child.Click += (_, _) => CardClicked?.Invoke(Note);
        }
    }

    private static Label CreateActionLabel(string text, Color color, Point location) => new()
    {
        Text = text,
        Font = new Font("Segoe UI", 9F, FontStyle.Bold),
        ForeColor = color,
        BackColor = Theme.Card,
        AutoSize = true,
        Cursor = Cursors.Hand,
        Location = location
    };

    private static string MakeSnippet(string content)
    {
        var text = content.Replace("\r", " ").Replace("\n", " ").Trim();
        return text.Length <= 100 ? text : text.Substring(0, 100) + "…";
    }
}
