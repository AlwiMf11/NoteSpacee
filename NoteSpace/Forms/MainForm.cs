using NoteSpace.Controls;
using NoteSpace.Models;
using NoteSpace.Services;

namespace NoteSpace.Forms;

/// <summary>Jendela utama: sidebar kiri, header atas, dan area konten yang berganti halaman.</summary>
public class MainForm : Form
{
    private const int SidebarWidth = 230;

    private readonly Panel _sidebar = new();
    private readonly Panel _header = new();
    private readonly Panel _content = new();
    private readonly Label _pageTitle = new();
    private readonly TextBox _searchBox = new();
    private readonly List<SidebarButton> _menuButtons = new();
    private readonly NoteService _noteService = new();

    public MainForm()
    {
        Text = "NoteSpace – Personal Notes Manager";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1180, 720);
        MinimumSize = new Size(1000, 640);
        Font = Theme.Body;
        BackColor = Theme.Background;

        BuildSidebar();
        BuildHeader();

        _content.Dock = DockStyle.Fill;
        _content.Padding = new Padding(16);
        _content.BackColor = Theme.Background;

        // Urutan penambahan penting untuk docking: Fill dulu, lalu Top, lalu Left.
        Controls.Add(_content);
        Controls.Add(_header);
        Controls.Add(_sidebar);

