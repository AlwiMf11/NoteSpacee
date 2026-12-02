using NoteSpace.Controls;
using NoteSpace.Models;
using NoteSpace.Services;

namespace NoteSpace.Forms;

/// <summary>Halaman kelola kategori: tambah, ubah, hapus, dan lihat catatan per kategori.</summary>
public class CategoriesView : UserControl
{
    private readonly CategoryService _service = new();
    private readonly ListView _list;
    private readonly AppButton _addButton = new() { Text = "+ Add" };
    private readonly AppButton _editButton = new(secondary: true) { Text = "Edit" };
    private readonly AppButton _deleteButton = new(secondary: true) { Text = "Delete", ForeColor = Color.FromArgb(220, 38, 38) };
    private readonly AppButton _viewButton = new(secondary: true) { Text = "View Notes", Width = 130 };

    public event Action<Category>? ViewNotesRequested;

    public CategoriesView()
    {
        Dock = DockStyle.Fill;
        BackColor = Theme.Background;
        Padding = new Padding(8);

        var card = new RoundedPanel { Dock = DockStyle.Fill, Padding = new Padding(20) };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Theme.Card
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = false,
            BackColor = Theme.Card
        };
        foreach (var button in new[] { _addButton, _editButton, _deleteButton, _viewButton })
        {
            button.Margin = new Padding(0, 0, 10, 14);
            toolbar.Controls.Add(button);
        }

        _list = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            MultiSelect = false,
            HideSelection = false,
            HeaderStyle = ColumnHeaderStyle.Nonclickable,
            BorderStyle = BorderStyle.None,
            Font = Theme.Body,
            ForeColor = Theme.TextDark,
            BackColor = Theme.Card
        };
        _list.Columns.Add("Category", 100);
        _list.Columns.Add("Notes", 100);
        _list.Columns.Add("Created", 100);
        _list.Resize += (_, _) =>
        {
            int w = _list.ClientSize.Width - 4;
            _list.Columns[0].Width = w * 50 / 100;
            _list.Columns[1].Width = w * 20 / 100;
            _list.Columns[2].Width = w * 30 / 100;
        };

        layout.Controls.Add(toolbar, 0, 0);
        layout.Controls.Add(_list, 0, 1);
        card.Controls.Add(layout);
        Controls.Add(card);

        _addButton.Click += (_, _) => AddCategory();
        _editButton.Click += (_, _) => EditCategory();
        _deleteButton.Click += (_, _) => DeleteCategory();
        _viewButton.Click += (_, _) => ViewNotes();
        _list.DoubleClick += (_, _) => EditCategory();
        _list.SelectedIndexChanged += (_, _) => UpdateButtons();

        LoadCategories();
    }

    private Category? Selected =>
        _list.SelectedItems.Count == 1 ? _list.SelectedItems[0].Tag as Category : null;

    private void UpdateButtons()
    {
        bool hasSelection = Selected != null;
        _editButton.Enabled = hasSelection;
        _deleteButton.Enabled = hasSelection;
        _viewButton.Enabled = hasSelection;
    }

    private void LoadCategories()
    {
        try
        {
            _list.Items.Clear();
            foreach (var category in _service.GetAllWithCounts())
            {
                var item = new ListViewItem(category.CategoryName) { Tag = category };
                item.SubItems.Add(category.NoteCount.ToString());
                item.SubItems.Add(category.CreatedAt.ToString("dd MMM yyyy"));
                _list.Items.Add(item);
            }
        }
        catch (Exception ex)
        {
            ShowError("Gagal memuat kategori", ex);
        }
        UpdateButtons();
    }

    private void AddCategory()
    {
        using var dialog = new CategoryDialog("Add Category", null, _service);
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;

        try
        {
            _service.Add(dialog.CategoryName);
            LoadCategories();
        }
        catch (Exception ex)
        {
            ShowError("Gagal menambah kategori", ex);
        }
    }

    private void EditCategory()
    {
        var category = Selected;
        if (category == null) return;

        using var dialog = new CategoryDialog("Edit Category", category, _service);
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;

        try
        {
            _service.Update(category.Id, dialog.CategoryName);
            LoadCategories();
        }
        catch (Exception ex)
        {
            ShowError("Gagal mengubah kategori", ex);
        }
    }

    private void DeleteCategory()
    {
        var category = Selected;
        if (category == null) return;

        var message = $"Hapus kategori \"{category.CategoryName}\"?";
        if (category.NoteCount > 0)
            message += $"\n\n{category.NoteCount} catatan di dalamnya akan menjadi tanpa kategori.";

        var answer = MessageBox.Show(message, "Hapus Kategori",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        try
        {
            _service.Delete(category.Id);
            LoadCategories();
        }
        catch (Exception ex)
        {
            ShowError("Gagal menghapus kategori", ex);
        }
    }

    private void ViewNotes()
    {
        var category = Selected;
        if (category != null)
            ViewNotesRequested?.Invoke(category);
    }

    private static void ShowError(string title, Exception ex) =>
        MessageBox.Show(title + ":\n" + ex.Message, "NoteSpace", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
