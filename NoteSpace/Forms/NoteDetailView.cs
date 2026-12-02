using NoteSpace.Controls;
using NoteSpace.Models;

namespace NoteSpace.Forms;

/// <summary>Halaman detail catatan (hanya baca) dengan tombol Edit dan Delete.</summary>
public class NoteDetailView : UserControl
{
    public event Action? BackRequested;
    public event Action<Note>? EditRequested;
    public event Action<Note>? DeleteRequested;
    public event Action<Note>? FavoriteRequested;

    public NoteDetailView(Note note)
    {
        Dock = DockStyle.Fill;
        BackColor = Theme.Background;
        Padding = new Padding(8);

        var card = new RoundedPanel { Dock = DockStyle.Fill, Padding = new Padding(28) };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = Theme.Card
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var title = new Label
        {
            Text = note.Title,
            Font = Theme.Title,
            ForeColor = Theme.Navy,
            BackColor = Theme.Card,
            AutoEllipsis = true,
            Dock = DockStyle.Fill,
            Height = 44
        };

        var category = string.IsNullOrEmpty(note.CategoryName) ? "Tanpa kategori" : note.CategoryName;
        var meta = new Label
        {
            Text = (note.IsFavorite ? "★ Favorite   •   " : string.Empty) +
                   $"{category}   •   Dibuat: {note.CreatedAt:dd MMM yyyy HH:mm}   •   Diubah: {note.UpdatedAt:dd MMM yyyy HH:mm}",
            Font = Theme.Small,
            ForeColor = Theme.TextMuted,
            BackColor = Theme.Card,
            AutoSize = true
        };

        var separator = new Panel
        {
            Height = 1,
            Dock = DockStyle.Fill,
            BackColor = Theme.Border,
            Margin = new Padding(0, 12, 0, 12)
        };

        var content = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 11F),
            ForeColor = Theme.TextDark,
            Text = note.Content,
            Dock = DockStyle.Fill,
            TabStop = false
        };
        content.BackColor = Theme.Card; // diatur setelah ReadOnly agar warna dipakai

        var editButton = new AppButton { Text = "Edit" };
        var deleteButton = new AppButton(secondary: true) { Text = "Delete", ForeColor = Color.FromArgb(220, 38, 38) };
        var favoriteButton = new AppButton(secondary: true)
        {
            Text = note.IsFavorite ? "★ Unfavorite" : "☆ Favorite",
            Width = 140
        };
        var backButton = new AppButton(secondary: true) { Text = "Back" };

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = Theme.Card
        };
        buttons.Controls.Add(editButton);
        buttons.Controls.Add(deleteButton);
        buttons.Controls.Add(favoriteButton);
        buttons.Controls.Add(backButton);

        layout.Controls.Add(title, 0, 0);
        layout.Controls.Add(meta, 0, 1);
        layout.Controls.Add(separator, 0, 2);
        layout.Controls.Add(content, 0, 3);
        layout.Controls.Add(buttons, 0, 4);

        card.Controls.Add(layout);
        Controls.Add(card);

        backButton.Click += (_, _) => BackRequested?.Invoke();
        editButton.Click += (_, _) => EditRequested?.Invoke(note);
        deleteButton.Click += (_, _) => DeleteRequested?.Invoke(note);
        favoriteButton.Click += (_, _) => FavoriteRequested?.Invoke(note);
    }
}
