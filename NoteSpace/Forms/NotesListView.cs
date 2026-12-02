using NoteSpace.Controls;
using NoteSpace.Data;
using NoteSpace.Models;
using NoteSpace.Services;

namespace NoteSpace.Forms;

public enum NoteViewMode
{
    All,
    Favorites,
    Trash
}

/// <summary>Daftar catatan berbentuk kartu (All Notes, Favorites, Trash) dengan pencarian dan filter kategori.</summary>
public class NotesListView : UserControl
{
    private readonly NoteRepository _repository = new();
    private readonly NoteService _service = new();
    private readonly NoteViewMode _mode;
    private readonly FlowLayoutPanel _flow;
    private readonly Label _emptyLabel;
    private readonly ComboBox _categoryFilter = new();
    private readonly string _defaultEmptyText;
    private int? _categoryId;
    private string? _keyword;

    public event Action<Note>? NoteOpened;

    public NotesListView(NoteViewMode mode, int? initialCategoryId = null, string? initialKeyword = null)
    {
        _mode = mode;
        _categoryId = initialCategoryId;
        _keyword = initialKeyword;
        Dock = DockStyle.Fill;
        BackColor = Theme.Background;

        _defaultEmptyText = mode switch
        {
            NoteViewMode.Favorites => "Belum ada catatan favorit.",
            NoteViewMode.Trash => "Trash kosong.",
            _ => "Belum ada catatan.\nKlik \"+ New Note\" untuk membuat catatan pertama."
        };

        // Toolbar filter kategori
        var toolbar = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Theme.Background };
        toolbar.Controls.Add(new Label
        {
            Text = "Kategori",
            Font = Theme.Body,
            ForeColor = Theme.TextMuted,
            BackColor = Theme.Background,
            AutoSize = true,
            Location = new Point(8, 14)
        });
        _categoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        _categoryFilter.Font = Theme.Body;
        _categoryFilter.Width = 220;
        _categoryFilter.Location = new Point(80, 10);
        toolbar.Controls.Add(_categoryFilter);

        _flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Theme.Background,
            Padding = new Padding(8, 8, 0, 0)
        };

        _emptyLabel = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = Theme.Heading,
            ForeColor = Theme.TextMuted,
            BackColor = Theme.Background,
            Visible = false
        };

        // Urutan: Fill dulu, Top terakhir (agar docking benar)
        Controls.Add(_flow);
        Controls.Add(_emptyLabel);
        Controls.Add(toolbar);

        LoadCategoryFilter();
        Reload();
    }

    /// <summary>Dipanggil saat kotak search di header berubah (hasil tampil langsung).</summary>
    public void SetKeyword(string? keyword)
    {
        _keyword = keyword;
        Reload();
    }

    private void LoadCategoryFilter()
    {
        try
        {
            var items = new List<Category> { new() { Id = 0, CategoryName = "Semua kategori" } };
            items.AddRange(new CategoryRepository().GetAll());

            _categoryFilter.DisplayMember = nameof(Category.CategoryName);
            _categoryFilter.ValueMember = nameof(Category.Id);
            _categoryFilter.DataSource = items;
            _categoryFilter.SelectedValue = _categoryId ?? 0;

            // Handler dipasang setelah data terisi agar tidak terpicu saat inisialisasi
            _categoryFilter.SelectedIndexChanged += (_, _) =>
            {
                _categoryId = _categoryFilter.SelectedValue is int id && id != 0 ? id : null;
                Reload();
            };
        }
        catch (Exception ex)
        {
            ShowError("Gagal memuat kategori", ex);
        }
    }

    /// <summary>Memuat ulang daftar dari database sesuai mode, pencarian, dan filter yang aktif.</summary>
    public void Reload()
    {
        try
        {
            var notes = _repository.GetNotes(
                deleted: _mode == NoteViewMode.Trash,
                favoritesOnly: _mode == NoteViewMode.Favorites,
                keyword: _keyword,
                categoryId: _categoryId);

            bool trash = _mode == NoteViewMode.Trash;

            _flow.SuspendLayout();
            while (_flow.Controls.Count > 0)
            {
                var old = _flow.Controls[0];
                _flow.Controls.RemoveAt(0);
                old.Dispose();
            }

            foreach (var note in notes)
            {
                var card = new NoteCard(note, trash);
                if (trash)
                {
                    card.RestoreClicked += OnRestore;
                    card.DeleteForeverClicked += OnDeleteForever;
                }
                else
                {
                    card.CardClicked += n => NoteOpened?.Invoke(n);
                    card.FavoriteClicked += OnFavoriteClicked;
                }
                _flow.Controls.Add(card);
            }
            _flow.ResumeLayout();

            bool filtered = _categoryId.HasValue || !string.IsNullOrWhiteSpace(_keyword);
            _emptyLabel.Text = filtered ? "Tidak ada catatan yang cocok dengan pencarian atau filter." : _defaultEmptyText;
            _emptyLabel.Visible = notes.Count == 0;
            _flow.Visible = notes.Count > 0;
        }
        catch (Exception ex)
        {
            ShowError("Gagal memuat catatan", ex);
        }
    }

    private void OnFavoriteClicked(Note note)
    {
        try
        {
            _service.SetFavorite(note.Id, !note.IsFavorite);
            BeginInvoke(new Action(Reload));
        }
        catch (Exception ex)
        {
            ShowError("Gagal mengubah favorit", ex);
        }
    }

    private void OnRestore(Note note)
    {
        try
        {
            _service.Restore(note.Id);
            BeginInvoke(new Action(Reload));
        }
        catch (Exception ex)
        {
            ShowError("Gagal memulihkan catatan", ex);
        }
    }

    private void OnDeleteForever(Note note)
    {
        var answer = MessageBox.Show(
            $"Hapus permanen catatan \"{note.Title}\"?\nTindakan ini tidak bisa dibatalkan.",
            "Hapus Permanen", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (answer != DialogResult.Yes) return;

        try
        {
            _service.DeletePermanently(note.Id);
            BeginInvoke(new Action(Reload));
        }
        catch (Exception ex)
        {
            ShowError("Gagal menghapus catatan", ex);
        }
    }

    private static void ShowError(string title, Exception ex) =>
        MessageBox.Show(title + ":\n" + ex.Message, "NoteSpace", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
