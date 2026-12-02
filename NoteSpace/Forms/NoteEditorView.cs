using NoteSpace.Controls;
using NoteSpace.Data;
using NoteSpace.Models;
using NoteSpace.Services;

namespace NoteSpace.Forms;

/// <summary>Form editor untuk membuat dan mengedit catatan (judul, kategori, isi).</summary>
public class NoteEditorView : UserControl
{
    private readonly TextBox _titleBox = new();
    private readonly ComboBox _categoryBox = new();
    private readonly TextBox _contentBox = new();
    private readonly Label _infoLabel = new();
    private readonly AppButton _saveButton = new() { Text = "Save" };
    private readonly AppButton _cancelButton = new(secondary: true) { Text = "Cancel" };
    private readonly NoteService _service = new();
    private Note? _note;

    public event Action? CloseRequested;
    public event Action? Saved;

    public NoteEditorView()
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

        // Judul
        _titleBox.BorderStyle = BorderStyle.None;
        _titleBox.Font = Theme.Title;
        _titleBox.ForeColor = Theme.Navy;
        _titleBox.BackColor = Theme.Card;
        _titleBox.PlaceholderText = "Judul catatan";
        _titleBox.MaxLength = 150;
        _titleBox.Dock = DockStyle.Fill;

        // Garis pemisah
        var separator = new Panel
        {
            Height = 1,
            Dock = DockStyle.Fill,
            BackColor = Theme.Border,
            Margin = new Padding(0, 8, 0, 12)
        };

        // Kategori
        _categoryBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _categoryBox.Font = Theme.Body;
        _categoryBox.Width = 220;
        LoadCategories();

        var categoryRow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = false,
            BackColor = Theme.Card
        };
        categoryRow.Controls.Add(new Label
        {
            Text = "Kategori",
            Font = Theme.Body,
            ForeColor = Theme.TextMuted,
            BackColor = Theme.Card,
            AutoSize = true,
            Margin = new Padding(0, 6, 12, 0)
        });
        categoryRow.Controls.Add(_categoryBox);

        // Isi catatan
        _contentBox.Multiline = true;
        _contentBox.ScrollBars = ScrollBars.Vertical;
        _contentBox.BorderStyle = BorderStyle.None;
        _contentBox.Font = new Font("Segoe UI", 11F);
        _contentBox.ForeColor = Theme.TextDark;
        _contentBox.BackColor = Theme.Card;
        _contentBox.PlaceholderText = "Tulis catatan di sini...";
        _contentBox.Dock = DockStyle.Fill;
        _contentBox.Margin = new Padding(0, 12, 0, 12);

        // Baris bawah: info tanggal + tombol
        _infoLabel.AutoSize = true;
        _infoLabel.Font = Theme.Small;
        _infoLabel.ForeColor = Theme.TextMuted;
        _infoLabel.BackColor = Theme.Card;
        _infoLabel.Anchor = AnchorStyles.Left;

        var buttons = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = Theme.Card
        };
        buttons.Controls.Add(_saveButton);
        buttons.Controls.Add(_cancelButton);

        var bottom = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Theme.Card
        };
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bottom.Controls.Add(_infoLabel, 0, 0);
        bottom.Controls.Add(buttons, 1, 0);

        layout.Controls.Add(_titleBox, 0, 0);
        layout.Controls.Add(separator, 0, 1);
        layout.Controls.Add(categoryRow, 0, 2);
        layout.Controls.Add(_contentBox, 0, 3);
        layout.Controls.Add(bottom, 0, 4);

        card.Controls.Add(layout);
        Controls.Add(card);

        _cancelButton.Click += (_, _) => CloseRequested?.Invoke();
        _saveButton.Click += (_, _) => SaveNote();
    }

    /// <summary>Mengisi form dengan catatan yang diedit, atau mengosongkannya untuk catatan baru.</summary>
    public void LoadNote(Note? note)
    {
        _note = note;
        _titleBox.Text = note?.Title ?? string.Empty;
        _contentBox.Text = note?.Content ?? string.Empty;
        _categoryBox.SelectedValue = note?.CategoryId ?? 0;

        _infoLabel.Text = note == null
            ? "Catatan baru"
            : $"Dibuat: {note.CreatedAt:dd MMM yyyy HH:mm}   •   Diubah: {note.UpdatedAt:dd MMM yyyy HH:mm}";
    }

    private void SaveNote()
    {
        var error = _service.Validate(_titleBox.Text);
        if (error != null)
        {
            MessageBox.Show(error, "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _titleBox.Focus();
            return;
        }

        try
        {
            var note = _note ?? new Note();
            note.Title = _titleBox.Text;
            note.Content = _contentBox.Text;

            int categoryId = _categoryBox.SelectedValue is int id ? id : 0;
            note.CategoryId = categoryId == 0 ? null : categoryId;

            _service.Save(note);
            Saved?.Invoke();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Gagal menyimpan catatan:\n" + ex.Message, "NoteSpace",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadCategories()
    {
        try
        {
            var items = new List<Category> { new() { Id = 0, CategoryName = "Tanpa kategori" } };
            items.AddRange(new CategoryRepository().GetAll());

            _categoryBox.DisplayMember = nameof(Category.CategoryName);
            _categoryBox.ValueMember = nameof(Category.Id);
            _categoryBox.DataSource = items;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Gagal memuat kategori:\n" + ex.Message, "NoteSpace",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
