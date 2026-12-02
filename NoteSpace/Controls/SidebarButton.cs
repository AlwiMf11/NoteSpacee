namespace NoteSpace.Controls;

/// <summary>Tombol menu di sidebar dengan status terpilih.</summary>
public class SidebarButton : Button
{
    private static readonly Color NormalText = Color.FromArgb(203, 213, 225);
    private bool _selected;

    public string Key { get; }

    public SidebarButton(string key, string icon, string text)
    {
        Key = key;
        Text = icon + "    " + text;
        Height = 46;
        FlatStyle = FlatStyle.Flat;
        UseVisualStyleBackColor = false;
        FlatAppearance.BorderSize = 0;
        FlatAppearance.MouseDownBackColor = Theme.NavyHover;
        TextAlign = ContentAlignment.MiddleLeft;
        Padding = new Padding(24, 0, 0, 0);
        Cursor = Cursors.Hand;
        Font = new Font("Segoe UI", 10.5F);
        TabStop = false;
        Selected = false;
    }

    public bool Selected
    {
        get => _selected;
        set
        {
            _selected = value;
            BackColor = value ? Theme.Accent : Theme.Navy;
            ForeColor = value ? Color.White : NormalText;
            FlatAppearance.MouseOverBackColor = value ? Theme.Accent : Theme.NavyHover;
        }
    }
}
