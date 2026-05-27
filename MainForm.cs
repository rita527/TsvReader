using System.Drawing.Drawing2D;

namespace TsvReader;

public class MainForm : Form
{
    private DataCollection? _data;
    private DataCollection? _displayData;

    // UI
    private DataGridView _grid       = null!;
    private Label        _lblTitle   = null!;
    private Label        _lblInfo    = null!;
    private Label        _lblStatus  = null!;
    private TextBox      _txtSearch  = null!;
    private Button       _btnOpen    = null!;
    private Button       _btnSearch  = null!;
    private Button       _btnReset   = null!;
    private Button       _btnSortAsc = null!;
    private Button       _btnSortDesc= null!;
    private Button       _btnSample  = null!;
    private ComboBox     _cmbSortCol = null!;
    private CheckBox     _chkHeader  = null!;
    private RichTextBox  _rtbSummary = null!;

    public MainForm()
    {
        Text          = "TSV 資料檔讀取程式";
        ClientSize    = new Size(900, 600);
        MinimumSize   = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor     = Color.FromArgb(245, 247, 250);

        BuildUI();

        AllowDrop  = true;
        DragEnter += (_, e) => {
            if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
                e.Effect = DragDropEffects.Copy;
        };
        DragDrop += (_, e) => {
            var files = (string[]?)e.Data?.GetData(DataFormats.FileDrop);
            if (files?.Length > 0) LoadFile(files[0]);
        };
    }

    // ─────────────────────────────────────────────────────────
    //  UI 建構
    // ─────────────────────────────────────────────────────────
    private void BuildUI()
    {
        // ── 頂部工具列 ────────────────────────────────────────
        var toolbar = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 54,
            BackColor = Color.FromArgb(30, 80, 160)
        };
        Controls.Add(toolbar);

        _lblTitle = new Label
        {
            Text      = "📄  TSV 資料檔讀取程式",
            Font      = new Font("微軟正黑體", 14f, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            AutoSize  = true,
            Location  = new Point(12, 14)
        };
        toolbar.Controls.Add(_lblTitle);

        _btnOpen = MakeBtn("📂 開啟 TSV", 110, 34, Color.FromArgb(255, 165, 0));
        _btnOpen.Location = new Point(toolbar.Width - 250, 10);
        _btnOpen.Anchor   = AnchorStyles.Top | AnchorStyles.Right;
        _btnOpen.Click   += OpenFile;
        toolbar.Controls.Add(_btnOpen);

        _btnSample = MakeBtn("🗒 範例資料", 110, 34, Color.FromArgb(60, 140, 80));
        _btnSample.Location = new Point(toolbar.Width - 130, 10);
        _btnSample.Anchor   = AnchorStyles.Top | AnchorStyles.Right;
        _btnSample.Click   += LoadSample;
        toolbar.Controls.Add(_btnSample);

        // ── 操作列 ────────────────────────────────────────────
        var opBar = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 46,
            BackColor = Color.FromArgb(235, 240, 250)
        };
        Controls.Add(opBar);

        // 搜尋
        var lblSearch = new Label { Text = "搜尋：", Font = new Font("微軟正黑體", 9.5f),
            ForeColor = Color.FromArgb(50,70,120), AutoSize = true, Location = new Point(8, 14) };
        opBar.Controls.Add(lblSearch);