        Navigate("dashboard");
    }

    private void BuildSidebar()
    {
        _sidebar.Dock = DockStyle.Left;
        _sidebar.Width = SidebarWidth;
        _sidebar.BackColor = Theme.Navy;

        _sidebar.Controls.Add(new Label
        {
            Text = "NoteSpace",
            Font = new Font("Segoe UI", 17F, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Theme.Navy,
            AutoSize = true,
            Location = new Point(22, 22)
        });
        _sidebar.Controls.Add(new Label
        {
            Text = "Personal Notes Manager",
            Font = Theme.Small,
            ForeColor = Color.FromArgb(148, 163, 184),
            BackColor = Theme.Navy,
            AutoSize = true,
            Location = new Point(25, 56)
        });

        var items = new (string Key, string Icon, string Text)[]
        {
            ("dashboard", "⌂", "Dashboard"),
            ("all", "≡", "All Notes"),
            ("favorites", "★", "Favorites"),
            ("categories", "▤", "Categories"),
            ("trash", "✕", "Trash"),
            ("settings", "⚙", "Settings")
        };

        int y = 104;
        foreach (var item in items)
        {
            var button = new SidebarButton(item.Key, item.Icon, item.Text)
            {
                Location = new Point(0, y),
                Width = SidebarWidth,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            button.Click += (_, _) => Navigate(item.Key);
            _menuButtons.Add(button);
            _sidebar.Controls.Add(button);
            y += 48;
        }
    }

    private void BuildHeader()
    {
        _header.Dock = DockStyle.Top;
        _header.Height = 72;
        _header.BackColor = Theme.Card;
        _header.Paint += (_, e) =>
        {
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawLine(pen, 0, _header.Height - 1, _header.Width, _header.Height - 1);
        };

        _pageTitle.Font = Theme.Title;
        _pageTitle.ForeColor = Theme.Navy;
        _pageTitle.BackColor = Theme.Card;
        _pageTitle.AutoSize = true;
        _pageTitle.Location = new Point(28, 20);

        int headerWidth = ClientSize.Width - SidebarWidth;

        var newButton = new AppButton { Text = "+ New Note", Width = 130, Height = 40 };
        newButton.Location = new Point(headerWidth - newButton.Width - 28, 16);
        newButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        newButton.Click += (_, _) => OpenEditor(null);

        var searchPanel = new RoundedPanel
        {
            Width = 300,
            Height = 40,
            Radius = 10,
            BackColor = Theme.Background,
            BorderColor = Theme.Background,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        searchPanel.Location = new Point(newButton.Left - 16 - searchPanel.Width, 16);

        _searchBox.BorderStyle = BorderStyle.None;
        _searchBox.BackColor = Theme.Background;
        _searchBox.Font = new Font("Segoe UI", 10.5F);
        _searchBox.PlaceholderText = "Search notes...";
        _searchBox.Location = new Point(14, 10);
        _searchBox.Width = searchPanel.Width - 28;
        _searchBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        searchPanel.Controls.Add(_searchBox);
        _searchBox.TextChanged += (_, _) => OnSearchChanged();

        _header.Controls.Add(_pageTitle);
        _header.Controls.Add(searchPanel);
        _header.Controls.Add(newButton);
    }

    /// <summary>Berpindah halaman berdasarkan menu sidebar.</summary>
    private void Navigate(string key)
    {
        foreach (var button in _menuButtons)
            button.Selected = button.Key == key;

        Control view;
        switch (key)
        {
            case "dashboard":
                _pageTitle.Text = "Dashboard";
                view = new DashboardView();
                break;
            case "all":
                _pageTitle.Text = "All Notes";
                view = CreateNotesView(NoteViewMode.All);
                break;
            case "favorites":
                _pageTitle.Text = "Favorites";
                view = CreateNotesView(NoteViewMode.Favorites);
                break;
            case "trash":
                _pageTitle.Text = "Trash";
                view = CreateNotesView(NoteViewMode.Trash);
                break;
            case "categories":
                _pageTitle.Text = "Categories";
                var categoriesView = new CategoriesView();
                categoriesView.ViewNotesRequested += ShowNotesInCategory;
                view = categoriesView;
                break;
            default:
                _pageTitle.Text = "Settings";
                view = new PlaceholderView("Settings",
                    "Lokasi database:\n" + NoteSpace.Data.DatabaseHelper.DatabasePath + "\n\nNoteSpace v1.0");
                break;
        }

        ShowView(view);
    }

    private NotesListView CreateNotesView(NoteViewMode mode, int? categoryId = null)
    {
        var view = new NotesListView(mode, categoryId, _searchBox.Text);
        view.NoteOpened += OpenDetail;
        return view;
    }

    /// <summary>Membuka All Notes dengan filter kategori yang sudah terpilih.</summary>
    private void ShowNotesInCategory(Category category)
    {
        foreach (var button in _menuButtons)
            button.Selected = button.Key == "all";

        _pageTitle.Text = "All Notes";
        ShowView(CreateNotesView(NoteViewMode.All, category.Id));
    }

    private void OpenDetail(Note note)
    {
        foreach (var button in _menuButtons)
            button.Selected = button.Key == "all";

        _pageTitle.Text = "Note Detail";

        var detail = new NoteDetailView(note);
        detail.BackRequested += () => Navigate("all");
        detail.EditRequested += OpenEditor;
        detail.DeleteRequested += DeleteNote;
        detail.FavoriteRequested += ToggleFavorite;
        ShowView(detail);
    }

    /// <summary>Pencarian langsung: hasil tampil saat mengetik di kotak search.</summary>
    private void OnSearchChanged()
    {
        // Jangan berpindah halaman saat sedang menulis di editor (agar tulisan tidak hilang).
        if (_content.Controls.Count > 0 && _content.Controls[0] is NoteEditorView)
            return;

        if (_content.Controls.Count > 0 && _content.Controls[0] is NotesListView list)
            list.SetKeyword(_searchBox.Text);
        else if (!string.IsNullOrWhiteSpace(_searchBox.Text))
            Navigate("all");
    }

    private void ToggleFavorite(Note note)
    {
        try
        {
            _noteService.SetFavorite(note.Id, !note.IsFavorite);
            note.IsFavorite = !note.IsFavorite;
            OpenDetail(note);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Gagal mengubah favorit:\n" + ex.Message, "NoteSpace",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteNote(Note note)
    {
        var answer = MessageBox.Show(
            $"Pindahkan catatan \"{note.Title}\" ke Trash?",
            "Hapus Catatan", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        try
        {
            _noteService.MoveToTrash(note.Id);
            Navigate("all");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Gagal menghapus catatan:\n" + ex.Message, "NoteSpace",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OpenEditor(Note? note)
    {
        foreach (var button in _menuButtons)
            button.Selected = button.Key == "all";

        _pageTitle.Text = note == null ? "New Note" : "Edit Note";

        var editor = new NoteEditorView();
        editor.LoadNote(note);
        editor.Saved += () => Navigate("all");
        editor.CloseRequested += () =>
        {
            if (note == null) Navigate("all");
            else OpenDetail(note);
        };
        ShowView(editor);
    }

    private void ShowView(Control view)
    {
        while (_content.Controls.Count > 0)
        {
            var old = _content.Controls[0];
            _content.Controls.RemoveAt(0);
            old.Dispose();
        }

        view.Dock = DockStyle.Fill;
        _content.Controls.Add(view);
    }
}
