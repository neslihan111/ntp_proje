using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using SchoolAutomation.Common.Theme;
using SchoolAutomation.DAL.Repositories;
using SchoolAutomation.Entities.Models;

namespace SchoolAutomation.UI.Forms.Classes;

/// <summary>
/// Class list and management form
/// </summary>
public partial class ClassListForm : XtraForm
{
    private readonly IUnitOfWork _unitOfWork;
    private GridControl gridClasses = null!;
    private GridView gridView = null!;

    public ClassListForm(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Sınıf Yönetimi";
        this.BackColor = AppTheme.Surface;

        var toolbar = new PanelControl { Dock = DockStyle.Top, Height = 50, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };

        flow.Controls.Add(new LabelControl { Text = "🏫 Sınıflar", Appearance = { Font = new Font("Segoe UI Semibold", 14), ForeColor = AppTheme.TextPrimary }, Margin = new Padding(5, 10, 20, 0) });

        var btnNew = new SimpleButton { Text = "➕ Yeni Sınıf", Size = new Size(100, 32), Margin = new Padding(5, 8, 5, 0), Appearance = { BackColor = AppTheme.Accent, ForeColor = Color.White } };
        btnNew.Click += (s, e) => ShowEditDialog(null);
        flow.Controls.Add(btnNew);

        var btnEdit = new SimpleButton { Text = "✏️ Düzenle", Size = new Size(90, 32), Margin = new Padding(5, 8, 5, 0), Appearance = { BackColor = AppTheme.Primary } };
        btnEdit.Click += (s, e) => EditSelected();
        flow.Controls.Add(btnEdit);

        var btnRefresh = new SimpleButton { Text = "🔄 Yenile", Size = new Size(80, 32), Margin = new Padding(5, 8, 5, 0) };
        btnRefresh.Click += async (s, e) => await LoadDataAsync();
        flow.Controls.Add(btnRefresh);

        toolbar.Controls.Add(flow);
        this.Controls.Add(toolbar);

        var gridPanel = new PanelControl { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        gridClasses = new GridControl { Dock = DockStyle.Fill };
        gridView = new GridView(gridClasses) { OptionsView = { ShowGroupPanel = false, ShowIndicator = false } };
        gridView.Appearance.EvenRow.BackColor = AppTheme.GridRowAlternate;
        gridView.OptionsView.EnableAppearanceEvenRow = true;
        gridView.DoubleClick += (s, e) => EditSelected();
        gridClasses.MainView = gridView;
        gridPanel.Controls.Add(gridClasses);
        this.Controls.Add(gridPanel);
        gridPanel.BringToFront();

        this.Load += async (s, e) => await LoadDataAsync();
    }

    public async Task LoadDataAsync()
    {
        var classes = await _unitOfWork.Classes.Query()
            .Include(c => c.Students)
            .OrderBy(c => c.Grade).ThenBy(c => c.Section)
            .Select(c => new { c.ClassId, c.Name, c.Grade, c.Section, c.Capacity, StudentCount = c.Students.Count, c.IsActive })
            .ToListAsync();

        gridClasses.DataSource = classes;
        gridView.PopulateColumns();
        gridView.Columns["ClassId"].Visible = false;
        if (gridView.Columns["Name"] != null) gridView.Columns["Name"].Caption = "Sınıf Adı";
        if (gridView.Columns["Grade"] != null) gridView.Columns["Grade"].Caption = "Sınıf";
        if (gridView.Columns["Section"] != null) gridView.Columns["Section"].Caption = "Şube";
        if (gridView.Columns["Capacity"] != null) gridView.Columns["Capacity"].Caption = "Kapasite";
        if (gridView.Columns["StudentCount"] != null) gridView.Columns["StudentCount"].Caption = "Öğrenci Sayısı";
        if (gridView.Columns["IsActive"] != null) gridView.Columns["IsActive"].Caption = "Aktif";
    }

    private void EditSelected()
    {
        if (gridView.FocusedRowHandle < 0) return;
        var id = (int)gridView.GetRowCellValue(gridView.FocusedRowHandle, "ClassId");
        ShowEditDialog(id);
    }

    private async void ShowEditDialog(int? classId)
    {
        using var form = new ClassEditForm(_unitOfWork) { ClassId = classId };
        if (form.ShowDialog(this) == DialogResult.OK)
            await LoadDataAsync();
    }
}

/// <summary>
/// Class edit dialog
/// </summary>
public class ClassEditForm : XtraForm
{
    private readonly IUnitOfWork _unitOfWork;
    public int? ClassId { get; set; }

