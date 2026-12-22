using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Columns;
using Microsoft.EntityFrameworkCore;
using SchoolAutomation.BLL.Interfaces;
using SchoolAutomation.Common.Theme;
using SchoolAutomation.DAL.Repositories;
using SchoolAutomation.Entities.DTOs;

namespace SchoolAutomation.UI.Forms.Attendance;

/// <summary>
/// Daily attendance entry form
/// </summary>
public partial class AttendanceForm : XtraForm
{
    private readonly IAttendanceService _attendanceService;
    private readonly IUnitOfWork _unitOfWork;

    private ComboBoxEdit cmbClass = null!;
    private DateEdit dtDate = null!;
    private GridControl gridStudents = null!;
    private GridView gridView = null!;
    private List<AttendanceEntryDto> _attendanceList = new();
    private bool _isLoading = false;

    public AttendanceForm(IAttendanceService attendanceService, IUnitOfWork unitOfWork)
    {
        _attendanceService = attendanceService;
        _unitOfWork = unitOfWork;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "📋 Yoklama Al";
        this.BackColor = AppTheme.Surface;

        // Filter panel
        var filterPanel = new PanelControl { Dock = DockStyle.Top, Height = 70, BackColor = Color.White, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(10) };

        flow.Controls.Add(new LabelControl { Text = "Tarih:", Margin = new Padding(5, 12, 5, 0), Appearance = { Font = new Font("Segoe UI", 10) } });
        dtDate = new DateEdit { EditValue = DateTime.Today, Width = 120, Margin = new Padding(0, 8, 20, 0) };
        dtDate.EditValueChanged += async (s, e) => { if (!_isLoading) await LoadAttendanceAsync(); };
        flow.Controls.Add(dtDate);

        flow.Controls.Add(new LabelControl { Text = "Sınıf:", Margin = new Padding(5, 12, 5, 0), Appearance = { Font = new Font("Segoe UI", 10) } });
        cmbClass = new ComboBoxEdit { Width = 150, Margin = new Padding(0, 8, 20, 0) };
        cmbClass.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        cmbClass.SelectedIndexChanged += async (s, e) => { if (!_isLoading) await LoadAttendanceAsync(); };
        flow.Controls.Add(cmbClass);

        var btnSave = new SimpleButton { Text = "💾 Kaydet", Size = new Size(100, 35), Margin = new Padding(20, 8, 5, 0), Appearance = { BackColor = AppTheme.Accent, ForeColor = Color.White } };
        btnSave.Click += async (s, e) => await SaveAttendanceAsync();
        flow.Controls.Add(btnSave);

        var btnMarkAllPresent = new SimpleButton { Text = "✅ Hepsini Geldi Yap", Size = new Size(140, 35), Margin = new Padding(5, 8, 5, 0), Appearance = { BackColor = AppTheme.Success, ForeColor = Color.White } };
        btnMarkAllPresent.Click += (s, e) => MarkAll(true);
        flow.Controls.Add(btnMarkAllPresent);

        filterPanel.Controls.Add(flow);
        this.Controls.Add(filterPanel);

        // Grid panel
        var gridPanel = new PanelControl { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        gridStudents = new GridControl { Dock = DockStyle.Fill };
        gridView = new GridView(gridStudents)
        {
            OptionsView = { ShowGroupPanel = false, ShowIndicator = false, ColumnAutoWidth = true },
            OptionsSelection = { EnableAppearanceFocusedRow = true }
        };
        gridView.Appearance.EvenRow.BackColor = AppTheme.GridRowAlternate;
        gridView.OptionsView.EnableAppearanceEvenRow = true;
        gridStudents.MainView = gridView;
        gridPanel.Controls.Add(gridStudents);
        this.Controls.Add(gridPanel);
        gridPanel.BringToFront();

        this.Load += async (s, e) =>
        {
            _isLoading = true;
            try
            {
                await LoadClassesAsync();
                await LoadAttendanceAsync();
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
        cmbClass.Properties.Items.Add(new ClassItem { ClassId = 0, Name = "-- Sınıf Seçin --" });
        foreach (var c in classes) cmbClass.Properties.Items.Add(new ClassItem { ClassId = c.ClassId, Name = c.Name });
        cmbClass.SelectedIndex = 0;
    }

    private async Task LoadAttendanceAsync()
    {
        if (cmbClass.SelectedItem is not ClassItem item || item.ClassId == 0) return;

        var date = (DateTime)(dtDate.EditValue ?? DateTime.Today);
        _attendanceList = (await _attendanceService.GetAttendanceByClassAsync(item.ClassId, date, true)).ToList();
        
        if (!_attendanceList.Any())
        {
            // Load students for new attendance
            var students = await _unitOfWork.Students.Query()
                .Where(s => s.ClassId == item.ClassId && s.Status == "Active")
                .OrderBy(s => s.Surname).ThenBy(s => s.Name)
                .Select(s => new AttendanceEntryDto { StudentId = s.StudentId, StudentName = s.FullName, IsPresent = true, IsExcused = false })
                .ToListAsync();
            _attendanceList = students;
        }

        gridStudents.DataSource = _attendanceList;
        ConfigureColumns();
    }

    private void ConfigureColumns()
    {
        gridView.PopulateColumns();
        gridView.Columns["StudentId"].Visible = false;
        gridView.Columns["AttendanceId"].Visible = false;
        
        if (gridView.Columns["StudentName"] != null) { gridView.Columns["StudentName"].Caption = "Öğrenci"; gridView.Columns["StudentName"].OptionsColumn.AllowEdit = false; }
        if (gridView.Columns["IsPresent"] != null) { gridView.Columns["IsPresent"].Caption = "Geldi"; gridView.Columns["IsPresent"].Width = 60; }
        if (gridView.Columns["IsExcused"] != null) { gridView.Columns["IsExcused"].Caption = "İzinli"; gridView.Columns["IsExcused"].Width = 60; }
        if (gridView.Columns["Notes"] != null) { gridView.Columns["Notes"].Caption = "Not"; }
    }

    private void MarkAll(bool present)
    {
        foreach (var item in _attendanceList) item.IsPresent = present;
        gridView.RefreshData();
    }

    private async Task SaveAttendanceAsync()
    {
        if (cmbClass.SelectedItem is not ClassItem item || item.ClassId == 0)
        {
            XtraMessageBox.Show("Lütfen sınıf seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var date = (DateTime)(dtDate.EditValue ?? DateTime.Today);
        var result = await _attendanceService.SaveAttendanceAsync(item.ClassId, date, _attendanceList);

        if (result.Success)
            XtraMessageBox.Show("Yoklama kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        else
            XtraMessageBox.Show(result.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private class ClassItem { public int ClassId { get; set; } public string Name { get; set; } = ""; public override string ToString() => Name; }
}
