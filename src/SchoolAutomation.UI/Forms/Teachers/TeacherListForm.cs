using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using SchoolAutomation.Common.Localization;
using SchoolAutomation.Common.Theme;
using SchoolAutomation.DAL.Repositories;
using SchoolAutomation.Entities.Models;

namespace SchoolAutomation.UI.Forms.Teachers;

/// <summary>
/// Teacher list form with grid and CRUD operations
/// </summary>
public partial class TeacherListForm : XtraForm
{
    private readonly IUnitOfWork _unitOfWork;

    private GridControl gridTeachers = null!;
    private GridView gridView = null!;
    private SearchControl searchBox = null!;

    public event Action<int>? OnTeacherEdit;

    public TeacherListForm(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Öğretmen Listesi";
        this.BackColor = AppTheme.Surface;

        var toolbar = CreateToolbar();
        toolbar.Dock = DockStyle.Top;
        toolbar.Height = 50;
        this.Controls.Add(toolbar);

        var gridPanel = new PanelControl
        {
            Dock = DockStyle.Fill,
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
            BackColor = Color.White,
            Padding = new Padding(10)
        };

        gridTeachers = new GridControl { Dock = DockStyle.Fill };
        gridView = new GridView(gridTeachers)
        {
            OptionsView = { ShowGroupPanel = false, ShowIndicator = false, ColumnAutoWidth = true },
            OptionsSelection = { EnableAppearanceFocusedRow = true }
        };
        gridView.Appearance.EvenRow.BackColor = AppTheme.GridRowAlternate;
        gridView.OptionsView.EnableAppearanceEvenRow = true;
        gridView.DoubleClick += (s, e) => EditSelected();
        gridTeachers.MainView = gridView;
        gridPanel.Controls.Add(gridTeachers);

        this.Controls.Add(gridPanel);
        gridPanel.BringToFront();

        this.Load += async (s, e) => await LoadDataAsync();
    }

    private PanelControl CreateToolbar()
    {
        var panel = new PanelControl { BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };

        var lblTitle = new LabelControl
        {
            Text = "👨‍🏫 Öğretmen Listesi",
            Appearance = { Font = new Font("Segoe UI Semibold", 14), ForeColor = AppTheme.TextPrimary },
            Margin = new Padding(5, 10, 20, 0)
        };
        flow.Controls.Add(lblTitle);

        searchBox = new SearchControl { Size = new Size(200, 30), Margin = new Padding(10, 8, 10, 0) };
        searchBox.EditValueChanged += (s, e) => gridView.ActiveFilterString = $"[FullName] LIKE '%{searchBox.Text}%'";
        flow.Controls.Add(searchBox);

        var btnNew = CreateButton("➕ Yeni", AppTheme.Accent);
        btnNew.Click += (s, e) => OnTeacherEdit?.Invoke(0);
        flow.Controls.Add(btnNew);

        var btnEdit = CreateButton("✏️ Düzenle", AppTheme.Primary);
        btnEdit.Click += (s, e) => EditSelected();
        flow.Controls.Add(btnEdit);

        var btnDelete = CreateButton("🗑️ Sil", AppTheme.Danger);
        btnDelete.Click += async (s, e) => await DeleteSelected();
        flow.Controls.Add(btnDelete);

        var btnRefresh = CreateButton("🔄 Yenile", AppTheme.Secondary);
        btnRefresh.Click += async (s, e) => await LoadDataAsync();
        flow.Controls.Add(btnRefresh);

        panel.Controls.Add(flow);
        return panel;
    }

    private SimpleButton CreateButton(string text, Color color) => new SimpleButton
    {
        Text = text, Size = new Size(90, 32), Margin = new Padding(5, 8, 5, 0),
        Appearance = { BackColor = color, ForeColor = AppTheme.GetContrastingTextColor(color) }
    };

    public async Task LoadDataAsync()
    {
        var teachers = await _unitOfWork.Teachers.Query()
            .OrderBy(t => t.Surname).ThenBy(t => t.Name)
            .Select(t => new { t.TeacherId, t.Name, t.Surname, FullName = t.Name + " " + t.Surname, t.Branch, t.Phone, t.Email, t.Status })
            .ToListAsync();

        gridTeachers.DataSource = teachers;
        ConfigureColumns();
    }

    private void ConfigureColumns()
    {
        gridView.PopulateColumns();
        gridView.Columns["TeacherId"].Visible = false;
        gridView.Columns["Name"].Visible = false;
        gridView.Columns["Surname"].Visible = false;
        if (gridView.Columns["FullName"] != null) gridView.Columns["FullName"].Caption = "Ad Soyad";
        if (gridView.Columns["Branch"] != null) gridView.Columns["Branch"].Caption = "Branş";
        if (gridView.Columns["Phone"] != null) gridView.Columns["Phone"].Caption = "Telefon";
        if (gridView.Columns["Email"] != null) gridView.Columns["Email"].Caption = "E-posta";
        if (gridView.Columns["Status"] != null) gridView.Columns["Status"].Caption = "Durum";
    }

    private void EditSelected()
    {
        if (gridView.FocusedRowHandle < 0) return;
        var id = (int)gridView.GetRowCellValue(gridView.FocusedRowHandle, "TeacherId");
        OnTeacherEdit?.Invoke(id);
    }

    private async Task DeleteSelected()
    {
        if (gridView.FocusedRowHandle < 0) return;
        if (XtraMessageBox.Show("Silmek istediğinize emin misiniz?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            var id = (int)gridView.GetRowCellValue(gridView.FocusedRowHandle, "TeacherId");
            var teacher = await _unitOfWork.Teachers.GetByIdAsync(id);
            if (teacher != null)
            {
                _unitOfWork.Teachers.Remove(teacher);
                await _unitOfWork.SaveChangesAsync();
                await LoadDataAsync();
            }
        }
    }
}