        _txtSearch = new TextBox { Location = new Point(58, 11), Size = new Size(160, 24),
            Font = new Font("微軟正黑體", 9.5f) };
        _txtSearch.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) SearchData(); };
        opBar.Controls.Add(_txtSearch);

        _btnSearch = MakeBtn("🔍 搜尋", 72, 28, Color.FromArgb(30,100,180));
        _btnSearch.Location = new Point(224, 9);
        _btnSearch.Click   += (_, _) => SearchData();
        opBar.Controls.Add(_btnSearch);

        _btnReset = MakeBtn("↺ 重設", 66, 28, Color.FromArgb(100,100,120));
        _btnReset.Location = new Point(302, 9);
        _btnReset.Click   += (_, _) => { _txtSearch.Clear(); ShowData(_data); };
        opBar.Controls.Add(_btnReset);

        // 排序
        var lblSort = new Label { Text = "排序欄位：", Font = new Font("微軟正黑體", 9.5f),
            ForeColor = Color.FromArgb(50,70,120), AutoSize = true, Location = new Point(390, 14) };
        opBar.Controls.Add(lblSort);

        _cmbSortCol = new ComboBox { Location = new Point(468, 10), Size = new Size(140, 24),
            Font = new Font("微軟正黑體", 9.5f), DropDownStyle = ComboBoxStyle.DropDownList };
        opBar.Controls.Add(_cmbSortCol);

        _btnSortAsc = MakeBtn("↑ 升冪", 64, 28, Color.FromArgb(40,120,80));
        _btnSortAsc.Location = new Point(614, 9);
        _btnSortAsc.Click   += (_, _) => SortData(true);
        opBar.Controls.Add(_btnSortAsc);

        _btnSortDesc = MakeBtn("↓ 降冪", 64, 28, Color.FromArgb(150,60,30));
        _btnSortDesc.Location = new Point(684, 9);
        _btnSortDesc.Click   += (_, _) => SortData(false);
        opBar.Controls.Add(_btnSortDesc);

        _chkHeader = new CheckBox { Text = "第一列為標頭",
            Font = new Font("微軟正黑體", 9f), AutoSize = true,
            Checked = true, Location = new Point(760, 14),
            ForeColor = Color.FromArgb(50,70,120) };
        opBar.Controls.Add(_chkHeader);

        // ── 主內容區（左：DataGrid  右：摘要）────────────────
        var split = new SplitContainer
        {
            Dock          = DockStyle.Fill,
            Orientation   = Orientation.Vertical,
            SplitterWidth = 5,
            SplitterDistance = 620,
            BackColor     = Color.FromArgb(200, 210, 230)
        };
        Controls.Add(split);
        split.BringToFront();

        // DataGridView
        _grid = new DataGridView
        {
            Dock                    = DockStyle.Fill,
            BackgroundColor         = Color.White,
            BorderStyle             = BorderStyle.None,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            AutoSizeColumnsMode     = DataGridViewAutoSizeColumnsMode.AllCells,
            ReadOnly                = true,
            AllowUserToAddRows      = false,
            SelectionMode           = DataGridViewSelectionMode.FullRowSelect,
            Font                    = new Font("微軟正黑體", 9.5f),
            GridColor               = Color.FromArgb(220, 225, 235),
            RowHeadersWidth         = 50
        };
        _grid.ColumnHeadersDefaultCellStyle.BackColor  = Color.FromArgb(50, 90, 160);
        _grid.ColumnHeadersDefaultCellStyle.ForeColor  = Color.White;
        _grid.ColumnHeadersDefaultCellStyle.Font       = new Font("微軟正黑體", 9.5f, FontStyle.Bold);
        _grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 245, 255);
        _grid.DefaultCellStyle.SelectionBackColor       = Color.FromArgb(100, 150, 220);
        _grid.ColumnHeaderMouseClick += GridHeaderClick;
        split.Panel1.Controls.Add(_grid);

        // 右側摘要
        var pnlRight = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(248, 250, 255) };
        split.Panel2.Controls.Add(pnlRight);

        var lblSum = new Label { Text = "📊 資料摘要", Font = new Font("微軟正黑體", 10f, FontStyle.Bold),
            ForeColor = Color.FromArgb(30,70,140), AutoSize = true, Location = new Point(8, 8) };
        pnlRight.Controls.Add(lblSum);

        _rtbSummary = new RichTextBox
        {
            Location    = new Point(4, 32),
            Size        = new Size(pnlRight.Width - 8, pnlRight.Height - 70),
            Anchor      = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
            Font        = new Font("Consolas", 9.5f),
            BackColor   = Color.FromArgb(248, 250, 255),
            BorderStyle = BorderStyle.None,
            ReadOnly    = true,
            ForeColor   = Color.FromArgb(30, 50, 80)
        };
        pnlRight.Controls.Add(_rtbSummary);

        // ── 狀態列 ────────────────────────────────────────────
        var statusBar = new Panel
        {
            Dock      = DockStyle.Bottom,
            Height    = 28,
            BackColor = Color.FromArgb(220, 228, 245)
        };
        Controls.Add(statusBar);

        _lblStatus = new Label
        {
            Text      = "就緒  |  請點「📂 開啟 TSV」載入檔案，或點「🗒 範例資料」查看示範",
            Font      = new Font("微軟正黑體", 9f),
            ForeColor = Color.FromArgb(50, 70, 120),
            AutoSize  = false,
            Dock      = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding   = new Padding(8, 0, 0, 0)
        };
        statusBar.Controls.Add(_lblStatus);

        _lblInfo = new Label
        {
            Text      = "",
            Font      = new Font("微軟正黑體", 9f),
            ForeColor = Color.FromArgb(80, 100, 150),
            AutoSize  = false,
            Dock      = DockStyle.Right,
            Width     = 220,
            TextAlign = ContentAlignment.MiddleRight,
            Padding   = new Padding(0, 0, 8, 0)
        };
        statusBar.Controls.Add(_lblInfo);
    }

    // ─────────────────────────────────────────────────────────
    //  資料操作
    // ─────────────────────────────────────────────────────────
    private void OpenFile(object? s, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title  = "選擇 TSV 資料檔",
            Filter = "TSV 檔案 (*.tsv;*.txt)|*.tsv;*.txt|所有檔案 (*.*)|*.*"
        };
        if (dlg.ShowDialog() == DialogResult.OK) LoadFile(dlg.FileName);
    }

    private void LoadFile(string path)
    {
        try
        {
            _data = DataCollection.LoadFromFile(path, _chkHeader.Checked);
            ShowData(_data);
            _lblStatus.Text = $"✅ 已載入：{Path.GetFileName(path)}  （{_data.Count} 筆資料）";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"載入失敗：{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadSample(object? s, EventArgs e)
    {
        // 產生範例 TSV 資料
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("學號\t姓名\t成績\t等第\t科系");
        var names  = new[]{"王小明","李美華","張大偉","陳雅婷","林志豪","吳淑芬","黃建宏","劉雅雯","蔡宗翰","鄭雅琪"};
        var depts  = new[]{"資工系","電機系","資管系","機械系","化工系"};
        var grades = new[]{"A+","A","A-","B+","B","B-","C+","C"};
        var rng    = new Random(42);
        for (int i = 0; i < names.Length; i++)
        {
            int score = rng.Next(55, 100);
            string grade = score >= 90 ? "A+" : score >= 85 ? "A" : score >= 80 ? "A-"
                         : score >= 75 ? "B+" : score >= 70 ? "B" : score >= 65 ? "B-"
                         : score >= 60 ? "C+" : "C";
            sb.AppendLine($"1133{500+i}\t{names[i]}\t{score}\t{grade}\t{depts[i % depts.Length]}");
        }

        // 寫入暫存再載入
        string tmp = Path.Combine(Path.GetTempPath(), "sample_data.tsv");
        File.WriteAllText(tmp, sb.ToString(), System.Text.Encoding.UTF8);
        _data = DataCollection.LoadFromFile(tmp, true);
        ShowData(_data);
        _lblStatus.Text = "✅ 已載入範例資料（10 筆）—— 可拖放真實 .tsv 檔案載入";
    }

    private void ShowData(DataCollection? col)
    {
        _grid.DataSource = null;
        _grid.Columns.Clear();
        _cmbSortCol.Items.Clear();
        _rtbSummary.Text = "";

        if (col == null || col.Count == 0)
        {
            _lblInfo.Text = "0 筆資料";
            return;
        }

        _displayData = col;

        // 建立 DataTable 顯示
        var dt = new System.Data.DataTable();
        foreach (var h in col.Headers)
            dt.Columns.Add(h);

        foreach (var rec in col.Records)
        {
            var row = dt.NewRow();
            for (int i = 0; i < dt.Columns.Count; i++)
                row[i] = i < rec.FieldCount ? rec[i] : "";
            dt.Rows.Add(row);
        }

        _grid.DataSource = dt;

        // 欄位顏色
        for (int i = 0; i < _grid.Columns.Count; i++)
        {
            _grid.Columns[i].MinimumWidth = 80;
            _cmbSortCol.Items.Add(col.Headers[i]);
        }
        if (_cmbSortCol.Items.Count > 0) _cmbSortCol.SelectedIndex = 0;

        _lblInfo.Text = $"共 {col.Count} 筆 × {col.Headers.Count} 欄";

        // 摘要
        var sb = new System.Text.StringBuilder();
        sb.AppendLine(col.GetSummary());
        sb.AppendLine("── 欄位清單 ──");
        for (int i = 0; i < col.Headers.Count; i++)
            sb.AppendLine($"  [{i+1}] {col.Headers[i]}");
        if (col.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("── 前 3 筆資料 ──");
            for (int i = 0; i < Math.Min(3, col.Count); i++)
                sb.AppendLine($"  {col[i]}");
        }
        _rtbSummary.Text = sb.ToString();
    }

    private void SearchData()
    {
        if (_data == null) return;
        string kw = _txtSearch.Text.Trim();
        if (string.IsNullOrEmpty(kw)) { ShowData(_data); return; }
        var result = _data.Search(kw);
        ShowData(result);
        _lblStatus.Text = $"🔍 搜尋「{kw}」：找到 {result.Count} 筆";
    }

    private void SortData(bool asc)
    {
        if (_data == null) return;
        int col = _cmbSortCol.SelectedIndex;
        if (col < 0) return;
        var sorted = (_displayData ?? _data).SortBy(col, asc);
        ShowData(sorted);
        _lblStatus.Text = $"排序：{_data.Headers[col]}  {(asc ? "↑ 升冪" : "↓ 降冪")}";
    }

    private void GridHeaderClick(object? s, DataGridViewCellMouseEventArgs e)
    {
        if (_data == null || e.ColumnIndex < 0) return;
        _cmbSortCol.SelectedIndex = Math.Min(e.ColumnIndex, _cmbSortCol.Items.Count - 1);
        SortData(true);
    }

    // ─────────────────────────────────────────────────────────
    //  工具方法
    // ─────────────────────────────────────────────────────────
    private static Button MakeBtn(string text, int w, int h, Color bg)
    {
        var b = new Button
        {
            Text      = text,
            Size      = new Size(w, h),
            BackColor = bg,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font      = new Font("微軟正黑體", 9f, FontStyle.Bold),
            Cursor    = Cursors.Hand
        };
        b.FlatAppearance.BorderColor = Color.FromArgb(60, 255, 255, 255);
        return b;
    }
}
