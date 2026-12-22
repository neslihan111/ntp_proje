using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using Microsoft.EntityFrameworkCore;
using SchoolAutomation.BLL.Interfaces;
using SchoolAutomation.Common.Theme;
using SchoolAutomation.DAL.Repositories;

namespace SchoolAutomation.UI.Forms.Reports;

/// <summary>
/// General report form with multiple report types
/// </summary>
public partial class GeneralReportForm : XtraForm
{
    // Yapay zekâya gönderilmeyen kişisel sütunlar
    private static readonly string[] PersonalColumns = { "Ad", "Soyad", "TCNo", "Telefon" };

    private readonly IUnitOfWork _unitOfWork;
    private readonly IAiInsightService _aiInsightService;
    private string _reportTitle = "";

    private ComboBoxEdit cmbReportType = null!, cmbClass = null!;
    private DateEdit dtStart = null!, dtEnd = null!;
    private GridControl gridReport = null!;
    private GridView gridView = null!;

    public GeneralReportForm(IUnitOfWork unitOfWork, IAiInsightService aiInsightService)
    {
        _unitOfWork = unitOfWork;
        _aiInsightService = aiInsightService;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "📊 Raporlar";
        this.BackColor = AppTheme.Surface;

        // Filter panel
        var filterPanel = new PanelControl { Dock = DockStyle.Top, Height = 110, BackColor = Color.White, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(10) };

        flow.Controls.Add(new LabelControl { Text = "Rapor Türü:", Margin = new Padding(5, 12, 5, 0), Appearance = { Font = new Font("Segoe UI", 10) } });
        cmbReportType = new ComboBoxEdit { Width = 180, Margin = new Padding(0, 8, 15, 0) };
        cmbReportType.Properties.Items.AddRange(new[] { "Öğrenci Listesi", "Devamsızlık Özeti", "Not Özeti", "Ücret Özeti", "Sınıf İstatistikleri" });
        cmbReportType.SelectedIndex = 0;
        cmbReportType.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        flow.Controls.Add(cmbReportType);

        flow.Controls.Add(new LabelControl { Text = "Sınıf:", Margin = new Padding(10, 12, 5, 0) });
        cmbClass = new ComboBoxEdit { Width = 100, Margin = new Padding(0, 8, 15, 0) };
        cmbClass.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        flow.Controls.Add(cmbClass);

        flow.Controls.Add(new LabelControl { Text = "Başlangıç:", Margin = new Padding(10, 12, 5, 0) });
        dtStart = new DateEdit { Width = 100, EditValue = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), Margin = new Padding(0, 8, 15, 0) };
        flow.Controls.Add(dtStart);

        flow.Controls.Add(new LabelControl { Text = "Bitiş:", Margin = new Padding(10, 12, 5, 0) });
        dtEnd = new DateEdit { Width = 100, EditValue = DateTime.Today, Margin = new Padding(0, 8, 15, 0) };
        flow.Controls.Add(dtEnd);

        var btnGenerate = new SimpleButton { Text = "📊 Rapor Oluştur", Size = new Size(130, 35), Margin = new Padding(20, 8, 5, 0), Appearance = { BackColor = AppTheme.Accent, ForeColor = Color.White } };
        btnGenerate.Click += async (s, e) => await GenerateReportAsync();
        flow.Controls.Add(btnGenerate);

        var btnExport = new SimpleButton { Text = "📥 Excel'e Aktar", Size = new Size(120, 35), Margin = new Padding(5, 8, 5, 0), Appearance = { BackColor = AppTheme.Success, ForeColor = Color.White } };
        btnExport.Click += (s, e) => ExportToExcel();
        flow.Controls.Add(btnExport);

        var btnAiSummary = new SimpleButton { Text = "AI Özeti", Size = new Size(120, 35), Margin = new Padding(5, 8, 5, 0), Appearance = { BackColor = Color.FromArgb(138, 43, 226), ForeColor = Color.White } };
        btnAiSummary.Click += async (s, e) => await AiResultForm.RunAsync(this, btnAiSummary, $"AI Özeti - {_reportTitle}",
            () => _aiInsightService.SummarizeReportAsync(_reportTitle, GetReportRows()));
        flow.Controls.Add(btnAiSummary);

