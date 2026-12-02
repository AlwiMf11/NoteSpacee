using NoteSpace.Controls;
using NoteSpace.Models;
using NoteSpace.Services;

namespace NoteSpace.Forms;

/// <summary>Dialog kecil untuk menambah atau mengubah nama kategori.</summary>
public class CategoryDialog : Form
{
    private readonly TextBox _nameBox = new();
    private readonly CategoryService _service;
    private readonly int _excludeId;

    public string CategoryName => _nameBox.Text.Trim();

    public CategoryDialog(string title, Category? existing, CategoryService service)
    {
        _service = service;
        _excludeId = existing?.Id ?? 0;

        Text = title;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(380, 170);
        BackColor = Theme.Card;
        Font = Theme.Body;

        var label = new Label
        {
            Text = "Nama kategori",
            ForeColor = Theme.TextMuted,
            AutoSize = true,
            Location = new Point(24, 20)
        };

        _nameBox.Location = new Point(24, 46);
        _nameBox.Width = 332;
        _nameBox.MaxLength = 50;
        _nameBox.Font = new Font("Segoe UI", 11F);
        _nameBox.Text = existing?.CategoryName ?? string.Empty;

        var saveButton = new AppButton { Text = "Save", Location = new Point(236, 106) };
        var cancelButton = new AppButton(secondary: true) { Text = "Cancel", Location = new Point(106, 106) };
        cancelButton.DialogResult = DialogResult.Cancel;
        saveButton.Click += (_, _) => OnSave();

        Controls.AddRange(new Control[] { label, _nameBox, saveButton, cancelButton });
        AcceptButton = saveButton;
        CancelButton = cancelButton;
    }

    private void OnSave()
    {
        var error = _service.Validate(_nameBox.Text, _excludeId);
        if (error != null)
        {
            MessageBox.Show(error, "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _nameBox.Focus();
            return;
        }
        DialogResult = DialogResult.OK;
    }
}
