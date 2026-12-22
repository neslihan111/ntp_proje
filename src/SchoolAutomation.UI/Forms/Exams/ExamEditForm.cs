using DevExpress.XtraEditors;
using Microsoft.EntityFrameworkCore;
using SchoolAutomation.Common.Theme;
using SchoolAutomation.DAL.Repositories;
using SchoolAutomation.Entities.Models;

namespace SchoolAutomation.UI.Forms.Exams;

/// <summary>
/// Exam edit dialog
/// </summary>
public partial class ExamEditForm : XtraForm
{
    private readonly IUnitOfWork _unitOfWork;
    public int? ExamId { get; set; }

    private TextEdit txtName = null!;
    private ComboBoxEdit cmbClass = null!, cmbCourse = null!, cmbType = null!;
    private DateEdit dtDate = null!;
    private SpinEdit spnMaxScore = null!;
    private MemoEdit txtDescription = null!;

    public ExamEditForm(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Sınav";
        this.Size = new Size(480, 400);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.BackColor = Color.White;

        var layout = new TableLayoutPanel { Dock = DockStyle.Top, Height = 300, ColumnCount = 2, Padding = new Padding(20) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        int row = 0;
        layout.Controls.Add(new LabelControl { Text = "Sınav Adı *" }, 0, row);
        txtName = new TextEdit { Width = 280 }; layout.Controls.Add(txtName, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Sınıf *" }, 0, row);
        cmbClass = new ComboBoxEdit { Width = 150 };
        cmbClass.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        layout.Controls.Add(cmbClass, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Ders *" }, 0, row);
        cmbCourse = new ComboBoxEdit { Width = 200 };
        cmbCourse.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        layout.Controls.Add(cmbCourse, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Tür" }, 0, row);
        cmbType = new ComboBoxEdit { Width = 150 };
        cmbType.Properties.Items.AddRange(new[] { "Yazılı", "Sözlü", "Quiz", "Proje", "Performans" });
        cmbType.SelectedIndex = 0;
        layout.Controls.Add(cmbType, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Tarih *" }, 0, row);
        dtDate = new DateEdit { Width = 120, EditValue = DateTime.Today };
        layout.Controls.Add(dtDate, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Max Puan" }, 0, row);
        spnMaxScore = new SpinEdit { Width = 80, EditValue = 100 };
        spnMaxScore.Properties.MinValue = 1; spnMaxScore.Properties.MaxValue = 100;
        layout.Controls.Add(spnMaxScore, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Açıklama" }, 0, row);
        txtDescription = new MemoEdit { Width = 280, Height = 50 }; layout.Controls.Add(txtDescription, 1, row++);

        this.Controls.Add(layout);

        var btnPanel = new PanelControl { Dock = DockStyle.Bottom, Height = 50, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        var btnSave = new SimpleButton { Text = "💾 Kaydet", Size = new Size(90, 35), Location = new Point(270, 8), Appearance = { BackColor = AppTheme.Accent, ForeColor = Color.White } };
        btnSave.Click += async (s, e) => await SaveAsync();
        var btnCancel = new SimpleButton { Text = "İptal", Size = new Size(80, 35), Location = new Point(370, 8) };
        btnCancel.Click += (s, e) => Close();
        btnPanel.Controls.AddRange(new Control[] { btnSave, btnCancel });
        this.Controls.Add(btnPanel);

        this.Load += async (s, e) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        // Load classes
        var classes = await _unitOfWork.Classes.Query().Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
        foreach (var c in classes) cmbClass.Properties.Items.Add(new ClassItem { Id = c.ClassId, Name = c.Name });
        if (cmbClass.Properties.Items.Count > 0) cmbClass.SelectedIndex = 0;

        // Load courses
        var courses = await _unitOfWork.Courses.Query().Where(c => c.IsActive).OrderBy(c => c.CourseName).ToListAsync();
        foreach (var c in courses) cmbCourse.Properties.Items.Add(new CourseItem { Id = c.CourseId, Name = c.CourseName });
        if (cmbCourse.Properties.Items.Count > 0) cmbCourse.SelectedIndex = 0;

        if (ExamId.HasValue && ExamId > 0)
        {
            var exam = await _unitOfWork.Exams.GetByIdAsync(ExamId.Value);
            if (exam != null)
            {
                txtName.Text = exam.ExamName;
                SelectItem(cmbClass, exam.ClassId);
                SelectItem(cmbCourse, exam.CourseId);
                cmbType.SelectedItem = exam.ExamType;
                dtDate.EditValue = exam.ExamDate;
                spnMaxScore.EditValue = exam.MaxScore;
                txtDescription.Text = exam.Description;
                this.Text = "Sınav Düzenle";
            }
        }
    }

    private void SelectItem(ComboBoxEdit cmb, int id)
    {
        for (int i = 0; i < cmb.Properties.Items.Count; i++)
        {
            if (cmb.Properties.Items[i] is ClassItem ci && ci.Id == id) { cmb.SelectedIndex = i; return; }
            if (cmb.Properties.Items[i] is CourseItem co && co.Id == id) { cmb.SelectedIndex = i; return; }
        }
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            XtraMessageBox.Show("Sınav adı zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Exam exam;
        if (ExamId.HasValue && ExamId > 0)
            exam = await _unitOfWork.Exams.GetByIdAsync(ExamId.Value) ?? new Exam();
        else
            exam = new Exam { CreatedAt = DateTime.Now };

        exam.ExamName = txtName.Text;
        exam.ClassId = (cmbClass.SelectedItem as ClassItem)?.Id ?? 0;
        exam.CourseId = (cmbCourse.SelectedItem as CourseItem)?.Id ?? 0;
        exam.ExamType = cmbType.SelectedItem?.ToString() ?? "Yazılı";
        exam.ExamDate = (DateTime)(dtDate.EditValue ?? DateTime.Today);
        exam.MaxScore = Convert.ToInt32(spnMaxScore.EditValue);
        exam.Description = txtDescription.Text;
        exam.UpdatedAt = DateTime.Now;

        if (!ExamId.HasValue || ExamId == 0)
            await _unitOfWork.Exams.AddAsync(exam);
        else
            _unitOfWork.Exams.Update(exam);

        await _unitOfWork.SaveChangesAsync();
        this.DialogResult = DialogResult.OK;
        Close();
    }

    private class ClassItem { public int Id { get; set; } public string Name { get; set; } = ""; public override string ToString() => Name; }
    private class CourseItem { public int Id { get; set; } public string Name { get; set; } = ""; public override string ToString() => Name; }
}
