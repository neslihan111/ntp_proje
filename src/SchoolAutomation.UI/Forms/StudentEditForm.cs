using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraTab;
using Microsoft.EntityFrameworkCore;
using SchoolAutomation.BLL.Interfaces;
using SchoolAutomation.Common.Localization;
using SchoolAutomation.Common.Theme;
using SchoolAutomation.DAL.Repositories;
using SchoolAutomation.Entities.DTOs;
using SchoolAutomation.Entities.Models;
using System.Drawing.Drawing2D;

namespace SchoolAutomation.UI.Forms;

/// <summary>
/// Student edit form with XtraTabControl for organized data entry
/// </summary>
public partial class StudentEditForm : XtraForm
{
    private readonly IStudentService _studentService;
    private readonly IStudentRiskService _riskService;
    private readonly IParentMessageService _parentMessageService;
    private readonly IAiInsightService _aiInsightService;
    private readonly IUnitOfWork _unitOfWork;

    public int? StudentId { get; set; }
    private Student? _student;

    // Tab control
    private XtraTabControl tabControl = null!;

    // General tab controls
    private TextEdit txtTcNo = null!;
    private TextEdit txtStudentNumber = null!;
    private TextEdit txtName = null!;
    private TextEdit txtSurname = null!;
    private DateEdit dtBirthDate = null!;
    private ComboBoxEdit cmbGender = null!;
    private ComboBoxEdit cmbClass = null!;
    private ComboBoxEdit cmbStatus = null!;
    private DateEdit dtEnrollmentDate = null!;

    // Contact tab controls
    private TextEdit txtPhone = null!;
    private TextEdit txtEmail = null!;
    private MemoEdit txtAddress = null!;

    // Notes tab
    private MemoEdit txtNotes = null!;

    // Risk Analysis tab controls
    private ProgressBarControl progressRisk = null!;
    private LabelControl lblRiskLevel = null!;
    private ListBoxControl lstRiskReasons = null!;
    private ChartControl chartGradeTrend = null!;

    // AI Parent Message tab controls
    private TextEdit txtAiSubject = null!;
    private MemoEdit txtAiMessageBody = null!;
    private SimpleButton btnGenerateAi = null!;
    private SimpleButton btnCopyToClipboard = null!;

    // Buttons
    private SimpleButton btnSave = null!;
    private SimpleButton btnCancel = null!;

    public StudentEditForm(IStudentService studentService, IStudentRiskService riskService, IParentMessageService parentMessageService, IAiInsightService aiInsightService, IUnitOfWork unitOfWork)
    {
        _studentService = studentService;
        _riskService = riskService;
        _parentMessageService = parentMessageService;
        _aiInsightService = aiInsightService;
        _unitOfWork = unitOfWork;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.SuspendLayout();

        this.Text = StudentId.HasValue && StudentId.Value > 0 
            ? LocalizationHelper.Strings.StudentEdit 
            : LocalizationHelper.Strings.StudentNew;
        this.Size = new Size(650, 550);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.BackColor = AppTheme.Surface;

        // Tab Control
        tabControl = new XtraTabControl
        {
            Dock = DockStyle.Top,
            Height = 430
        };

        // Tab 1: General Info
        var tabGeneral = new XtraTabPage { Text = "📋 " + LocalizationHelper.Strings.TabGeneral };
        CreateGeneralTab(tabGeneral);
        tabControl.TabPages.Add(tabGeneral);

        // Tab 2: Contact
        var tabContact = new XtraTabPage { Text = "📞 " + LocalizationHelper.Strings.TabContact };
        CreateContactTab(tabContact);
        tabControl.TabPages.Add(tabContact);

        // Tab 3: Notes
        var tabNotes = new XtraTabPage { Text = "📝 Notlar" };
        CreateNotesTab(tabNotes);
        tabControl.TabPages.Add(tabNotes);

        // Tab 4: Risk Analysis (only for existing students)
        var tabRisk = new XtraTabPage { Text = "📊 " + LocalizationHelper.Strings.TabRiskAnalysis };
        CreateRiskAnalysisTab(tabRisk);
        tabControl.TabPages.Add(tabRisk);

        // Tab 5: AI Parent Message (only for existing students)
        var tabParentMessage = new XtraTabPage { Text = "📧 " + LocalizationHelper.Strings.AiTabParentMessage };
        CreateParentMessageTab(tabParentMessage);
        tabControl.TabPages.Add(tabParentMessage);

        this.Controls.Add(tabControl);

        // Button panel
        var buttonPanel = new PanelControl
        {
            Dock = DockStyle.Bottom,
            Height = 60,
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
            BackColor = Color.White
        };

        btnSave = new SimpleButton
        {
            Text = "💾 " + LocalizationHelper.Strings.ActionSave,
            Size = new Size(120, 40),
            Location = new Point(400, 10),
            Appearance = { 
                BackColor = AppTheme.Accent, 
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 10)
            }
        };
        btnSave.Click += BtnSave_Click;
        buttonPanel.Controls.Add(btnSave);

