using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using SchoolAutomation.Common.Theme;
using SchoolAutomation.DAL.Repositories;
using SchoolAutomation.Entities.Models;

namespace SchoolAutomation.UI.Forms.Exams;

/// <summary>
/// Grade entry form for an exam
/// </summary>
public partial class GradeEntryForm : XtraForm
{
    private readonly IUnitOfWork _unitOfWork;
    public int ExamId { get; set; }

    private LabelControl lblExamInfo = null!;
    private GridControl gridGrades = null!;
    private GridView gridView = null!;
    private List<GradeEntry> _grades = new();

    public GradeEntryForm(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "📊 Not Girişi";
        this.Size = new Size(600, 500);
        this.StartPosition = FormStartPosition.CenterParent;
        this.BackColor = AppTheme.Surface;

        var headerPanel = new PanelControl { Dock = DockStyle.Top, Height = 60, BackColor = AppTheme.Primary, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        lblExamInfo = new LabelControl { Text = "Sınav", Location = new Point(15, 20), Appearance = { Font = new Font("Segoe UI Semibold", 14), ForeColor = AppTheme.GetContrastingTextColor(AppTheme.Primary) } };
        headerPanel.Controls.Add(lblExamInfo);
        this.Controls.Add(headerPanel);

        var gridPanel = new PanelControl { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        gridGrades = new GridControl { Dock = DockStyle.Fill };
        gridView = new GridView(gridGrades)
        {
            OptionsView = { ShowGroupPanel = false, ShowIndicator = false, ColumnAutoWidth = true },
            OptionsSelection = { EnableAppearanceFocusedRow = true }
        };
        gridView.Appearance.EvenRow.BackColor = AppTheme.GridRowAlternate;
        gridView.OptionsView.EnableAppearanceEvenRow = true;
        gridGrades.MainView = gridView;
        gridPanel.Controls.Add(gridGrades);
        this.Controls.Add(gridPanel);
        gridPanel.BringToFront();

        var btnPanel = new PanelControl { Dock = DockStyle.Bottom, Height = 50, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder, BackColor = Color.White };
        var btnSave = new SimpleButton { Text = "💾 Kaydet", Size = new Size(100, 35), Location = new Point(380, 8), Appearance = { BackColor = AppTheme.Accent, ForeColor = Color.White } };
        btnSave.Click += async (s, e) => await SaveAsync();
        var btnCancel = new SimpleButton { Text = "Kapat", Size = new Size(80, 35), Location = new Point(490, 8) };
        btnCancel.Click += (s, e) => Close();
        btnPanel.Controls.AddRange(new Control[] { btnSave, btnCancel });
        this.Controls.Add(btnPanel);

        this.Load += async (s, e) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        var exam = await _unitOfWork.Exams.Query()
            .Include(e => e.Course).Include(e => e.Class)
            .FirstOrDefaultAsync(e => e.ExamId == ExamId);

        if (exam == null) { Close(); return; }

        lblExamInfo.Text = $"{exam.ExamName} - {exam.Course?.CourseName} ({exam.Class?.Name}) - {exam.ExamDate:dd.MM.yyyy}";

        // Get existing grades
        var existingGrades = await _unitOfWork.Grades.Query()
            .Where(g => g.ExamId == ExamId)
            .ToDictionaryAsync(g => g.StudentId, g => g);

        // Get students in class
        var students = await _unitOfWork.Students.Query()
            .Where(s => s.ClassId == exam.ClassId && s.Status == "Active")
            .OrderBy(s => s.Surname).ThenBy(s => s.Name)
            .ToListAsync();

        _grades = students.Select(s => new GradeEntry
        {
            StudentId = s.StudentId,
            StudentName = s.FullName,
            GradeId = existingGrades.ContainsKey(s.StudentId) ? existingGrades[s.StudentId].GradeId : 0,
            Score = existingGrades.ContainsKey(s.StudentId) ? existingGrades[s.StudentId].Score : null,
            Notes = existingGrades.ContainsKey(s.StudentId) ? existingGrades[s.StudentId].Note : null
        }).ToList();

        gridGrades.DataSource = _grades;
        ConfigureColumns();
    }

    private void ConfigureColumns()
    {
        gridView.PopulateColumns();
        gridView.Columns["StudentId"].Visible = false;
        gridView.Columns["GradeId"].Visible = false;
        if (gridView.Columns["StudentName"] != null) { gridView.Columns["StudentName"].Caption = "Öğrenci"; gridView.Columns["StudentName"].OptionsColumn.AllowEdit = false; }
        if (gridView.Columns["Score"] != null) { gridView.Columns["Score"].Caption = "Puan"; gridView.Columns["Score"].Width = 80; }
        if (gridView.Columns["Notes"] != null) { gridView.Columns["Notes"].Caption = "Not"; }
    }

    private async Task SaveAsync()
    {
        try
        {
            var exam = await _unitOfWork.Exams.GetByIdAsync(ExamId);
            if (exam == null) return;

            foreach (var entry in _grades)
            {
                if (!entry.Score.HasValue) continue;

                Grade grade;
                if (entry.GradeId > 0)
                {
                    grade = await _unitOfWork.Grades.GetByIdAsync(entry.GradeId) ?? new Grade();
                }
                else
                {
                    grade = new Grade
                    {
                        StudentId = entry.StudentId,
                        ExamId = ExamId,
                        CreatedAt = DateTime.Now
                    };
                }

                grade.Score = entry.Score.Value;
                grade.Note = entry.Notes;
                grade.UpdatedAt = DateTime.Now;

                if (entry.GradeId == 0)
                    await _unitOfWork.Grades.AddAsync(grade);
                else
                    _unitOfWork.Grades.Update(grade);
            }

            await _unitOfWork.SaveChangesAsync();
            XtraMessageBox.Show("Notlar kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private class GradeEntry
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = "";
        public int GradeId { get; set; }
        public decimal? Score { get; set; }
        public string? Notes { get; set; }
    }
}