        filterPanel.Controls.Add(flow);
        this.Controls.Add(filterPanel);

        // Grid
        var gridPanel = new PanelControl { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        gridReport = new GridControl { Dock = DockStyle.Fill };
        gridView = new GridView(gridReport) { OptionsView = { ShowGroupPanel = false, ColumnAutoWidth = true } };
        gridView.Appearance.EvenRow.BackColor = AppTheme.GridRowAlternate;
        gridView.OptionsView.EnableAppearanceEvenRow = true;
        gridReport.MainView = gridView;
        gridPanel.Controls.Add(gridReport);
        this.Controls.Add(gridPanel);
        gridPanel.BringToFront();

        this.Load += async (s, e) => await LoadClassesAsync();
    }

    private async Task LoadClassesAsync()
    {
        var classes = await _unitOfWork.Classes.Query().Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
        cmbClass.Properties.Items.Clear();
        cmbClass.Properties.Items.Add(new ClassItem { ClassId = 0, Name = "Tümü" });
        foreach (var c in classes) cmbClass.Properties.Items.Add(new ClassItem { ClassId = c.ClassId, Name = c.Name });
        cmbClass.SelectedIndex = 0;
    }

    private async Task GenerateReportAsync()
    {
        var reportType = cmbReportType.SelectedIndex;
        var classId = (cmbClass.SelectedItem as ClassItem)?.ClassId ?? 0;
        var startDate = (DateTime)(dtStart.EditValue ?? DateTime.Today.AddMonths(-1));
        var endDate = (DateTime)(dtEnd.EditValue ?? DateTime.Today);

        _reportTitle = cmbReportType.Text;

        switch (reportType)
        {
            case 0: await GenerateStudentListReportAsync(classId); break;
            case 1: await GenerateAttendanceReportAsync(classId, startDate, endDate); break;
            case 2: await GenerateGradeReportAsync(classId); break;
            case 3: await GenerateFeeReportAsync(classId); break;
            case 4: await GenerateClassStatsReportAsync(); break;
        }
    }

    private async Task GenerateStudentListReportAsync(int classId)
    {
        var query = _unitOfWork.Students.Query().Include(s => s.Class).AsQueryable();
        if (classId > 0) query = query.Where(s => s.ClassId == classId);

        var data = await query.OrderBy(s => s.Class!.Name).ThenBy(s => s.Surname)
            .Select(s => new { Sınıf = s.Class!.Name, Ad = s.Name, Soyad = s.Surname, TCNo = s.TcNo, Telefon = s.Phone, Durum = s.Status })
            .ToListAsync();

        gridReport.DataSource = data;
        gridView.PopulateColumns();
    }

    private async Task GenerateAttendanceReportAsync(int classId, DateTime start, DateTime end)
    {
        var query = _unitOfWork.Attendances.Query()
            .Include(a => a.Student).ThenInclude(s => s!.Class)
            .Where(a => a.Date >= start && a.Date <= end && !a.IsPresent);

        if (classId > 0) query = query.Where(a => a.Student!.ClassId == classId);

        var data = await query
            .GroupBy(a => new { a.Student!.StudentId, a.Student.Name, a.Student.Surname, ClassName = a.Student.Class!.Name })
            .Select(g => new { Sınıf = g.Key.ClassName, Ad = g.Key.Name, Soyad = g.Key.Surname, DevamsızGün = g.Count(), İzinli = g.Count(a => a.IsExcused) })
            .OrderByDescending(x => x.DevamsızGün)
            .ToListAsync();

        gridReport.DataSource = data;
        gridView.PopulateColumns();
    }

