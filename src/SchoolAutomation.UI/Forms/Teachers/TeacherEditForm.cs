using DevExpress.XtraEditors;
using DevExpress.XtraTab;
using Microsoft.EntityFrameworkCore;
using SchoolAutomation.Common.Theme;
using SchoolAutomation.DAL.Repositories;
using SchoolAutomation.Entities.Models;

namespace SchoolAutomation.UI.Forms.Teachers;

/// <summary>
/// Teacher edit form with tabs
/// </summary>
public partial class TeacherEditForm : XtraForm
{
    private readonly IUnitOfWork _unitOfWork;
    public int? TeacherId { get; set; }
    private Teacher? _teacher;

    private TextEdit txtTcNo = null!, txtName = null!, txtSurname = null!, txtBranch = null!;
    private TextEdit txtPhone = null!, txtEmail = null!;
    private MemoEdit txtAddress = null!;
    private DateEdit dtHireDate = null!;
    private ComboBoxEdit cmbStatus = null!;

    public TeacherEditForm(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Öğretmen";
        this.Size = new Size(550, 480);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.BackColor = AppTheme.Surface;

        var tabControl = new XtraTabControl { Dock = DockStyle.Top, Height = 380 };

        var tabGeneral = new XtraTabPage { Text = "📋 Genel", BackColor = Color.White };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(20) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        int row = 0;
        layout.Controls.Add(new LabelControl { Text = "TC No" }, 0, row);
        txtTcNo = new TextEdit { Width = 200 }; layout.Controls.Add(txtTcNo, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Ad *" }, 0, row);
        txtName = new TextEdit { Width = 200 }; layout.Controls.Add(txtName, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Soyad *" }, 0, row);
        txtSurname = new TextEdit { Width = 200 }; layout.Controls.Add(txtSurname, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Branş" }, 0, row);
        txtBranch = new TextEdit { Width = 200 }; layout.Controls.Add(txtBranch, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Telefon" }, 0, row);
        txtPhone = new TextEdit { Width = 200 }; layout.Controls.Add(txtPhone, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "E-posta" }, 0, row);
        txtEmail = new TextEdit { Width = 200 }; layout.Controls.Add(txtEmail, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "İşe Giriş" }, 0, row);
        dtHireDate = new DateEdit { Width = 150 }; layout.Controls.Add(dtHireDate, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Durum" }, 0, row);
        cmbStatus = new ComboBoxEdit { Width = 150 };
        cmbStatus.Properties.Items.AddRange(new[] { "Active", "Inactive" });
        cmbStatus.SelectedIndex = 0;
        layout.Controls.Add(cmbStatus, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Adres" }, 0, row);
        txtAddress = new MemoEdit { Width = 300, Height = 60 }; layout.Controls.Add(txtAddress, 1, row++);

        tabGeneral.Controls.Add(layout);
        tabControl.TabPages.Add(tabGeneral);
        this.Controls.Add(tabControl);

        var btnPanel = new PanelControl { Dock = DockStyle.Bottom, Height = 50, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        var btnSave = new SimpleButton { Text = "💾 Kaydet", Size = new Size(100, 35), Location = new Point(330, 8), Appearance = { BackColor = AppTheme.Accent, ForeColor = Color.White } };
        btnSave.Click += async (s, e) => await SaveAsync();
        var btnCancel = new SimpleButton { Text = "İptal", Size = new Size(80, 35), Location = new Point(440, 8) };
        btnCancel.Click += (s, e) => Close();
        btnPanel.Controls.AddRange(new Control[] { btnSave, btnCancel });
        this.Controls.Add(btnPanel);

        this.Load += async (s, e) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        if (TeacherId.HasValue && TeacherId > 0)
        {
            _teacher = await _unitOfWork.Teachers.GetByIdAsync(TeacherId.Value);
            if (_teacher != null)
            {
                txtTcNo.Text = _teacher.TcNo;
                txtName.Text = _teacher.Name;
                txtSurname.Text = _teacher.Surname;
                txtBranch.Text = _teacher.Branch;
                txtPhone.Text = _teacher.Phone;
                txtEmail.Text = _teacher.Email;
                txtAddress.Text = _teacher.Address;
                dtHireDate.EditValue = _teacher.HireDate;
                cmbStatus.SelectedItem = _teacher.Status;
                this.Text = "Öğretmen Düzenle - " + _teacher.FullName;
            }
        }
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtSurname.Text))
        {
            XtraMessageBox.Show("Ad ve Soyad zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_teacher == null) _teacher = new Teacher();

        _teacher.TcNo = txtTcNo.Text;
        _teacher.Name = txtName.Text;
        _teacher.Surname = txtSurname.Text;
        _teacher.Branch = txtBranch.Text;
        _teacher.Phone = txtPhone.Text;
        _teacher.Email = txtEmail.Text;
        _teacher.Address = txtAddress.Text;
        _teacher.HireDate = dtHireDate.EditValue as DateTime?;
        _teacher.Status = cmbStatus.SelectedItem?.ToString() ?? "Active";
        _teacher.UpdatedAt = DateTime.Now;

        if (!TeacherId.HasValue || TeacherId == 0)
        {
            _teacher.CreatedAt = DateTime.Now;
            await _unitOfWork.Teachers.AddAsync(_teacher);
        }
        else
        {
            _unitOfWork.Teachers.Update(_teacher);
        }

        await _unitOfWork.SaveChangesAsync();
        this.DialogResult = DialogResult.OK;
        Close();
    }
}
