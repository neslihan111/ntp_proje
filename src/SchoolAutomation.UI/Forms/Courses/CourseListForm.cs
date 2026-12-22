using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using SchoolAutomation.Common.Theme;
using SchoolAutomation.DAL.Repositories;
using SchoolAutomation.Entities.Models;

namespace SchoolAutomation.UI.Forms.Courses;

/// <summary>
/// Course list and management form
/// </summary>
public partial class CourseListForm : XtraForm
{
    private readonly IUnitOfWork _unitOfWork;
    private GridControl gridCourses = null!;
    private GridView gridView = null!;

    public CourseListForm(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Ders Yönetimi";
        this.BackColor = AppTheme.Surface;

        var toolbar = new PanelControl { Dock = DockStyle.Top, Height = 50, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };

        flow.Controls.Add(new LabelControl { Text = "📚 Dersler", Appearance = { Font = new Font("Segoe UI Semibold", 14), ForeColor = AppTheme.TextPrimary }, Margin = new Padding(5, 10, 20, 0) });

        var btnNew = new SimpleButton { Text = "➕ Yeni Ders", Size = new Size(100, 32), Margin = new Padding(5, 8, 5, 0), Appearance = { BackColor = AppTheme.Accent, ForeColor = Color.White } };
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
        gridCourses = new GridControl { Dock = DockStyle.Fill };
        gridView = new GridView(gridCourses) { OptionsView = { ShowGroupPanel = false, ShowIndicator = false } };
        gridView.Appearance.EvenRow.BackColor = AppTheme.GridRowAlternate;
        gridView.OptionsView.EnableAppearanceEvenRow = true;
        gridView.DoubleClick += (s, e) => EditSelected();
        gridCourses.MainView = gridView;
        gridPanel.Controls.Add(gridCourses);
        this.Controls.Add(gridPanel);
        gridPanel.BringToFront();

        this.Load += async (s, e) => await LoadDataAsync();
    }

    public async Task LoadDataAsync()
    {
        var courses = await _unitOfWork.Courses.Query()
            .OrderBy(c => c.CourseName)
            .Select(c => new { c.CourseId, c.CourseName, c.CourseCode, c.WeeklyHour, c.IsActive })
            .ToListAsync();

        gridCourses.DataSource = courses;
        gridView.PopulateColumns();
        gridView.Columns["CourseId"].Visible = false;
        if (gridView.Columns["CourseName"] != null) gridView.Columns["CourseName"].Caption = "Ders Adı";
        if (gridView.Columns["CourseCode"] != null) gridView.Columns["CourseCode"].Caption = "Ders Kodu";
        if (gridView.Columns["WeeklyHour"] != null) gridView.Columns["WeeklyHour"].Caption = "Haftalık Saat";
        if (gridView.Columns["IsActive"] != null) gridView.Columns["IsActive"].Caption = "Aktif";
    }

    private void EditSelected()
    {
        if (gridView.FocusedRowHandle < 0) return;
        var id = (int)gridView.GetRowCellValue(gridView.FocusedRowHandle, "CourseId");
        ShowEditDialog(id);
    }

    private async void ShowEditDialog(int? courseId)
    {
        using var form = new CourseEditForm(_unitOfWork) { CourseId = courseId };
        if (form.ShowDialog(this) == DialogResult.OK)
            await LoadDataAsync();
    }
}

/// <summary>
/// Course edit dialog
/// </summary>
public class CourseEditForm : XtraForm
{
    private readonly IUnitOfWork _unitOfWork;
    public int? CourseId { get; set; }

    private TextEdit txtName = null!, txtCode = null!;
    private SpinEdit spnHours = null!;
    private MemoEdit txtDescription = null!;
    private CheckEdit chkActive = null!;

    public CourseEditForm(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Ders";
        this.Size = new Size(450, 350);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.BackColor = Color.White;

        var layout = new TableLayoutPanel { Dock = DockStyle.Top, Height = 250, ColumnCount = 2, Padding = new Padding(20) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        int row = 0;
        layout.Controls.Add(new LabelControl { Text = "Ders Adı *" }, 0, row);
        txtName = new TextEdit { Width = 250 }; layout.Controls.Add(txtName, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Ders Kodu" }, 0, row);
        txtCode = new TextEdit { Width = 100 }; layout.Controls.Add(txtCode, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Haftalık Saat" }, 0, row);
        spnHours = new SpinEdit { Width = 80 };
        spnHours.Properties.MinValue = 1; spnHours.Properties.MaxValue = 20;
        spnHours.EditValue = 4;
        layout.Controls.Add(spnHours, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Açıklama" }, 0, row);
        txtDescription = new MemoEdit { Width = 250, Height = 60 }; layout.Controls.Add(txtDescription, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Aktif" }, 0, row);
        chkActive = new CheckEdit { Checked = true }; layout.Controls.Add(chkActive, 1, row++);

        this.Controls.Add(layout);

        var btnPanel = new PanelControl { Dock = DockStyle.Bottom, Height = 50, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        var btnSave = new SimpleButton { Text = "💾 Kaydet", Size = new Size(90, 35), Location = new Point(240, 8), Appearance = { BackColor = AppTheme.Accent, ForeColor = Color.White } };
        btnSave.Click += async (s, e) => await SaveAsync();
        var btnCancel = new SimpleButton { Text = "İptal", Size = new Size(80, 35), Location = new Point(340, 8) };
        btnCancel.Click += (s, e) => Close();
        btnPanel.Controls.AddRange(new Control[] { btnSave, btnCancel });
        this.Controls.Add(btnPanel);

        this.Load += async (s, e) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        if (CourseId.HasValue && CourseId > 0)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(CourseId.Value);
            if (course != null)
            {
                txtName.Text = course.CourseName;
                txtCode.Text = course.CourseCode;
                spnHours.EditValue = course.WeeklyHour;
                txtDescription.Text = course.Description;
                chkActive.Checked = course.IsActive;
                this.Text = "Ders Düzenle";
            }
        }
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            XtraMessageBox.Show("Ders adı zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Course course;
        if (CourseId.HasValue && CourseId > 0)
        {
            course = await _unitOfWork.Courses.GetByIdAsync(CourseId.Value) ?? new Course();
        }
        else
        {
            course = new Course { CreatedAt = DateTime.Now };
        }

        course.CourseName = txtName.Text;
        course.CourseCode = txtCode.Text;
        course.WeeklyHour = Convert.ToInt32(spnHours.EditValue);
        course.Description = txtDescription.Text;
        course.IsActive = chkActive.Checked;
        course.UpdatedAt = DateTime.Now;

        if (!CourseId.HasValue || CourseId == 0)
            await _unitOfWork.Courses.AddAsync(course);
        else
            _unitOfWork.Courses.Update(course);

        await _unitOfWork.SaveChangesAsync();
        this.DialogResult = DialogResult.OK;
        Close();
    }
}
