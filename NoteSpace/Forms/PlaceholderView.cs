using NoteSpace.Controls;

namespace NoteSpace.Forms;

/// <summary>Halaman informasi sederhana (dipakai untuk menu Settings).</summary>
public class PlaceholderView : UserControl
{
    public PlaceholderView(string title, string message)
    {
        Dock = DockStyle.Fill;
        BackColor = Theme.Background;
        Padding = new Padding(8);

        var card = new RoundedPanel { Dock = DockStyle.Fill, Padding = new Padding(2) };
        card.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = Theme.Heading,
            ForeColor = Theme.TextMuted,
            BackColor = Theme.Card,
            Text = title + "\n\n" + message
        });
        Controls.Add(card);
    }
}
