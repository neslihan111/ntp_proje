using DevExpress.XtraEditors;
using Microsoft.EntityFrameworkCore;
using SchoolAutomation.Common.Theme;
using SchoolAutomation.DAL.Repositories;
using SchoolAutomation.Entities.Models;

namespace SchoolAutomation.UI.Forms.Fees;

/// <summary>
/// Fee edit (tahakkuk) form
/// </summary>
public partial class FeeEditForm : XtraForm
{
    private readonly IUnitOfWork _unitOfWork;
    public int? FeeId { get; set; }

    private ComboBoxEdit cmbStudent = null!, cmbType = null!;
    private TextEdit txtPeriod = null!;
    private SpinEdit spnAmount = null!;
    private DateEdit dtDueDate = null!;
    private MemoEdit txtDescription = null!;

    public FeeEditForm(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Tahakkuk";
        this.Size = new Size(450, 380);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.BackColor = Color.White;

        var layout = new TableLayoutPanel { Dock = DockStyle.Top, Height = 280, ColumnCount = 2, Padding = new Padding(20) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        int row = 0;
        layout.Controls.Add(new LabelControl { Text = "Öğrenci *" }, 0, row);
        cmbStudent = new ComboBoxEdit { Width = 280 };
        cmbStudent.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        layout.Controls.Add(cmbStudent, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Tür" }, 0, row);
        cmbType = new ComboBoxEdit { Width = 150 };
        cmbType.Properties.Items.AddRange(new[] { "Tuition", "Transport", "Meal", "Activity", "Other" });
        cmbType.SelectedIndex = 0;
        layout.Controls.Add(cmbType, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Dönem" }, 0, row);
        txtPeriod = new TextEdit { Width = 100, Text = DateTime.Today.ToString("yyyy-MM") };
        layout.Controls.Add(txtPeriod, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Tutar *" }, 0, row);
        spnAmount = new SpinEdit { Width = 120 };
        spnAmount.Properties.MinValue = 0; spnAmount.Properties.MaxValue = 999999;
        layout.Controls.Add(spnAmount, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Son Ödeme" }, 0, row);
        dtDueDate = new DateEdit { Width = 120, EditValue = DateTime.Today.AddMonths(1) };
        layout.Controls.Add(dtDueDate, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Açıklama" }, 0, row);
        txtDescription = new MemoEdit { Width = 280, Height = 50 };
        layout.Controls.Add(txtDescription, 1, row++);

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
        var students = await _unitOfWork.Students.Query()
            .Where(s => s.Status == "Active")
            .OrderBy(s => s.Surname).ThenBy(s => s.Name)
            .Select(s => new StudentItem { StudentId = s.StudentId, Name = s.Name + " " + s.Surname })
            .ToListAsync();
        foreach (var s in students) cmbStudent.Properties.Items.Add(s);

        if (FeeId.HasValue && FeeId > 0)
        {
            var fee = await _unitOfWork.Fees.GetByIdAsync(FeeId.Value);
            if (fee != null)
            {
                SelectStudent(fee.StudentId);
                cmbType.SelectedItem = fee.FeeType;
                txtPeriod.Text = fee.Period;
                spnAmount.EditValue = fee.Amount;
                dtDueDate.EditValue = fee.DueDate;
                txtDescription.Text = fee.Description;
                this.Text = "Tahakkuk Düzenle";
            }
        }
    }

    private void SelectStudent(int studentId)
    {
        for (int i = 0; i < cmbStudent.Properties.Items.Count; i++)
        {
            if (cmbStudent.Properties.Items[i] is StudentItem s && s.StudentId == studentId) { cmbStudent.SelectedIndex = i; return; }
        }
    }

    private async Task SaveAsync()
    {
        if (cmbStudent.SelectedItem is not StudentItem student)
        {
            XtraMessageBox.Show("Öğrenci seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Fee fee;
        if (FeeId.HasValue && FeeId > 0)
            fee = await _unitOfWork.Fees.GetByIdAsync(FeeId.Value) ?? new Fee();
        else
            fee = new Fee { CreatedAt = DateTime.Now, Status = "Pending" };

        fee.StudentId = student.StudentId;
        fee.FeeType = cmbType.SelectedItem?.ToString() ?? "Tuition";
        fee.Period = txtPeriod.Text;
        fee.Amount = Convert.ToDecimal(spnAmount.EditValue);
        fee.DueDate = (DateTime)(dtDueDate.EditValue ?? DateTime.Today.AddMonths(1));
        fee.Description = txtDescription.Text;
        fee.UpdatedAt = DateTime.Now;

        if (!FeeId.HasValue || FeeId == 0)
            await _unitOfWork.Fees.AddAsync(fee);
        else
            _unitOfWork.Fees.Update(fee);

        await _unitOfWork.SaveChangesAsync();
        this.DialogResult = DialogResult.OK;
        Close();
    }

    private class StudentItem { public int StudentId { get; set; } public string Name { get; set; } = ""; public override string ToString() => Name; }
}
