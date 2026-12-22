using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using SchoolAutomation.Common.Theme;
using SchoolAutomation.DAL.Repositories;
using SchoolAutomation.Entities.Models;

namespace SchoolAutomation.UI.Forms.Exams;

/// <summary>
/// Exam list form
/// </summary>
public partial class ExamListForm : XtraForm
{
    private readonly IUnitOfWork _unitOfWork;
    private GridControl gridExams = null!;
    private GridView gridView = null!;
    private ComboBoxEdit cmbClass = null!;
    private bool _isLoading = false;

    public ExamListForm(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Sınav Yönetimi";
        this.BackColor = AppTheme.Surface;

        var toolbar = new PanelControl { Dock = DockStyle.Top, Height = 50, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder, BackColor = Color.White };
        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };

        flow.Controls.Add(new LabelControl { Text = "📝 Sınavlar", Appearance = { Font = new Font("Segoe UI Semibold", 14), ForeColor = AppTheme.TextPrimary }, Margin = new Padding(5, 10, 20, 0) });

        flow.Controls.Add(new LabelControl { Text = "Sınıf:", Margin = new Padding(10, 12, 5, 0) });
        cmbClass = new ComboBoxEdit { Width = 120, Margin = new Padding(0, 8, 15, 0) };
        cmbClass.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        cmbClass.SelectedIndexChanged += async (s, e) => { if (!_isLoading) await LoadDataAsync(); };
        flow.Controls.Add(cmbClass);

        var btnNew = new SimpleButton { Text = "➕ Yeni Sınav", Size = new Size(110, 32), Margin = new Padding(5, 8, 5, 0), Appearance = { BackColor = AppTheme.Accent, ForeColor = Color.White } };
        btnNew.Click += (s, e) => ShowEditDialog(null);
        flow.Controls.Add(btnNew);

        var btnEdit = new SimpleButton { Text = "✏️ Düzenle", Size = new Size(90, 32), Margin = new Padding(5, 8, 5, 0), Appearance = { BackColor = AppTheme.Primary } };
        btnEdit.Click += (s, e) => EditSelected();
        flow.Controls.Add(btnEdit);

        var btnGrades = new SimpleButton { Text = "📊 Not Gir", Size = new Size(90, 32), Margin = new Padding(5, 8, 5, 0), Appearance = { BackColor = AppTheme.Info, ForeColor = Color.White } };
        btnGrades.Click += (s, e) => OpenGradeEntry();
        flow.Controls.Add(btnGrades);

        toolbar.Controls.Add(flow);
        this.Controls.Add(toolbar);

        var gridPanel = new PanelControl { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        gridExams = new GridControl { Dock = DockStyle.Fill };
        gridView = new GridView(gridExams) { OptionsView = { ShowGroupPanel = false, ShowIndicator = false } };
        gridView.Appearance.EvenRow.BackColor = AppTheme.GridRowAlternate;
        gridView.OptionsView.EnableAppearanceEvenRow = true;
        gridView.DoubleClick += (s, e) => EditSelected();
        gridExams.MainView = gridView;
        gridPanel.Controls.Add(gridExams);
        this.Controls.Add(gridPanel);
        gridPanel.BringToFront();

        this.Load += async (s, e) =>
        {
            _isLoading = true;
            try
            {
                await LoadClassesAsync();
                await LoadDataAsync();
            }
            finally
            {
                _isLoading = false;
            }
        };
    }

    private async Task LoadClassesAsync()
    {
        var classes = await _unitOfWork.Classes.Query().Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
        cmbClass.Properties.Items.Clear();
        cmbClass.Properties.Items.Add(new ClassItem { ClassId = 0, Name = "Tümü" });
        foreach (var c in classes) cmbClass.Properties.Items.Add(new ClassItem { ClassId = c.ClassId, Name = c.Name });
        cmbClass.SelectedIndex = 0;
    }

    public async Task LoadDataAsync()
    {
        var classId = (cmbClass.SelectedItem as ClassItem)?.ClassId ?? 0;
        var query = _unitOfWork.Exams.Query().Include(e => e.Course).Include(e => e.Class).AsQueryable();
        if (classId > 0) query = query.Where(e => e.ClassId == classId);

        var exams = await query.OrderByDescending(e => e.ExamDate)
            .Select(e => new { e.ExamId, e.ExamName, e.ExamType, CourseName = e.Course!.CourseName, ClassName = e.Class!.Name, e.ExamDate, e.MaxScore })
            .ToListAsync();

        gridExams.DataSource = exams;
        gridView.PopulateColumns();
        gridView.Columns["ExamId"].Visible = false;
        if (gridView.Columns["ExamName"] != null) gridView.Columns["ExamName"].Caption = "Sınav Adı";
        if (gridView.Columns["ExamType"] != null) gridView.Columns["ExamType"].Caption = "Tür";
        if (gridView.Columns["CourseName"] != null) gridView.Columns["CourseName"].Caption = "Ders";
        if (gridView.Columns["ClassName"] != null) gridView.Columns["ClassName"].Caption = "Sınıf";
        if (gridView.Columns["ExamDate"] != null) { gridView.Columns["ExamDate"].Caption = "Tarih"; gridView.Columns["ExamDate"].DisplayFormat.FormatString = "dd.MM.yyyy"; }
        if (gridView.Columns["MaxScore"] != null) gridView.Columns["MaxScore"].Caption = "Max Puan";
    }

    private void EditSelected()
    {
        if (gridView.FocusedRowHandle < 0) return;
        var id = (int)gridView.GetRowCellValue(gridView.FocusedRowHandle, "ExamId");
        ShowEditDialog(id);
    }

    private async void ShowEditDialog(int? examId)
    {
        using var form = new ExamEditForm(_unitOfWork) { ExamId = examId };
        if (form.ShowDialog(this) == DialogResult.OK)
            await LoadDataAsync();
    }

    private void OpenGradeEntry()
    {
        if (gridView.FocusedRowHandle < 0) return;
        var examId = (int)gridView.GetRowCellValue(gridView.FocusedRowHandle, "ExamId");
        using var form = new GradeEntryForm(_unitOfWork) { ExamId = examId };
        form.ShowDialog(this);
    }

    private class ClassItem { public int ClassId { get; set; } public string Name { get; set; } = ""; public override string ToString() => Name; }
}
