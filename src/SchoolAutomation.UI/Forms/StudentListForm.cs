using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using SchoolAutomation.BLL.Interfaces;
using SchoolAutomation.Common.Localization;
using SchoolAutomation.Common.Theme;
using SchoolAutomation.Entities.DTOs;

namespace SchoolAutomation.UI.Forms;

/// <summary>
/// Student list form with grid, filter panel, and mini summary card
/// </summary>
public partial class StudentListForm : XtraForm
{
    private readonly IStudentService _studentService;

    // Controls
    private PanelControl filterPanel = null!;
    private GridControl gridStudents = null!;
    private GridView gridView = null!;
    private PanelControl summaryPanel = null!;
    private SearchControl searchBox = null!;
    private ComboBoxEdit cmbClass = null!;
    private ComboBoxEdit cmbStatus = null!;

    // Summary labels
    private LabelControl lblSummaryName = null!;
    private LabelControl lblSummaryClass = null!;
    private LabelControl lblSummaryAbsence = null!;
    private LabelControl lblSummaryDebt = null!;

    // Events
    public event Action<int>? OnStudentEdit;

    public StudentListForm(IStudentService studentService)
    {
        _studentService = studentService;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.SuspendLayout();

        this.Text = LocalizationHelper.Strings.StudentList;
        this.BackColor = AppTheme.Surface;

        // Main layout
        var mainTable = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 2,
            Padding = new Padding(10)
        };

        mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200)); // Filter panel
        mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));  // Grid
        mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250)); // Summary panel

        mainTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));  // Toolbar
        mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Content

        // Toolbar
        var toolbar = CreateToolbar();
        mainTable.Controls.Add(toolbar, 0, 0);
        mainTable.SetColumnSpan(toolbar, 3);

        // Filter panel
        filterPanel = CreateFilterPanel();
        mainTable.Controls.Add(filterPanel, 0, 1);

        // Grid
        var gridPanel = CreateGridPanel();
        mainTable.Controls.Add(gridPanel, 1, 1);

        // Summary panel
        summaryPanel = CreateSummaryPanel();
        mainTable.Controls.Add(summaryPanel, 2, 1);

        this.Controls.Add(mainTable);

        this.Load += StudentListForm_Load;
        this.ResumeLayout(false);
    }

    private PanelControl CreateToolbar()
    {
        var panel = new PanelControl
        {
            Dock = DockStyle.Fill,
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
            BackColor = Color.Transparent
        };

        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        // Title
        var lblTitle = new LabelControl
        {
            Text = "📚 " + LocalizationHelper.Strings.StudentList,
            Appearance = { Font = new Font("Segoe UI Semibold", 14), ForeColor = AppTheme.TextPrimary },
            AutoSizeMode = LabelAutoSizeMode.Default,
            Margin = new Padding(5, 10, 20, 0)
        };
        flow.Controls.Add(lblTitle);

        // Search box
        searchBox = new SearchControl
        {
            Size = new Size(250, 30),
            Margin = new Padding(10, 8, 10, 0),
            Properties = { NullValuePrompt = "Öğrenci ara..." }
        };
        searchBox.EditValueChanged += (s, e) => ApplyFilter();
        flow.Controls.Add(searchBox);

        // Spacer
        flow.Controls.Add(new Panel { Width = 20 });

        // Buttons
        var btnNew = CreateToolbarButton("➕ Yeni", AppTheme.Accent);
        btnNew.Click += (s, e) => OnStudentEdit?.Invoke(0);
        flow.Controls.Add(btnNew);

        var btnEdit = CreateToolbarButton("✏️ Düzenle", AppTheme.Primary);
        btnEdit.Click += BtnEdit_Click;
        flow.Controls.Add(btnEdit);

        var btnDelete = CreateToolbarButton("🗑️ Sil", AppTheme.Danger);
        btnDelete.Click += BtnDelete_Click;
        flow.Controls.Add(btnDelete);

        var btnRefresh = CreateToolbarButton("🔄 Yenile", AppTheme.Secondary);
        btnRefresh.Click += async (s, e) => await LoadDataAsync();
        flow.Controls.Add(btnRefresh);

        var btnExport = CreateToolbarButton("📥 Excel", AppTheme.Success);
        btnExport.Click += BtnExport_Click;
        flow.Controls.Add(btnExport);

        panel.Controls.Add(flow);
        return panel;
    }

    private SimpleButton CreateToolbarButton(string text, Color color)
    {
        return new SimpleButton
        {
            Text = text,
            Size = new Size(90, 32),
            Margin = new Padding(5, 8, 5, 0),
            Appearance = {
                BackColor = color,
                ForeColor = AppTheme.GetContrastingTextColor(color),
                Font = new Font("Segoe UI", 9)
            }
        };
    }

    private PanelControl CreateFilterPanel()
    {
        var panel = new PanelControl
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 10, 0),
            BackColor = Color.White,
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
            Padding = new Padding(10)
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 200,
            ColumnCount = 1,
            RowCount = 6
        };

        // Title
        var lblTitle = new LabelControl
        {
            Text = "🔍 Filtrele",
            Appearance = { Font = new Font("Segoe UI Semibold", 11), ForeColor = AppTheme.TextPrimary },
            Margin = new Padding(0, 0, 0, 10)
        };
        layout.Controls.Add(lblTitle);

        // Class filter
        layout.Controls.Add(new LabelControl { Text = "Sınıf", Margin = new Padding(0, 10, 0, 3) });
        cmbClass = new ComboBoxEdit
        {
            Width = 170,
            Properties = { TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor }
        };
        cmbClass.Properties.Items.AddRange(new[] { "Tümü", "9-A", "9-B", "10-A", "10-B", "11-A", "11-B", "12-A", "12-B" });
        cmbClass.SelectedIndex = 0;
        cmbClass.SelectedIndexChanged += (s, e) => ApplyFilter();
        layout.Controls.Add(cmbClass);

        // Status filter
        layout.Controls.Add(new LabelControl { Text = "Durum", Margin = new Padding(0, 10, 0, 3) });
        cmbStatus = new ComboBoxEdit
        {
            Width = 170,
            Properties = { TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor }
        };
        cmbStatus.Properties.Items.AddRange(new[] { "Tümü", "Aktif", "Pasif", "Mezun", "Nakil" });
        cmbStatus.SelectedIndex = 0;
        cmbStatus.SelectedIndexChanged += (s, e) => ApplyFilter();
        layout.Controls.Add(cmbStatus);

        // Clear button
        var btnClear = new SimpleButton
        {
            Text = "Temizle",
            Width = 170,
            Margin = new Padding(0, 15, 0, 0),
            Appearance = { BackColor = AppTheme.Secondary, ForeColor = AppTheme.TextPrimary }
        };
        btnClear.Click += (s, e) =>
        {
            searchBox.Text = "";
            cmbClass.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
        };
        layout.Controls.Add(btnClear);

        panel.Controls.Add(layout);
        return panel;
    }

    private PanelControl CreateGridPanel()
    {
        var panel = new PanelControl
        {
            Dock = DockStyle.Fill,
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
            BackColor = Color.White
        };

        gridStudents = new GridControl { Dock = DockStyle.Fill };
        gridView = new GridView(gridStudents)
        {
            OptionsView = { 
                ShowGroupPanel = false, 
                ShowIndicator = false,
                ColumnAutoWidth = true,
                ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.Never
            },
            OptionsSelection = { EnableAppearanceFocusedRow = true, MultiSelect = false },
            OptionsFind = { AlwaysVisible = false }
        };
        
        gridView.Appearance.Row.BackColor = Color.White;
        gridView.Appearance.EvenRow.BackColor = AppTheme.GridRowAlternate;
        gridView.Appearance.FocusedRow.BackColor = AppTheme.GridSelectedRow;
        gridView.OptionsView.EnableAppearanceEvenRow = true;
        
        gridView.FocusedRowChanged += GridView_FocusedRowChanged;
        gridView.DoubleClick += GridView_DoubleClick;
        
        gridStudents.MainView = gridView;
        panel.Controls.Add(gridStudents);

        return panel;
    }

    private PanelControl CreateSummaryPanel()
    {
        var panel = new PanelControl
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(10, 0, 0, 0),
            BackColor = Color.White,
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
            Padding = new Padding(15)
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 300,
            ColumnCount = 1,
            RowCount = 8
        };

        // Title
        var lblTitle = new LabelControl
        {
            Text = "📋 Özet Bilgi",
            Appearance = { Font = new Font("Segoe UI Semibold", 11), ForeColor = AppTheme.TextPrimary }
        };
        layout.Controls.Add(lblTitle);

        // Name
        layout.Controls.Add(new LabelControl { Text = "Öğrenci", Margin = new Padding(0, 20, 0, 3), Appearance = { ForeColor = AppTheme.TextSecondary } });
        lblSummaryName = new LabelControl
        {
            Text = "-",
            Appearance = { Font = new Font("Segoe UI Semibold", 12), ForeColor = AppTheme.TextPrimary }
        };
        layout.Controls.Add(lblSummaryName);

        // Class
        layout.Controls.Add(new LabelControl { Text = "Sınıf", Margin = new Padding(0, 15, 0, 3), Appearance = { ForeColor = AppTheme.TextSecondary } });
        lblSummaryClass = new LabelControl
        {
            Text = "-",
            Appearance = { Font = new Font("Segoe UI", 11), ForeColor = AppTheme.TextPrimary }
        };
        layout.Controls.Add(lblSummaryClass);

        // Absence
        layout.Controls.Add(new LabelControl { Text = "Devamsızlık", Margin = new Padding(0, 15, 0, 3), Appearance = { ForeColor = AppTheme.TextSecondary } });
        lblSummaryAbsence = new LabelControl
        {
            Text = "0 gün",
            Appearance = { Font = new Font("Segoe UI", 11), ForeColor = AppTheme.TextPrimary }
        };
        layout.Controls.Add(lblSummaryAbsence);

        // Debt
        layout.Controls.Add(new LabelControl { Text = "Borç Durumu", Margin = new Padding(0, 15, 0, 3), Appearance = { ForeColor = AppTheme.TextSecondary } });
        lblSummaryDebt = new LabelControl
        {
            Text = "₺0",
            Appearance = { Font = new Font("Segoe UI Semibold", 14), ForeColor = AppTheme.Success }
        };
        layout.Controls.Add(lblSummaryDebt);

        panel.Controls.Add(layout);
        return panel;
    }

    private async void StudentListForm_Load(object? sender, EventArgs e)
    {
        await LoadDataAsync();
    }

    public async void RefreshData()
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        try
        {
            var students = await _studentService.GetAllStudentsAsync();
            gridStudents.DataSource = students.ToList();
            
            ConfigureGridColumns();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Veri yüklenirken hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ConfigureGridColumns()
    {
        gridView.PopulateColumns();
        
        // Hide unwanted columns
        gridView.Columns["StudentId"].Visible = false;
        gridView.Columns["TcNo"].Visible = false;
        gridView.Columns["ClassId"].Visible = false;
        gridView.Columns["PhotoPath"].Visible = false;
        gridView.Columns["Address"].Visible = false;
        gridView.Columns["Email"].Visible = false;
        gridView.Columns["BirthDate"].Visible = false;
        gridView.Columns["Gender"].Visible = false;
        gridView.Columns["EnrollmentDate"].Visible = false;
        gridView.Columns["AverageGrade"].Visible = false;

        // Configure visible columns
        if (gridView.Columns["StudentNumber"] != null)
        {
            gridView.Columns["StudentNumber"].Caption = "No";
            gridView.Columns["StudentNumber"].Width = 60;
        }
        if (gridView.Columns["FullName"] != null)
        {
            gridView.Columns["FullName"].Caption = "Ad Soyad";
            gridView.Columns["FullName"].Width = 150;
        }
        if (gridView.Columns["Name"] != null) gridView.Columns["Name"].Visible = false;
        if (gridView.Columns["Surname"] != null) gridView.Columns["Surname"].Visible = false;
        
        if (gridView.Columns["ClassName"] != null)
        {
            gridView.Columns["ClassName"].Caption = "Sınıf";
            gridView.Columns["ClassName"].Width = 70;
        }
        if (gridView.Columns["Phone"] != null)
        {
            gridView.Columns["Phone"].Caption = "Telefon";
            gridView.Columns["Phone"].Width = 110;
        }
        if (gridView.Columns["Status"] != null)
        {
            gridView.Columns["Status"].Caption = "Durum";
            gridView.Columns["Status"].Width = 70;
        }
        if (gridView.Columns["AbsenceCount"] != null)
        {
            gridView.Columns["AbsenceCount"].Caption = "Devamsızlık";
            gridView.Columns["AbsenceCount"].Width = 80;
        }
        if (gridView.Columns["TotalDebt"] != null)
        {
            gridView.Columns["TotalDebt"].Caption = "Borç";
            gridView.Columns["TotalDebt"].Width = 90;
            gridView.Columns["TotalDebt"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            gridView.Columns["TotalDebt"].DisplayFormat.FormatString = "c0";
        }
    }

    private void ApplyFilter()
    {
        var filter = "";
        
        if (!string.IsNullOrWhiteSpace(searchBox.Text))
        {
            filter = $"[FullName] LIKE '%{searchBox.Text}%' OR [StudentNumber] LIKE '%{searchBox.Text}%'";
        }
        
        if (cmbClass.SelectedIndex > 0)
        {
            var classFilter = $"[ClassName] = '{cmbClass.Text}'";
            filter = string.IsNullOrEmpty(filter) ? classFilter : $"({filter}) AND {classFilter}";
        }
        
        if (cmbStatus.SelectedIndex > 0)
        {
            var statusValue = cmbStatus.Text switch
            {
                "Aktif" => "Active",
                "Pasif" => "Inactive",
                "Mezun" => "Graduated",
                "Nakil" => "Transferred",
                _ => ""
            };
            if (!string.IsNullOrEmpty(statusValue))
            {
                var statusFilter = $"[Status] = '{statusValue}'";
                filter = string.IsNullOrEmpty(filter) ? statusFilter : $"({filter}) AND {statusFilter}";
            }
        }
        
        gridView.ActiveFilterString = filter;
    }

    private void GridView_FocusedRowChanged(object? sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
    {
        if (e.FocusedRowHandle < 0) return;

        var row = gridView.GetRow(e.FocusedRowHandle) as StudentDto;
        if (row == null) return;

        lblSummaryName.Text = row.FullName;
        lblSummaryClass.Text = row.ClassName ?? "-";
        lblSummaryAbsence.Text = $"{row.AbsenceCount} gün";
        lblSummaryDebt.Text = $"₺{row.TotalDebt:N0}";
        lblSummaryDebt.Appearance.ForeColor = row.TotalDebt > 0 ? AppTheme.Danger : AppTheme.Success;
    }

    private void GridView_DoubleClick(object? sender, EventArgs e)
    {
        BtnEdit_Click(sender, e);
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (gridView.FocusedRowHandle < 0) return;
        var row = gridView.GetRow(gridView.FocusedRowHandle) as StudentDto;
        if (row != null)
        {
            OnStudentEdit?.Invoke(row.StudentId);
        }
    }

    private async void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (gridView.FocusedRowHandle < 0) return;
        var row = gridView.GetRow(gridView.FocusedRowHandle) as StudentDto;
        if (row == null) return;

        if (XtraMessageBox.Show(
            LocalizationHelper.Strings.DialogConfirmDelete,
            LocalizationHelper.Strings.DialogWarning,
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            var result = await _studentService.DeleteStudentAsync(row.StudentId);
            if (result.Success)
            {
                await LoadDataAsync();
            }
            else
            {
                XtraMessageBox.Show(result.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void BtnExport_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Excel Dosyası|*.xlsx",
            FileName = $"OgrenciListesi_{DateTime.Now:yyyyMMdd}"
        };

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            gridView.ExportToXlsx(dialog.FileName);
            XtraMessageBox.Show("Dışa aktarma tamamlandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
