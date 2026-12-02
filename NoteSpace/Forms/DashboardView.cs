using NoteSpace.Controls;
using NoteSpace.Services;

namespace NoteSpace.Forms;

public class DashboardView : UserControl
{
    private readonly DashboardService _service = new();
    private readonly Label _totalValue = new();
    private readonly Label _categoryValue = new();
    private readonly ListView _recentList;
    private readonly ListView _categoryList;

    public DashboardView()
    {
        Dock = DockStyle.Fill;
        BackColor = Theme.Background;

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 120));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // Baris atas: kartu statistik
        var stats = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        stats.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        stats.Controls.Add(CreateStatCard("Total Notes", _totalValue), 0, 0);
        stats.Controls.Add(CreateStatCard("Categories", _categoryValue), 1, 0);

        // Baris bawah: catatan terbaru + ringkasan kategori
        _recentList = CreateList(("Title", 55), ("Category", 25), ("Updated", 20));
        _categoryList = CreateList(("Category", 70), ("Notes", 30));

        var bottom = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        bottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        bottom.Controls.Add(CreateListCard("Recent Notes", _recentList), 0, 0);
        bottom.Controls.Add(CreateListCard("Notes by Category", _categoryList), 1, 0);

        root.Controls.Add(stats, 0, 0);
        root.Controls.Add(bottom, 0, 1);
        Controls.Add(root);

        LoadData();
    }

    private void LoadData()
    {
        try
        {
            var summary = _service.GetSummary();
            _totalValue.Text = summary.TotalNotes.ToString();
            _categoryValue.Text = summary.TotalCategories.ToString();

            _recentList.Items.Clear();
            if (summary.RecentNotes.Count == 0)
            {
                _recentList.Items.Add(new ListViewItem("Belum ada catatan") { ForeColor = Theme.TextMuted });
            }
            foreach (var note in summary.RecentNotes)
            {
                var item = new ListViewItem(note.Title);
                item.SubItems.Add(note.CategoryName ?? "-");
                item.SubItems.Add(note.UpdatedAt.ToString("dd MMM yyyy"));
                _recentList.Items.Add(item);
            }

            _categoryList.Items.Clear();
            foreach (var cc in summary.CategoryCounts)
            {
                var item = new ListViewItem(cc.CategoryName);
                item.SubItems.Add(cc.NoteCount.ToString());
                _categoryList.Items.Add(item);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Gagal memuat dashboard:\n" + ex.Message, "NoteSpace",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static RoundedPanel CreateStatCard(string caption, Label valueLabel)
    {
        var card = new RoundedPanel { Dock = DockStyle.Fill, Margin = new Padding(8) };

        var captionLabel = new Label
        {
            Text = caption,
            Font = Theme.Body,
            ForeColor = Theme.TextMuted,
            BackColor = Theme.Card,
            AutoSize = true,
            Location = new Point(22, 18)
        };

        valueLabel.Text = "0";
        valueLabel.Font = Theme.BigNumber;
        valueLabel.ForeColor = Theme.Navy;
        valueLabel.BackColor = Theme.Card;
        valueLabel.AutoSize = true;
        valueLabel.Location = new Point(20, 42);

        card.Controls.Add(captionLabel);
        card.Controls.Add(valueLabel);
        return card;
    }

    private static RoundedPanel CreateListCard(string title, ListView list)
    {
        var card = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8),
            Padding = new Padding(16, 52, 16, 16)
        };
        card.Controls.Add(list);
        card.Controls.Add(new Label
        {
            Text = title,
            Font = Theme.Heading,
            ForeColor = Theme.Navy,
            BackColor = Theme.Card,
            AutoSize = true,
            Location = new Point(20, 16)
        });
        return card;
    }

    private static ListView CreateList(params (string Name, int Percent)[] columns)
    {
        var list = new ListView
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

        foreach (var column in columns)
            list.Columns.Add(column.Name, 100);

        list.Resize += (_, _) =>
        {
            for (int i = 0; i < columns.Length; i++)
                list.Columns[i].Width = (list.ClientSize.Width - 4) * columns[i].Percent / 100;
        };
        return list;
    }
}