    private TextEdit txtName = null!;
    private SpinEdit spnGrade = null!, spnCapacity = null!;
    private TextEdit txtSection = null!;
    private CheckEdit chkActive = null!;

    public ClassEditForm(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Sınıf";
        this.Size = new Size(400, 320);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.BackColor = Color.White;

        var layout = new TableLayoutPanel { Dock = DockStyle.Top, Height = 220, ColumnCount = 2, Padding = new Padding(20) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        int row = 0;
        layout.Controls.Add(new LabelControl { Text = "Sınıf Adı *" }, 0, row);
        txtName = new TextEdit { Width = 200 }; layout.Controls.Add(txtName, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Sınıf (9-12)" }, 0, row);
        spnGrade = new SpinEdit { Width = 80 };
        spnGrade.Properties.MinValue = 9; spnGrade.Properties.MaxValue = 12;
        spnGrade.EditValue = 9;
        layout.Controls.Add(spnGrade, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Şube" }, 0, row);
        txtSection = new TextEdit { Width = 60 }; layout.Controls.Add(txtSection, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Kapasite" }, 0, row);
        spnCapacity = new SpinEdit { Width = 80 };
        spnCapacity.Properties.MinValue = 1; spnCapacity.Properties.MaxValue = 50;
        spnCapacity.EditValue = 30;
        layout.Controls.Add(spnCapacity, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Aktif" }, 0, row);
        chkActive = new CheckEdit { Checked = true }; layout.Controls.Add(chkActive, 1, row++);

        this.Controls.Add(layout);

        var btnPanel = new PanelControl { Dock = DockStyle.Bottom, Height = 50, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        var btnSave = new SimpleButton { Text = "💾 Kaydet", Size = new Size(90, 35), Location = new Point(190, 8), Appearance = { BackColor = AppTheme.Accent, ForeColor = Color.White } };
        btnSave.Click += async (s, e) => await SaveAsync();
        var btnCancel = new SimpleButton { Text = "İptal", Size = new Size(80, 35), Location = new Point(290, 8) };
        btnCancel.Click += (s, e) => Close();
        btnPanel.Controls.AddRange(new Control[] { btnSave, btnCancel });
        this.Controls.Add(btnPanel);

        this.Load += async (s, e) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        if (ClassId.HasValue && ClassId > 0)
        {
            var cls = await _unitOfWork.Classes.GetByIdAsync(ClassId.Value);
            if (cls != null)
            {
                txtName.Text = cls.Name;
                spnGrade.EditValue = cls.Grade;
                txtSection.Text = cls.Section;
                spnCapacity.EditValue = cls.Capacity;
                chkActive.Checked = cls.IsActive;
                this.Text = "Sınıf Düzenle";
            }
        }
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            XtraMessageBox.Show("Sınıf adı zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Class cls;
        if (ClassId.HasValue && ClassId > 0)
        {
            cls = await _unitOfWork.Classes.GetByIdAsync(ClassId.Value) ?? new Class();
        }
        else
        {
            cls = new Class { CreatedAt = DateTime.Now };
        }

        cls.Name = txtName.Text;
        cls.Grade = Convert.ToInt32(spnGrade.EditValue);
        cls.Section = txtSection.Text;
        cls.Capacity = Convert.ToInt32(spnCapacity.EditValue);
        cls.IsActive = chkActive.Checked;
        cls.UpdatedAt = DateTime.Now;

        if (!ClassId.HasValue || ClassId == 0)
            await _unitOfWork.Classes.AddAsync(cls);
        else
            _unitOfWork.Classes.Update(cls);

        await _unitOfWork.SaveChangesAsync();
        this.DialogResult = DialogResult.OK;
        Close();
    }
}
