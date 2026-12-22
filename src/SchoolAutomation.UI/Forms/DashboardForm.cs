using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using SchoolAutomation.BLL.Interfaces;
using SchoolAutomation.Common.Localization;
using SchoolAutomation.Common.Theme;
using SchoolAutomation.Entities.DTOs;
using System.Drawing.Drawing2D;

namespace SchoolAutomation.UI.Forms;

/// <summary>
/// Dashboard form with KPI cards, charts, and quick actions
/// </summary>
public partial class DashboardForm : XtraForm
{
    private readonly IDashboardService _dashboardService;
    
    // KPI Cards
    private Panel cardStudents = null!;
    private Panel cardAttendance = null!;
    private Panel cardFees = null!;
    private Panel cardExams = null!;

    // Labels for KPI values
    private Label lblStudentCount = null!;
    private Label lblAttendanceCount = null!;
    private Label lblFeesAmount = null!;
    private Label lblExamCount = null!;

    // Charts
    private ChartControl chartAttendance = null!;
    private ChartControl chartFees = null!;

    // Grids
    private GridControl gridAbsent = null!;
    private GridControl gridPayments = null!;
    private GridControl gridExams = null!;

    public DashboardForm(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.SuspendLayout();

        this.Text = LocalizationHelper.Strings.DashboardTitle;
        this.BackColor = AppTheme.Surface;
        this.AutoScroll = true;

        // Main container
        var mainContainer = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 850,
            ColumnCount = 4,
            RowCount = 3,
            Padding = new Padding(10),
            BackColor = Color.Transparent
        };

