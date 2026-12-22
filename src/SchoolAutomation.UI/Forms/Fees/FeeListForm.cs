using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using SchoolAutomation.BLL.Interfaces;
using SchoolAutomation.Common.Theme;
using SchoolAutomation.DAL.Repositories;

namespace SchoolAutomation.UI.Forms.Fees;

/// <summary>
/// Fee list form with filtering
/// </summary>
public partial class FeeListForm : XtraForm
{
    private readonly IFeeService _feeService;
    private readonly IUnitOfWork _unitOfWork;

    private GridControl gridFees = null!;
    private GridView gridView = null!;
    private ComboBoxEdit cmbClass = null!, cmbStatus = null!;
    private bool _isLoading = false;

    public FeeListForm(IFeeService feeService, IUnitOfWork unitOfWork)
    {
        _feeService = feeService;
        _unitOfWork = unitOfWork;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Ücret Yönetimi";
        this.BackColor = AppTheme.Surface;

        var toolbar = new PanelControl { Dock = DockStyle.Top, Height = 50, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder, BackColor = Color.White };
        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };

        flow.Controls.Add(new LabelControl { Text = "💰 Ücretler", Appearance = { Font = new Font("Segoe UI Semibold", 14), ForeColor = AppTheme.TextPrimary }, Margin = new Padding(5, 10, 20, 0) });

        flow.Controls.Add(new LabelControl { Text = "Sınıf:", Margin = new Padding(10, 12, 5, 0) });
        cmbClass = new ComboBoxEdit { Width = 100, Margin = new Padding(0, 8, 15, 0) };
        cmbClass.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        cmbClass.SelectedIndexChanged += async (s, e) => { if (!_isLoading) await LoadDataAsync(); };
        flow.Controls.Add(cmbClass);

        flow.Controls.Add(new LabelControl { Text = "Durum:", Margin = new Padding(10, 12, 5, 0) });
        cmbStatus = new ComboBoxEdit { Width = 100, Margin = new Padding(0, 8, 15, 0) };
        cmbStatus.Properties.Items.AddRange(new[] { "Tümü", "Pending", "Partial", "Paid", "Overdue" });
        cmbStatus.SelectedIndex = 0;
        cmbStatus.SelectedIndexChanged += async (s, e) => { if (!_isLoading) await LoadDataAsync(); };
        flow.Controls.Add(cmbStatus);

        var btnNew = new SimpleButton { Text = "➕ Yeni Tahakkuk", Size = new Size(120, 32), Margin = new Padding(5, 8, 5, 0), Appearance = { BackColor = AppTheme.Accent, ForeColor = Color.White } };
        btnNew.Click += (s, e) => ShowEditDialog(null);
        flow.Controls.Add(btnNew);

        var btnPayment = new SimpleButton { Text = "💳 Ödeme Al", Size = new Size(100, 32), Margin = new Padding(5, 8, 5, 0), Appearance = { BackColor = AppTheme.Success, ForeColor = Color.White } };
        btnPayment.Click += (s, e) => OpenPaymentForm();
        flow.Controls.Add(btnPayment);

        toolbar.Controls.Add(flow);
        this.Controls.Add(toolbar);

        var gridPanel = new PanelControl { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        gridFees = new GridControl { Dock = DockStyle.Fill };
        gridView = new GridView(gridFees) { OptionsView = { ShowGroupPanel = false, ShowIndicator = false } };
        gridView.Appearance.EvenRow.BackColor = AppTheme.GridRowAlternate;
        gridView.OptionsView.EnableAppearanceEvenRow = true;
        gridFees.MainView = gridView;
        gridPanel.Controls.Add(gridFees);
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
        var status = cmbStatus.SelectedItem?.ToString();
        if (status == "Tümü") status = null;

        var fees = await _unitOfWork.Fees.Query()
            .Include(f => f.Student)
            .Include(f => f.Payments)
            .Where(f => (classId == 0 || f.Student!.ClassId == classId) && (status == null || f.Status == status))
            .OrderByDescending(f => f.DueDate)
            .ToListAsync();

        var result = fees.Select(f => new
        {
            f.FeeId,
            f.StudentId,
            StudentName = f.Student!.Name + " " + f.Student.Surname,
            f.FeeType,
            f.Period,
            TotalAmount = f.Amount,
            PaidAmount = f.Payments.Sum(p => p.PaidAmount),
            Remaining = f.Amount - f.Payments.Sum(p => p.PaidAmount),
            f.DueDate,
            f.Status
        }).ToList();

        gridFees.DataSource = result;
        ConfigureColumns();
    }

    private void ConfigureColumns()
    {
        gridView.PopulateColumns();
        gridView.Columns["FeeId"].Visible = false;
        gridView.Columns["StudentId"].Visible = false;
        if (gridView.Columns["StudentName"] != null) gridView.Columns["StudentName"].Caption = "Öğrenci";
        if (gridView.Columns["FeeType"] != null) gridView.Columns["FeeType"].Caption = "Tür";
        if (gridView.Columns["Period"] != null) gridView.Columns["Period"].Caption = "Dönem";
        if (gridView.Columns["TotalAmount"] != null) { gridView.Columns["TotalAmount"].Caption = "Toplam"; gridView.Columns["TotalAmount"].DisplayFormat.FormatString = "c0"; }
        if (gridView.Columns["PaidAmount"] != null) { gridView.Columns["PaidAmount"].Caption = "Ödenen"; gridView.Columns["PaidAmount"].DisplayFormat.FormatString = "c0"; }
        if (gridView.Columns["Remaining"] != null) { gridView.Columns["Remaining"].Caption = "Kalan"; gridView.Columns["Remaining"].DisplayFormat.FormatString = "c0"; }
        if (gridView.Columns["DueDate"] != null) { gridView.Columns["DueDate"].Caption = "Son Tarih"; gridView.Columns["DueDate"].DisplayFormat.FormatString = "dd.MM.yyyy"; }
        if (gridView.Columns["Status"] != null) gridView.Columns["Status"].Caption = "Durum";
    }

    private async void ShowEditDialog(int? feeId)
    {
        using var form = new FeeEditForm(_unitOfWork) { FeeId = feeId };
        if (form.ShowDialog(this) == DialogResult.OK)
            await LoadDataAsync();
    }

    private async void OpenPaymentForm()
    {
        if (gridView.FocusedRowHandle < 0) return;
        var feeId = (int)gridView.GetRowCellValue(gridView.FocusedRowHandle, "FeeId");
        using var form = new PaymentForm(_feeService, _unitOfWork) { FeeId = feeId };
        if (form.ShowDialog(this) == DialogResult.OK)
            await LoadDataAsync();
    }

    private class ClassItem { public int ClassId { get; set; } public string Name { get; set; } = ""; public override string ToString() => Name; }
}