        btnCancel = new SimpleButton
        {
            Text = LocalizationHelper.Strings.ActionCancel,
            Size = new Size(100, 40),
            Location = new Point(530, 10),
            Appearance = { 
                BackColor = AppTheme.Secondary, 
                ForeColor = AppTheme.TextPrimary,
                Font = new Font("Segoe UI", 10)
            }
        };
        btnCancel.Click += (s, e) => this.Close();
        buttonPanel.Controls.Add(btnCancel);

        this.Controls.Add(buttonPanel);

        this.Load += StudentEditForm_Load;
        this.ResumeLayout(false);
    }

    private void CreateGeneralTab(XtraTabPage tab)
    {
        tab.BackColor = Color.White;
        var layout = CreateFormLayout(tab);

        int row = 0;

        // TC No
        layout.Controls.Add(CreateLabel(LocalizationHelper.Strings.StudentTcNo + " *"), 0, row);
        txtTcNo = CreateTextEdit();
        txtTcNo.Properties.MaxLength = 11;
        txtTcNo.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Simple;
        txtTcNo.Properties.Mask.EditMask = "00000000000";
        layout.Controls.Add(txtTcNo, 1, row++);

        // Student Number
        layout.Controls.Add(CreateLabel(LocalizationHelper.Strings.StudentNumber), 0, row);
        txtStudentNumber = CreateTextEdit();
        layout.Controls.Add(txtStudentNumber, 1, row++);

        // Name
        layout.Controls.Add(CreateLabel(LocalizationHelper.Strings.StudentName + " *"), 0, row);
        txtName = CreateTextEdit();
        layout.Controls.Add(txtName, 1, row++);

        // Surname
        layout.Controls.Add(CreateLabel(LocalizationHelper.Strings.StudentSurname + " *"), 0, row);
        txtSurname = CreateTextEdit();
        layout.Controls.Add(txtSurname, 1, row++);

        // Birth Date
        layout.Controls.Add(CreateLabel(LocalizationHelper.Strings.StudentBirthDate), 0, row);
        dtBirthDate = new DateEdit
        {
            Width = 200,
            Properties = { DisplayFormat = { FormatString = "dd.MM.yyyy", FormatType = DevExpress.Utils.FormatType.DateTime } }
        };
        layout.Controls.Add(dtBirthDate, 1, row++);

        // Gender
        layout.Controls.Add(CreateLabel(LocalizationHelper.Strings.StudentGender), 0, row);
        cmbGender = CreateComboBox();
        cmbGender.Properties.Items.AddRange(new[] { "", LocalizationHelper.Strings.GenderMale, LocalizationHelper.Strings.GenderFemale });
        layout.Controls.Add(cmbGender, 1, row++);

        // Class
        layout.Controls.Add(CreateLabel(LocalizationHelper.Strings.StudentClass), 0, row);
        cmbClass = CreateComboBox();
        layout.Controls.Add(cmbClass, 1, row++);

        // Status
        layout.Controls.Add(CreateLabel(LocalizationHelper.Strings.StudentStatus), 0, row);
        cmbStatus = CreateComboBox();
        cmbStatus.Properties.Items.AddRange(new[] { "Active", "Inactive", "Graduated", "Transferred" });
        cmbStatus.SelectedIndex = 0;
        layout.Controls.Add(cmbStatus, 1, row++);

        // Enrollment Date
        layout.Controls.Add(CreateLabel(LocalizationHelper.Strings.StudentEnrollmentDate), 0, row);
        dtEnrollmentDate = new DateEdit
        {
            Width = 200,
            EditValue = DateTime.Today,
            Properties = { DisplayFormat = { FormatString = "dd.MM.yyyy", FormatType = DevExpress.Utils.FormatType.DateTime } }
        };
        layout.Controls.Add(dtEnrollmentDate, 1, row++);

        tab.Controls.Add(layout);
    }

    private void CreateContactTab(XtraTabPage tab)
    {
        tab.BackColor = Color.White;
        var layout = CreateFormLayout(tab);

        int row = 0;

        // Phone
        layout.Controls.Add(CreateLabel(LocalizationHelper.Strings.StudentPhone), 0, row);
        txtPhone = CreateTextEdit();
        txtPhone.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Simple;
        txtPhone.Properties.Mask.EditMask = "(000) 000-0000";
        layout.Controls.Add(txtPhone, 1, row++);

        // Email
        layout.Controls.Add(CreateLabel(LocalizationHelper.Strings.StudentEmail), 0, row);
        txtEmail = CreateTextEdit();
        layout.Controls.Add(txtEmail, 1, row++);

        // Address
        layout.Controls.Add(CreateLabel(LocalizationHelper.Strings.StudentAddress), 0, row);
        txtAddress = new MemoEdit
        {
            Width = 350,
            Height = 100
        };
        layout.Controls.Add(txtAddress, 1, row++);

        tab.Controls.Add(layout);
    }

    private void CreateNotesTab(XtraTabPage tab)
    {
        tab.BackColor = Color.White;

        txtNotes = new MemoEdit
        {
            Dock = DockStyle.Fill,
            Properties = { 
                NullValuePrompt = "Öğrenci hakkında notlar...",
                NullValuePromptShowForEmptyValue = true
            },
            Margin = new Padding(20)
        };
        tab.Controls.Add(txtNotes);
    }

    private TableLayoutPanel CreateFormLayout(XtraTabPage tab)
    {
        return new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 12,
            Padding = new Padding(20),
            ColumnStyles = {
                new ColumnStyle(SizeType.Absolute, 150),
                new ColumnStyle(SizeType.Percent, 100)
            }
        };
    }

    private LabelControl CreateLabel(string text)
    {
        return new LabelControl
        {
            Text = text,
            Appearance = { Font = new Font("Segoe UI", 9.5f), ForeColor = AppTheme.TextPrimary },
            Margin = new Padding(0, 8, 10, 0)
        };
    }

    private TextEdit CreateTextEdit()
    {
        return new TextEdit
        {
            Width = 350,
            Properties = { Appearance = { BackColor = AppTheme.Surface } }
        };
    }

    private ComboBoxEdit CreateComboBox()
    {
        return new ComboBoxEdit
        {
            Width = 200,
            Properties = { TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor }
        };
    }

    private async void StudentEditForm_Load(object? sender, EventArgs e)
    {
        await LoadClassesAsync();

        if (StudentId.HasValue && StudentId.Value > 0)
        {
            await LoadStudentAsync();
            this.Text = LocalizationHelper.Strings.StudentEdit + " - " + _student?.FullName;
        }
    }

    private async Task LoadClassesAsync()
    {
        var classes = await _unitOfWork.Classes.Query()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Grade)
            .ThenBy(c => c.Section)
            .ToListAsync();

        cmbClass.Properties.Items.Add(new ClassItem { ClassId = null, Name = "(Seçiniz)" });
        foreach (var c in classes)
        {
            cmbClass.Properties.Items.Add(new ClassItem { ClassId = c.ClassId, Name = c.Name });
        }
        cmbClass.SelectedIndex = 0;
    }

    private async Task LoadStudentAsync()
    {
        if (!StudentId.HasValue) return;

        _student = await _studentService.GetStudentEntityByIdAsync(StudentId.Value);
        if (_student == null) return;

        txtTcNo.Text = _student.TcNo;
        txtStudentNumber.Text = _student.StudentNumber;
        txtName.Text = _student.Name;
        txtSurname.Text = _student.Surname;
        dtBirthDate.EditValue = _student.BirthDate;
        
        if (_student.Gender == "Erkek") cmbGender.SelectedIndex = 1;
        else if (_student.Gender == "Kız") cmbGender.SelectedIndex = 2;

        for (int i = 0; i < cmbClass.Properties.Items.Count; i++)
        {
            if (cmbClass.Properties.Items[i] is ClassItem item && item.ClassId == _student.ClassId)
            {
                cmbClass.SelectedIndex = i;
                break;
            }
        }

        cmbStatus.SelectedItem = _student.Status;
        dtEnrollmentDate.EditValue = _student.EnrollmentDate;
        txtPhone.Text = _student.Phone;
        txtEmail.Text = _student.Email;
        txtAddress.Text = _student.Address;
        txtNotes.Text = _student.Notes;

        // Load risk analysis data
        await LoadRiskDataAsync();
    }

    private async void BtnSave_Click(object? sender, EventArgs e)
    {
        // Validation
        if (string.IsNullOrWhiteSpace(txtTcNo.Text) || txtTcNo.Text.Length != 11)
        {
            XtraMessageBox.Show("Geçerli bir TC Kimlik Numarası giriniz.", LocalizationHelper.Strings.DialogWarning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTcNo.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            XtraMessageBox.Show("Ad alanı zorunludur.", LocalizationHelper.Strings.DialogWarning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtName.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtSurname.Text))
        {
            XtraMessageBox.Show("Soyad alanı zorunludur.", LocalizationHelper.Strings.DialogWarning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtSurname.Focus();
            return;
        }

        btnSave.Enabled = false;

        try
        {
            var dto = new StudentCreateDto
            {
                TcNo = txtTcNo.Text.Trim(),
                StudentNumber = txtStudentNumber.Text.Trim(),
                Name = txtName.Text.Trim(),
                Surname = txtSurname.Text.Trim(),
                BirthDate = dtBirthDate.EditValue as DateTime?,
                Gender = cmbGender.SelectedIndex switch { 1 => "Erkek", 2 => "Kız", _ => null },
                ClassId = (cmbClass.SelectedItem as ClassItem)?.ClassId,
                Status = cmbStatus.SelectedItem?.ToString() ?? "Active",
                EnrollmentDate = dtEnrollmentDate.EditValue as DateTime?,
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                Notes = txtNotes.Text.Trim()
            };

            if (StudentId.HasValue && StudentId.Value > 0)
            {
                var result = await _studentService.UpdateStudentAsync(StudentId.Value, dto);
                if (result.Success)
                {
                    XtraMessageBox.Show("Öğrenci bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    XtraMessageBox.Show(result.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                var result = await _studentService.CreateStudentAsync(dto);
                if (result.Success)
                {
                    XtraMessageBox.Show("Öğrenci başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    XtraMessageBox.Show(result.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnSave.Enabled = true;
        }
    }

    private class ClassItem
    {
        public int? ClassId { get; set; }
        public string Name { get; set; } = "";
        public override string ToString() => Name;
    }

    #region Risk Analysis Tab

    private void CreateRiskAnalysisTab(XtraTabPage tab)
    {
        tab.BackColor = Color.White;

        var mainLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(15),
            BackColor = Color.White
        };
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100)); // Risk score panel
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 120)); // Reasons panel
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // Chart panel

        // Row 1: Risk Score Panel
        var riskPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = AppTheme.Surface,
            Padding = new Padding(15),
            Margin = new Padding(0, 0, 0, 10)
        };

        var lblRiskTitle = new LabelControl
        {
            Text = "🎯 " + LocalizationHelper.Strings.RiskScore,
            Font = new Font("Segoe UI Semibold", 11),
            ForeColor = AppTheme.TextPrimary,
            Location = new Point(15, 10)
        };
        riskPanel.Controls.Add(lblRiskTitle);

        progressRisk = new ProgressBarControl
        {
            Location = new Point(15, 40),
            Size = new Size(400, 25),
            Properties = {
                Maximum = 100,
                Minimum = 0,
                ShowTitle = true,
                PercentView = true
            }
        };
        riskPanel.Controls.Add(progressRisk);

        lblRiskLevel = new LabelControl
        {
            Text = "",
            Font = new Font("Segoe UI Semibold", 12),
            Location = new Point(430, 40),
            AutoSizeMode = LabelAutoSizeMode.Default,
            Size = new Size(200, 25)
        };
        riskPanel.Controls.Add(lblRiskLevel);

        // Risk sonucuna göre öğretmene AI önerisi
        riskPanel.Controls.Add(CreateAiButton("AI Öğretmen Önerisi", new Point(430, 5),
            id => _aiInsightService.GetTeacherAdviceAsync(id)));

        mainLayout.Controls.Add(riskPanel, 0, 0);

        // Row 2: Risk Reasons Panel
        var reasonsPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = AppTheme.Surface,
            Padding = new Padding(15),
            Margin = new Padding(0, 0, 0, 10)
        };

        var lblReasonsTitle = new LabelControl
        {
            Text = "⚠️ " + LocalizationHelper.Strings.RiskReasons,
            Font = new Font("Segoe UI Semibold", 11),
            ForeColor = AppTheme.TextPrimary,
            Location = new Point(15, 5)
        };
        reasonsPanel.Controls.Add(lblReasonsTitle);

        lstRiskReasons = new ListBoxControl
        {
            Location = new Point(15, 30),
            Size = new Size(600, 75),
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        };
        lstRiskReasons.Appearance.BackColor = AppTheme.Surface;
        lstRiskReasons.Appearance.Font = new Font("Segoe UI", 10);
        reasonsPanel.Controls.Add(lstRiskReasons);

        mainLayout.Controls.Add(reasonsPanel, 0, 1);

        // Row 3: Grade Trend Chart
        var chartPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(10)
        };

        var lblChartTitle = new LabelControl
        {
            Text = "📈 " + LocalizationHelper.Strings.GradeTrend + " (Son 6 Ay)",
            Font = new Font("Segoe UI Semibold", 11),
            ForeColor = AppTheme.TextPrimary,
            Dock = DockStyle.Top,
            Height = 25
        };
        chartPanel.Controls.Add(lblChartTitle);

        chartGradeTrend = new ChartControl
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White
        };
        chartPanel.Controls.Add(chartGradeTrend);
        chartGradeTrend.BringToFront();

        mainLayout.Controls.Add(chartPanel, 0, 2);

        tab.Controls.Add(mainLayout);
    }

    private async Task LoadRiskDataAsync()
    {
        if (!StudentId.HasValue || StudentId.Value <= 0)
        {
            progressRisk.EditValue = 0;
            lblRiskLevel.Text = "Yeni öğrenci - veri yok";
            lblRiskLevel.ForeColor = AppTheme.TextSecondary;
            lstRiskReasons.Items.Add("ℹ️ Henüz yeterli veri bulunmuyor");
            return;
        }

        try
        {
            // Load risk assessment
            var risk = await _riskService.CalculateRiskAsync(StudentId.Value);

            // Update progress bar
            progressRisk.EditValue = risk.RiskScore;

            // Update risk level label with color
            lblRiskLevel.Text = risk.RiskLevel;
            lblRiskLevel.ForeColor = ColorTranslator.FromHtml(risk.RiskLevelColor);

            // Update reasons list
            lstRiskReasons.Items.Clear();
            foreach (var reason in risk.Reasons)
            {
                var text = $"{reason.Icon} {reason.Description}";
                if (reason.ScoreContribution > 0)
                    text += $" (+{reason.ScoreContribution} puan)";
                lstRiskReasons.Items.Add(text);
            }

            // Load grade trend chart
            var trendData = await _riskService.GetGradeTrendAsync(StudentId.Value, 6);
            LoadGradeTrendChart(trendData);
        }
        catch (Exception ex)
        {
            lstRiskReasons.Items.Add($"⚠️ Veri yüklenirken hata: {ex.Message}");
        }
    }

    private void LoadGradeTrendChart(List<GradeTrendDto> data)
    {
        chartGradeTrend.Series.Clear();

        if (data == null || data.Count == 0)
        {
            // Show empty message
            chartGradeTrend.Titles.Clear();
            chartGradeTrend.Titles.Add(new ChartTitle { Text = "Henüz sınav verisi bulunmuyor" });
            return;
        }

        // Student's grades series
        var studentSeries = new Series("Öğrenci Notu", ViewType.Line);
        studentSeries.View.Color = AppTheme.Accent;
        ((LineSeriesView)studentSeries.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.True;
        ((LineSeriesView)studentSeries.View).LineStyle.Thickness = 2;

        // Class average series
        var avgSeries = new Series("Sınıf Ortalaması", ViewType.Line);
        avgSeries.View.Color = AppTheme.Info;
        ((LineSeriesView)avgSeries.View).LineStyle.DashStyle = DevExpress.XtraCharts.DashStyle.Dash;

        foreach (var item in data)
        {
            var label = item.Date.ToString("dd/MM");
            studentSeries.Points.Add(new SeriesPoint(label, item.Score));
            avgSeries.Points.Add(new SeriesPoint(label, item.ClassAverage));
        }

        chartGradeTrend.Series.Add(studentSeries);
        chartGradeTrend.Series.Add(avgSeries);

        // Configure Y-axis
        var diagram = chartGradeTrend.Diagram as XYDiagram;
        if (diagram != null)
        {
            diagram.AxisY.WholeRange.Auto = false;
            diagram.AxisY.WholeRange.SetMinMaxValues(0, 100);
        }

        chartGradeTrend.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
    }

    #endregion

    #region AI Parent Message Tab

    private void CreateParentMessageTab(XtraTabPage tab)
    {
        tab.BackColor = Color.White;

        var mainLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(15),
            BackColor = Color.White
        };
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));  // Button row
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));  // Subject row
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // Message body
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));  // Copy button row

        // Row 1: Generate Button
        var buttonPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White
        };

        btnGenerateAi = new SimpleButton
        {
            Text = "🤖 " + LocalizationHelper.Strings.AiGenerateDraft,
            Size = new Size(180, 35),
            Location = new Point(0, 5),
            Appearance = {
                BackColor = Color.FromArgb(138, 43, 226), // Purple for AI
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 10)
            }
        };
        btnGenerateAi.Click += BtnGenerateAi_Click;
        buttonPanel.Controls.Add(btnGenerateAi);

        // Dönem sonu karne yorumu
        buttonPanel.Controls.Add(CreateAiButton("AI Karne Yorumu", new Point(195, 5),
            id => _aiInsightService.GetReportCardCommentAsync(id)));

        mainLayout.Controls.Add(buttonPanel, 0, 0);

        // Row 2: Subject
        var subjectPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White
        };

        var lblSubject = new LabelControl
        {
            Text = LocalizationHelper.Strings.AiMessageSubject + ":",
            Font = new Font("Segoe UI Semibold", 10),
            ForeColor = AppTheme.TextPrimary,
            Location = new Point(0, 10)
        };
        subjectPanel.Controls.Add(lblSubject);

        txtAiSubject = new TextEdit
        {
            Location = new Point(80, 5),
            Size = new Size(500, 30),
            Properties = {
                ReadOnly = true,
                Appearance = { BackColor = AppTheme.Surface }
            }
        };
        subjectPanel.Controls.Add(txtAiSubject);

        mainLayout.Controls.Add(subjectPanel, 0, 1);

        // Row 3: Message Body
        var bodyPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White
        };

        var lblBody = new LabelControl
        {
            Text = LocalizationHelper.Strings.AiMessageBody + ":",
            Font = new Font("Segoe UI Semibold", 10),
            ForeColor = AppTheme.TextPrimary,
            Dock = DockStyle.Top,
            Height = 25
        };
        bodyPanel.Controls.Add(lblBody);

        txtAiMessageBody = new MemoEdit
        {
            Dock = DockStyle.Fill,
            Properties = {
                NullValuePrompt = "AI ile taslak oluşturmak için butona tıklayın...",
                NullValuePromptShowForEmptyValue = true
            }
        };
        bodyPanel.Controls.Add(txtAiMessageBody);
        txtAiMessageBody.BringToFront();

        mainLayout.Controls.Add(bodyPanel, 0, 2);

        // Row 4: Copy Button
        var copyPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White
        };

        btnCopyToClipboard = new SimpleButton
        {
            Text = "📋 " + LocalizationHelper.Strings.AiCopyToClipboard,
            Size = new Size(160, 35),
            Location = new Point(0, 5),
            Appearance = {
                BackColor = AppTheme.Accent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10)
            },
            Enabled = false
        };
        btnCopyToClipboard.Click += (s, e) =>
        {
            if (!string.IsNullOrWhiteSpace(txtAiMessageBody.Text))
            {
                var fullMessage = $"Konu: {txtAiSubject.Text}\n\n{txtAiMessageBody.Text}";
                Clipboard.SetText(fullMessage);
                XtraMessageBox.Show(
                    LocalizationHelper.Strings.AiCopySuccess,
                    LocalizationHelper.Strings.DialogInfo,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        };
        copyPanel.Controls.Add(btnCopyToClipboard);

        mainLayout.Controls.Add(copyPanel, 0, 3);

        tab.Controls.Add(mainLayout);
    }

    private SimpleButton CreateAiButton(string text, Point location, Func<int, Task<AiTextResultDto>> request)
    {
        var button = new SimpleButton
        {
            Text = text,
            Size = new Size(155, 32),
            Location = location,
            Appearance = {
                BackColor = Color.FromArgb(138, 43, 226),
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9)
            }
        };
        button.Click += async (s, e) =>
        {
            if (StudentId is not int id || id <= 0)
            {
                XtraMessageBox.Show("Önce öğrenciyi kaydedin.", LocalizationHelper.Strings.DialogWarning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            await AiResultForm.RunAsync(this, button, $"{text} - {_student?.FullName}", () => request(id));
        };
        return button;
    }

    private async void BtnGenerateAi_Click(object? sender, EventArgs e)
    {
        if (!StudentId.HasValue || StudentId.Value <= 0)
        {
            XtraMessageBox.Show(
                "Önce öğrenciyi kaydedin.",
                LocalizationHelper.Strings.DialogWarning,
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        btnGenerateAi.Enabled = false;
        btnGenerateAi.Text = "⏳ " + LocalizationHelper.Strings.AiGenerating;
        txtAiSubject.Text = "";
        txtAiMessageBody.Text = "";
        btnCopyToClipboard.Enabled = false;

        try
        {
            var result = await _parentMessageService.GenerateMessageAsync(StudentId.Value);

            if (result.Success)
            {
                txtAiSubject.Text = result.Subject;
                txtAiMessageBody.Text = result.Body;
                btnCopyToClipboard.Enabled = true;

                XtraMessageBox.Show(
                    LocalizationHelper.Strings.AiGenerateSuccess,
                    LocalizationHelper.Strings.DialogInfo,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                XtraMessageBox.Show(
                    result.ErrorMessage ?? LocalizationHelper.Strings.AiGenerateError,
                    LocalizationHelper.Strings.DialogError,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(
                $"{LocalizationHelper.Strings.AiGenerateError}\n\n{ex.Message}",
                LocalizationHelper.Strings.DialogError,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            btnGenerateAi.Enabled = true;
            btnGenerateAi.Text = "🤖 " + LocalizationHelper.Strings.AiGenerateDraft;
        }
    }

    #endregion
}