    private async Task GenerateGradeReportAsync(int classId)
    {
        var query = _unitOfWork.Grades.Query()
            .Include(g => g.Student).ThenInclude(s => s!.Class)
            .Include(g => g.Exam).ThenInclude(e => e!.Course)
            .AsQueryable();

        if (classId > 0) query = query.Where(g => g.Student!.ClassId == classId);

        var data = await query
            .GroupBy(g => new { g.Student!.StudentId, g.Student.Name, g.Student.Surname, ClassName = g.Student.Class!.Name })
            .Select(g => new { Sınıf = g.Key.ClassName, Ad = g.Key.Name, Soyad = g.Key.Surname, SınavSayısı = g.Count(), Ortalama = g.Average(x => x.Score) })
            .OrderBy(x => x.Sınıf).ThenBy(x => x.Soyad)
            .ToListAsync();

        gridReport.DataSource = data;
        gridView.PopulateColumns();
        if (gridView.Columns["Ortalama"] != null) gridView.Columns["Ortalama"].DisplayFormat.FormatString = "n1";
    }

    private async Task GenerateFeeReportAsync(int classId)
    {
        var query = _unitOfWork.Fees.Query()
            .Include(f => f.Student).ThenInclude(s => s!.Class)
            .AsQueryable();

        if (classId > 0) query = query.Where(f => f.Student!.ClassId == classId);

        var fees = await query.Include(f => f.Payments).ToListAsync();

        var data = fees
            .GroupBy(f => new { f.Student!.StudentId, f.Student.Name, f.Student.Surname, ClassName = f.Student.Class!.Name })
            .Select(g => new { Sınıf = g.Key.ClassName, Ad = g.Key.Name, Soyad = g.Key.Surname, ToplamBorç = g.Sum(f => f.Amount), Ödenen = g.Sum(f => f.Payments.Sum(p => p.PaidAmount)), Kalan = g.Sum(f => f.Amount - f.Payments.Sum(p => p.PaidAmount)) })
            .OrderByDescending(x => x.Kalan)
            .ToList();

        gridReport.DataSource = data;
        gridView.PopulateColumns();
        if (gridView.Columns["ToplamBorç"] != null) gridView.Columns["ToplamBorç"].DisplayFormat.FormatString = "c0";
        if (gridView.Columns["Ödenen"] != null) gridView.Columns["Ödenen"].DisplayFormat.FormatString = "c0";
        if (gridView.Columns["Kalan"] != null) gridView.Columns["Kalan"].DisplayFormat.FormatString = "c0";
    }

    private async Task GenerateClassStatsReportAsync()
    {
        var data = await _unitOfWork.Classes.Query()
            .Include(c => c.Students)
            .Where(c => c.IsActive)
            .Select(c => new { Sınıf = c.Name, Kapasite = c.Capacity, ÖğrenciSayısı = c.Students.Count(s => s.Status == "Active"), Doluluk = c.Students.Count(s => s.Status == "Active") * 100.0 / c.Capacity })
            .OrderBy(c => c.Sınıf)
            .ToListAsync();

        gridReport.DataSource = data;
        gridView.PopulateColumns();
        if (gridView.Columns["Doluluk"] != null) gridView.Columns["Doluluk"].DisplayFormat.FormatString = "p0";
    }

    /// <summary>
    /// Ekrandaki rapor satırlarını kişisel sütunlar olmadan okur
    /// </summary>
    private List<Dictionary<string, object?>> GetReportRows()
    {
        var columns = gridView.Columns.Select(c => c.FieldName).Where(name => !PersonalColumns.Contains(name)).ToList();
        var rows = new List<Dictionary<string, object?>>();
        for (int i = 0; i < gridView.DataRowCount; i++)
            rows.Add(columns.ToDictionary(name => name, name => (object?)gridView.GetRowCellValue(i, name)));
        return rows;
    }

    private void ExportToExcel()
    {
        using var saveDialog = new SaveFileDialog { Filter = "Excel Dosyası|*.xlsx", FileName = $"Rapor_{DateTime.Now:yyyyMMdd_HHmm}" };
        if (saveDialog.ShowDialog() == DialogResult.OK)
        {
            gridView.ExportToXlsx(saveDialog.FileName);
            XtraMessageBox.Show("Rapor dışa aktarıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private class ClassItem { public int ClassId { get; set; } public string Name { get; set; } = ""; public override string ToString() => Name; }
}
