using DevExpress.XtraEditors;
using Microsoft.EntityFrameworkCore;
using SchoolAutomation.BLL.Interfaces;
using SchoolAutomation.Common.Theme;
using SchoolAutomation.DAL.Repositories;
using SchoolAutomation.Entities.DTOs;

namespace SchoolAutomation.UI.Forms.Fees;

/// <summary>
/// Payment entry form
/// </summary>
public partial class PaymentForm : XtraForm
{
    private readonly IFeeService _feeService;
    private readonly IUnitOfWork _unitOfWork;
    public int FeeId { get; set; }

    private LabelControl lblFeeInfo = null!, lblRemaining = null!;
    private SpinEdit spnAmount = null!;
    private ComboBoxEdit cmbMethod = null!;
    private TextEdit txtReference = null!;
    private MemoEdit txtNotes = null!;

    public PaymentForm(IFeeService feeService, IUnitOfWork unitOfWork)
    {
        _feeService = feeService;
        _unitOfWork = unitOfWork;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "💳 Ödeme Al";
        this.Size = new Size(450, 380);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.BackColor = Color.White;

        var headerPanel = new PanelControl { Dock = DockStyle.Top, Height = 80, BackColor = AppTheme.Success, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        lblFeeInfo = new LabelControl { Location = new Point(15, 15), Appearance = { Font = new Font("Segoe UI Semibold", 12), ForeColor = Color.White } };
        lblRemaining = new LabelControl { Location = new Point(15, 45), Appearance = { Font = new Font("Segoe UI", 11), ForeColor = Color.White } };
        headerPanel.Controls.AddRange(new Control[] { lblFeeInfo, lblRemaining });
        this.Controls.Add(headerPanel);

        var layout = new TableLayoutPanel { Dock = DockStyle.Top, Height = 200, ColumnCount = 2, Padding = new Padding(20) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        int row = 0;
        layout.Controls.Add(new LabelControl { Text = "Tutar *" }, 0, row);
        spnAmount = new SpinEdit { Width = 120 };
        spnAmount.Properties.MinValue = 0; spnAmount.Properties.MaxValue = 999999;
        layout.Controls.Add(spnAmount, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Yöntem" }, 0, row);
        cmbMethod = new ComboBoxEdit { Width = 120 };
        cmbMethod.Properties.Items.AddRange(new[] { "Cash", "CreditCard", "BankTransfer", "Check" });
        cmbMethod.SelectedIndex = 0;
        layout.Controls.Add(cmbMethod, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Referans" }, 0, row);
        txtReference = new TextEdit { Width = 200 };
        layout.Controls.Add(txtReference, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Not" }, 0, row);
        txtNotes = new MemoEdit { Width = 280, Height = 50 };
        layout.Controls.Add(txtNotes, 1, row++);

        this.Controls.Add(layout);

        var btnPanel = new PanelControl { Dock = DockStyle.Bottom, Height = 50, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        var btnSave = new SimpleButton { Text = "💾 Ödemeyi Kaydet", Size = new Size(130, 35), Location = new Point(190, 8), Appearance = { BackColor = AppTheme.Accent, ForeColor = Color.White } };
        btnSave.Click += async (s, e) => await SaveAsync();
        var btnCancel = new SimpleButton { Text = "İptal", Size = new Size(80, 35), Location = new Point(330, 8) };
        btnCancel.Click += (s, e) => Close();
        btnPanel.Controls.AddRange(new Control[] { btnSave, btnCancel });
        this.Controls.Add(btnPanel);

        this.Load += async (s, e) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        var fee = await _unitOfWork.Fees.Query()
            .Include(f => f.Student)
            .Include(f => f.Payments)
            .FirstOrDefaultAsync(f => f.FeeId == FeeId);

        if (fee == null) { Close(); return; }

        var remaining = fee.Amount - fee.Payments.Sum(p => p.PaidAmount);
        lblFeeInfo.Text = $"{fee.Student?.FullName} - {fee.FeeType} ({fee.Period})";
        lblRemaining.Text = $"Kalan Borç: ₺{remaining:N0}";
        spnAmount.EditValue = remaining;
    }

    private async Task SaveAsync()
    {
        var amount = Convert.ToDecimal(spnAmount.EditValue);
        if (amount <= 0)
        {
            XtraMessageBox.Show("Geçerli bir tutar giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var paymentDto = new PaymentCreateDto
        {
            FeeId = FeeId,
            Amount = amount,
            PaymentMethod = cmbMethod.SelectedItem?.ToString() ?? "Cash",
            Reference = txtReference.Text,
            Notes = txtNotes.Text
        };

        var result = await _feeService.ProcessPaymentAsync(paymentDto);
        if (result.Success)
        {
            XtraMessageBox.Show("Ödeme kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            Close();
        }
        else
        {
            XtraMessageBox.Show(result.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
