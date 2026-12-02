namespace NoteSpace.Controls;

/// <summary>Tombol flat: biru (utama) atau putih berborder (secondary).</summary>
public class AppButton : Button
{
    public AppButton(bool secondary = false)
    {
        FlatStyle = FlatStyle.Flat;
        UseVisualStyleBackColor = false;
        Cursor = Cursors.Hand;
        Font = Theme.Heading;
        Size = new Size(120, 38);

        if (secondary)
        {
            BackColor = Theme.Card;
            ForeColor = Theme.TextDark;
            FlatAppearance.BorderSize = 1;
            FlatAppearance.BorderColor = Theme.Border;
            FlatAppearance.MouseOverBackColor = Theme.Background;
        }
        else
        {
            BackColor = Theme.Accent;
            ForeColor = Color.White;
            FlatAppearance.BorderSize = 0;
            FlatAppearance.MouseOverBackColor = Theme.AccentHover;
            FlatAppearance.MouseDownBackColor = Theme.AccentHover;
        }
    }
}