        // Column percentages
        mainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        mainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        mainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        mainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        // Row heights
        mainContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 140)); // KPI Cards
        mainContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 300)); // Charts
        mainContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 320)); // Lists

        // KPI Cards Row
        cardStudents = CreateKpiCard("Toplam Öğrenci", "0", AppTheme.CardStudents, out lblStudentCount);
        mainContainer.Controls.Add(cardStudents, 0, 0);

        cardAttendance = CreateKpiCard("Bugünkü Devamsızlık", "0", AppTheme.CardAttendance, out lblAttendanceCount);
        mainContainer.Controls.Add(cardAttendance, 1, 0);

        cardFees = CreateKpiCard("Ödenmemiş Borç", "₺0", AppTheme.CardFees, out lblFeesAmount);
        mainContainer.Controls.Add(cardFees, 2, 0);

        cardExams = CreateKpiCard("Bu Hafta Sınav", "0", AppTheme.CardExams, out lblExamCount);
        mainContainer.Controls.Add(cardExams, 3, 0);

        // Charts Row
        var chartAttendancePanel = CreateChartPanel("Son 7 Gün Devamsızlık", out chartAttendance);
        mainContainer.Controls.Add(chartAttendancePanel, 0, 1);
        mainContainer.SetColumnSpan(chartAttendancePanel, 2);

        var chartFeesPanel = CreateChartPanel("Ödeme Durumu", out chartFees);
        mainContainer.Controls.Add(chartFeesPanel, 2, 1);
        mainContainer.SetColumnSpan(chartFeesPanel, 2);

        // Lists Row
        var listAbsentPanel = CreateListPanel("Bugün Devamsız Olanlar", out gridAbsent);
        mainContainer.Controls.Add(listAbsentPanel, 0, 2);
        mainContainer.SetColumnSpan(listAbsentPanel, 2);

        var listPaymentsPanel = CreateListPanel("Yaklaşan Ödemeler", out gridPayments);
        mainContainer.Controls.Add(listPaymentsPanel, 2, 2);

        var listExamsPanel = CreateListPanel("Bu Hafta Sınavları", out gridExams);
        mainContainer.Controls.Add(listExamsPanel, 3, 2);

        this.Controls.Add(mainContainer);

        this.Load += DashboardForm_Load;
        this.ResumeLayout(false);
    }

    private Panel CreateKpiCard(string title, string value, Color color, out Label valueLabel)
    {
        var panel = new Panel
        {
            Margin = new Padding(8),
            Dock = DockStyle.Fill,
            BackColor = color
        };
        panel.Paint += (s, e) => PaintRoundedPanel(s as Panel, e, color, 12);

        var lblTitle = new Label
        {
            Text = title,
            ForeColor = AppTheme.GetContrastingTextColor(color),
            Font = new Font("Segoe UI", 10),
            Location = new Point(20, 20),
            AutoSize = true
        };
        panel.Controls.Add(lblTitle);

        valueLabel = new Label
        {
            Text = value,
            ForeColor = AppTheme.GetContrastingTextColor(color),
            Font = new Font("Segoe UI", 28, FontStyle.Bold),
            Location = new Point(20, 50),
            AutoSize = true
        };
        panel.Controls.Add(valueLabel);

        return panel;
    }


    private Panel CreateChartPanel(string title, out ChartControl chart)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8),
            BackColor = Color.White,
            Padding = new Padding(10)
        };

        var lblTitle = new Label
        {
            Text = title,
            Font = new Font("Segoe UI Semibold", 11),
            ForeColor = AppTheme.TextPrimary,
            Dock = DockStyle.Top,
            Height = 30
        };
        panel.Controls.Add(lblTitle);

        chart = new ChartControl
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White
        };
        panel.Controls.Add(chart);
        chart.BringToFront();

        return panel;
    }

    private Panel CreateListPanel(string title, out GridControl grid)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8),
            BackColor = Color.White,
            Padding = new Padding(10)
        };

        var lblTitle = new Label
        {
            Text = title,
            Font = new Font("Segoe UI Semibold", 10),
            ForeColor = AppTheme.TextPrimary,
            Dock = DockStyle.Top,
            Height = 25
        };
        panel.Controls.Add(lblTitle);

        grid = new GridControl
        {
            Dock = DockStyle.Fill
        };
        var view = new GridView(grid)
        {
            OptionsView = { ShowGroupPanel = false, ShowIndicator = false },
            OptionsSelection = { EnableAppearanceFocusedRow = true }
        };
        view.Appearance.Row.BackColor = Color.White;
        view.Appearance.EvenRow.BackColor = AppTheme.GridRowAlternate;
        view.OptionsView.EnableAppearanceEvenRow = true;
        grid.MainView = view;

        panel.Controls.Add(grid);
        grid.BringToFront();

        return panel;
    }

    private void PaintRoundedPanel(Panel? panel, PaintEventArgs e, Color color, int radius)
    {
        if (panel == null) return;
        
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = CreateRoundedRectangle(new Rectangle(0, 0, panel.Width - 1, panel.Height - 1), radius);
        using var brush = new SolidBrush(color);
        e.Graphics.FillPath(brush, path);
    }

    private GraphicsPath CreateRoundedRectangle(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90);
        path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90);
        path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
        path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
        path.CloseFigure();
        return path;
    }

    private async void DashboardForm_Load(object? sender, EventArgs e)
    {
        await LoadDataAsync();
    }

    public async void RefreshData()
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        try
        {
            // Load KPI stats
            var stats = await _dashboardService.GetDashboardStatsAsync();
            lblStudentCount.Text = stats.TotalStudents.ToString();
            lblAttendanceCount.Text = stats.TodayAbsenceCount.ToString();
            lblFeesAmount.Text = $"₺{stats.TotalUnpaidFees:N0}";
            lblExamCount.Text = stats.ThisWeekExamCount.ToString();

            // Load attendance chart
            await LoadAttendanceChartAsync();

            // Load fee status chart
            await LoadFeeStatusChartAsync();

            // Load lists
            await LoadAbsentListAsync();
            await LoadPaymentsListAsync();
            await LoadExamsListAsync();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Veri yüklenirken hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task LoadAttendanceChartAsync()
    {
        var data = await _dashboardService.GetAttendanceChartDataAsync(7);
        
        chartAttendance.Series.Clear();
        
        var seriesAbsent = new Series("Devamsız", ViewType.Bar);
        seriesAbsent.View.Color = AppTheme.Danger;
        
        foreach (var item in data)
        {
            seriesAbsent.Points.Add(new SeriesPoint(item.Date.ToString("dd/MM"), item.AbsentCount));
        }
        
        chartAttendance.Series.Add(seriesAbsent);
    }

    private async Task LoadFeeStatusChartAsync()
    {
        var data = await _dashboardService.GetFeeStatusChartDataAsync();
        
        chartFees.Series.Clear();
        
        var series = new Series("Durum", ViewType.Pie);
        
        foreach (var item in data)
        {
            var point = new SeriesPoint(item.Status, item.Amount);
            series.Points.Add(point);
        }
        
        chartFees.Series.Add(series);
    }

    private async Task LoadAbsentListAsync()
    {
        var data = await _dashboardService.GetTodayAbsentStudentsAsync();
        gridAbsent.DataSource = data.ToList();
        
        var view = gridAbsent.MainView as GridView;
        if (view != null)
        {
            view.PopulateColumns();
            view.Columns["StudentId"].Visible = false;
            if (view.Columns["StudentName"] != null) view.Columns["StudentName"].Caption = "Öğrenci";
            if (view.Columns["ClassName"] != null) view.Columns["ClassName"].Caption = "Sınıf";
            if (view.Columns["IsExcused"] != null) view.Columns["IsExcused"].Caption = "İzinli";
        }
    }

    private async Task LoadPaymentsListAsync()
    {
        var data = await _dashboardService.GetUpcomingPaymentsAsync(7);
        gridPayments.DataSource = data.ToList();
        
        var view = gridPayments.MainView as GridView;
        if (view != null)
        {
            view.PopulateColumns();
            view.Columns["FeeId"].Visible = false;
            view.Columns["StudentId"].Visible = false;
            if (view.Columns["StudentName"] != null) view.Columns["StudentName"].Caption = "Öğrenci";
            if (view.Columns["RemainingAmount"] != null) 
            {
                view.Columns["RemainingAmount"].Caption = "Borç";
                view.Columns["RemainingAmount"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                view.Columns["RemainingAmount"].DisplayFormat.FormatString = "c0";
            }
            if (view.Columns["DueDate"] != null) view.Columns["DueDate"].Caption = "Son Tarih";
            if (view.Columns["DaysUntilDue"] != null) view.Columns["DaysUntilDue"].Visible = false;
            if (view.Columns["Period"] != null) view.Columns["Period"].Visible = false;
        }
    }

    private async Task LoadExamsListAsync()
    {
        var data = await _dashboardService.GetUpcomingExamsAsync(7);
        gridExams.DataSource = data.ToList();
        
        var view = gridExams.MainView as GridView;
        if (view != null)
        {
            view.PopulateColumns();
            view.Columns["ExamId"].Visible = false;
            if (view.Columns["ExamName"] != null) view.Columns["ExamName"].Caption = "Sınav";
            if (view.Columns["CourseName"] != null) view.Columns["CourseName"].Caption = "Ders";
            if (view.Columns["ClassName"] != null) view.Columns["ClassName"].Caption = "Sınıf";
            if (view.Columns["ExamDate"] != null) view.Columns["ExamDate"].Caption = "Tarih";
            if (view.Columns["ExamType"] != null) view.Columns["ExamType"].Visible = false;
        }
    }
}
