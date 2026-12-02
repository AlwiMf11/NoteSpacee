namespace NoteSpace.Controls;

/// <summary>Warna dan font terpusat agar tampilan konsisten di semua halaman.</summary>
public static class Theme
{
    public static readonly Color Navy = Color.FromArgb(15, 27, 61);
    public static readonly Color NavyHover = Color.FromArgb(30, 46, 92);
    public static readonly Color Accent = Color.FromArgb(37, 99, 235);
    public static readonly Color AccentHover = Color.FromArgb(29, 78, 216);
    public static readonly Color Background = Color.FromArgb(243, 244, 246);
    public static readonly Color Card = Color.White;
    public static readonly Color Border = Color.FromArgb(229, 231, 235);
    public static readonly Color TextDark = Color.FromArgb(55, 65, 81);
    public static readonly Color TextMuted = Color.FromArgb(107, 114, 128);
    public static readonly Color Chip = Color.FromArgb(219, 234, 254);
    public static readonly Color Star = Color.FromArgb(245, 158, 11);

    public static readonly Font Body = new("Segoe UI", 10F);
    public static readonly Font Small = new("Segoe UI", 9F);
    public static readonly Font Heading = new("Segoe UI", 11F, FontStyle.Bold);
    public static readonly Font Title = new("Segoe UI", 18F, FontStyle.Bold);
    public static readonly Font BigNumber = new("Segoe UI", 28F, FontStyle.Bold);
}
