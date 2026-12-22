using DevExpress.XtraBars;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using Microsoft.Extensions.DependencyInjection;
using SchoolAutomation.Common.Localization;
using SchoolAutomation.Common.Theme;
using SchoolAutomation.UI.Forms.Teachers;
using SchoolAutomation.UI.Forms.Classes;
using SchoolAutomation.UI.Forms.Courses;
using SchoolAutomation.UI.Forms.Attendance;
using SchoolAutomation.UI.Forms.Exams;
using SchoolAutomation.UI.Forms.Fees;
using SchoolAutomation.UI.Forms.Parents;
using SchoolAutomation.UI.Forms.Reports;
using SchoolAutomation.UI.Forms.Settings;

namespace SchoolAutomation.UI.Forms;

/// <summary>
/// Main application form with Ribbon and Accordion navigation
/// </summary>
public partial class MainRibbonForm : RibbonForm
{
    private RibbonControl ribbon = null!;
    private AccordionControl accordionNav = null!;
    private PanelControl contentPanel = null!;
    private XtraForm? currentForm;

    public MainRibbonForm()
    {
        InitializeComponent();
        LoadDashboard();
    }

    private void InitializeComponent()
    {
        this.SuspendLayout();

        // Form settings
        this.Text = $"{LocalizationHelper.Strings.AppTitle} - {Program.CurrentSession?.FullName ?? ""}";
        this.Size = new Size(1400, 850);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.MinimumSize = new Size(1200, 700);
        this.BackColor = AppTheme.Background;

        // Ribbon Control
        ribbon = new RibbonControl();
        ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
        ribbon.ShowToolbarCustomizeItem = false;
        ribbon.ToolbarLocation = RibbonQuickAccessToolbarLocation.Hidden;
        
        // Ribbon Quick Actions Page
        var pageQuickActions = new RibbonPage { Text = "Hızlı İşlemler" };
        var groupActions = new RibbonPageGroup { Text = "İşlemler" };
        
        var btnNewStudent = new BarButtonItem { Caption = "Yeni Öğrenci", RibbonStyle = RibbonItemStyles.Large };
        btnNewStudent.ImageOptions.LargeImage = CreateRibbonIcon("\uE8FA");
        btnNewStudent.ItemClick += (s, e) => OpenStudentEdit(null);
        
        var btnAttendance = new BarButtonItem { Caption = "Yoklama Al", RibbonStyle = RibbonItemStyles.Large };
        btnAttendance.ImageOptions.LargeImage = CreateRibbonIcon("\uE9D5");
        btnAttendance.ItemClick += (s, e) => LoadAttendance();
        
        var btnPayment = new BarButtonItem { Caption = "Ödeme Al", RibbonStyle = RibbonItemStyles.Large };
        btnPayment.ImageOptions.LargeImage = CreateRibbonIcon("\uE8C7");
        btnPayment.ItemClick += (s, e) => LoadFees();
        
        var btnRefresh = new BarButtonItem { Caption = "Yenile", RibbonStyle = RibbonItemStyles.Large };
        btnRefresh.ImageOptions.LargeImage = CreateRibbonIcon("\uE72C");
        btnRefresh.ItemClick += (s, e) => RefreshCurrentForm();
        
        groupActions.ItemLinks.AddRange(new[] { btnNewStudent, btnAttendance, btnPayment, btnRefresh });
        pageQuickActions.Groups.Add(groupActions);
        
        ribbon.Pages.Add(pageQuickActions);
        this.Controls.Add(ribbon);
        this.Ribbon = ribbon;

        // Left navigation panel
        var leftPanel = new PanelControl
        {
            Dock = DockStyle.Left,
            Width = 220,
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
            BackColor = AppTheme.Primary
        };

        // Accordion navigation
        accordionNav = new AccordionControl
        {
            Dock = DockStyle.Fill,
            ViewType = AccordionControlViewType.HamburgerMenu
        };
        accordionNav.Appearance.AccordionControl.BackColor = AppTheme.Primary;
        accordionNav.Appearance.Group.Default.BackColor = AppTheme.Primary;
        accordionNav.Appearance.Group.Default.ForeColor = AppTheme.TextPrimary;
        accordionNav.Appearance.Item.Default.BackColor = AppTheme.Primary;
        accordionNav.Appearance.Item.Default.ForeColor = AppTheme.TextPrimary;
        accordionNav.Appearance.Item.Hovered.BackColor = AppTheme.Surface;
        accordionNav.Appearance.Item.Pressed.BackColor = AppTheme.Accent;
        accordionNav.Appearance.Item.Pressed.ForeColor = Color.White;

        // Navigation groups
        var groupMain = CreateAccordionGroup("🏠 Ana Menü");
        groupMain.Elements.Add(CreateNavItem("📊 Kontrol Paneli", "dashboard", () => LoadDashboard()));
        accordionNav.Elements.Add(groupMain);

        var groupStudents = CreateAccordionGroup("🎓 Öğrenci İşlemleri");
        groupStudents.Elements.Add(CreateNavItem("Öğrenci Listesi", "students", () => LoadStudentList()));
        groupStudents.Elements.Add(CreateNavItem("Yeni Öğrenci", "student_new", () => OpenStudentEdit(null)));
        groupStudents.Elements.Add(CreateNavItem("Veliler", "parents", () => LoadParents()));
        accordionNav.Elements.Add(groupStudents);

        var groupTeachers = CreateAccordionGroup("👨‍🏫 Öğretmen İşlemleri");
        groupTeachers.Elements.Add(CreateNavItem("Öğretmen Listesi", "teachers", () => LoadTeachers()));
        accordionNav.Elements.Add(groupTeachers);

        var groupEducation = CreateAccordionGroup("📚 Eğitim");
        groupEducation.Elements.Add(CreateNavItem("Sınıflar", "classes", () => LoadClasses()));
        groupEducation.Elements.Add(CreateNavItem("Dersler", "courses", () => LoadCourses()));
        accordionNav.Elements.Add(groupEducation);

        var groupTracking = CreateAccordionGroup("📋 Takip");
        groupTracking.Elements.Add(CreateNavItem("Yoklama", "attendance", () => LoadAttendance()));
        groupTracking.Elements.Add(CreateNavItem("Sınavlar", "exams", () => LoadExams()));
        accordionNav.Elements.Add(groupTracking);

        var groupFinance = CreateAccordionGroup("💰 Finansal");
        groupFinance.Elements.Add(CreateNavItem("Ücretler", "fees", () => LoadFees()));
        groupFinance.Elements.Add(CreateNavItem("Raporlar", "reports", () => LoadReports()));
        accordionNav.Elements.Add(groupFinance);

        var groupSettings = CreateAccordionGroup("⚙️ Sistem");
        groupSettings.Elements.Add(CreateNavItem("Kullanıcılar", "users", () => LoadUsers()));
        groupSettings.Elements.Add(CreateNavItem("Çıkış", "logout", () => Logout()));
        accordionNav.Elements.Add(groupSettings);

        leftPanel.Controls.Add(accordionNav);
        this.Controls.Add(leftPanel);

        // Content panel
        contentPanel = new PanelControl
        {
            Dock = DockStyle.Fill,
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
            BackColor = AppTheme.Surface,
            Padding = new Padding(10)
        };
        this.Controls.Add(contentPanel);
        contentPanel.BringToFront();

        this.ResumeLayout(false);
    }

    private AccordionControlElement CreateAccordionGroup(string text)
    {
        return new AccordionControlElement { Text = text, Style = ElementStyle.Group, Expanded = true };
    }

    private AccordionControlElement CreateNavItem(string text, string name, Action onClick)
    {
        var item = new AccordionControlElement { Text = text, Name = name, Style = ElementStyle.Item };
        item.Click += (s, e) => onClick();
        return item;
    }

    // Dashboard
    private void LoadDashboard()
    {
        var form = Program.ServiceProvider.GetRequiredService<DashboardForm>();
        LoadFormInPanel(form);
    }

    // Students
    private void LoadStudentList()
    {
        var form = Program.ServiceProvider.GetRequiredService<StudentListForm>();
        form.OnStudentEdit += (studentId) => OpenStudentEdit(studentId);
        LoadFormInPanel(form);
    }

    private void OpenStudentEdit(int? studentId)
    {
        var form = Program.ServiceProvider.GetRequiredService<StudentEditForm>();
        form.StudentId = studentId;
        form.FormClosed += (s, e) => { if (form.DialogResult == DialogResult.OK) LoadStudentList(); };
        form.ShowDialog(this);
    }

    // Teachers
    private void LoadTeachers()
    {
        var form = Program.ServiceProvider.GetRequiredService<TeacherListForm>();
        form.OnTeacherEdit += (teacherId) => OpenTeacherEdit(teacherId);
        LoadFormInPanel(form);
    }

    private void OpenTeacherEdit(int teacherId)
    {
        var form = Program.ServiceProvider.GetRequiredService<TeacherEditForm>();
        form.TeacherId = teacherId == 0 ? null : teacherId;
        form.FormClosed += (s, e) => { if (form.DialogResult == DialogResult.OK) LoadTeachers(); };
        form.ShowDialog(this);
    }

    // Classes
    private void LoadClasses()
    {
        var form = Program.ServiceProvider.GetRequiredService<ClassListForm>();
        LoadFormInPanel(form);
    }

    // Courses
    private void LoadCourses()
    {
        var form = Program.ServiceProvider.GetRequiredService<CourseListForm>();
        LoadFormInPanel(form);
    }

    // Attendance
    private void LoadAttendance()
    {
        var form = Program.ServiceProvider.GetRequiredService<AttendanceForm>();
        LoadFormInPanel(form);
    }

    // Exams
    private void LoadExams()
    {
        var form = Program.ServiceProvider.GetRequiredService<ExamListForm>();
        LoadFormInPanel(form);
    }

    // Fees
    private void LoadFees()
    {
        var form = Program.ServiceProvider.GetRequiredService<FeeListForm>();
        LoadFormInPanel(form);
    }

    // Parents
    private void LoadParents()
    {
        var form = Program.ServiceProvider.GetRequiredService<ParentListForm>();
        LoadFormInPanel(form);
    }

    // Users
    private void LoadUsers()
    {
        var form = Program.ServiceProvider.GetRequiredService<UserListForm>();
        LoadFormInPanel(form);
    }

    // Reports
    private void LoadReports()
    {
        var form = Program.ServiceProvider.GetRequiredService<GeneralReportForm>();
        LoadFormInPanel(form);
    }

    // Büyük ribbon düğmeleri için 32x32 ikon üretir (Windows'un Segoe MDL2 Assets ikon yazı tipi)
    private static Bitmap CreateRibbonIcon(string glyph)
    {
        var bitmap = new Bitmap(32, 32);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        using var font = new Font("Segoe MDL2 Assets", 24f, FontStyle.Regular, GraphicsUnit.Pixel);
        using var brush = new SolidBrush(Color.FromArgb(0, 90, 158));
        using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        graphics.DrawString(glyph, font, brush, new RectangleF(0, 0, 32, 32), format);
        return bitmap;
    }

    private void LoadFormInPanel(XtraForm form)
    {
        currentForm?.Close();
        currentForm?.Dispose();

        form.TopLevel = false;
        form.FormBorderStyle = FormBorderStyle.None;
        form.Dock = DockStyle.Fill;
        
        contentPanel.Controls.Clear();
        contentPanel.Controls.Add(form);
        
        currentForm = form;
        form.Show();
    }

    private void RefreshCurrentForm()
    {
        if (currentForm is DashboardForm dashboard) dashboard.RefreshData();
        else if (currentForm is StudentListForm studentList) studentList.RefreshData();
        else if (currentForm is TeacherListForm teacherList) _ = teacherList.LoadDataAsync();
        else if (currentForm is ClassListForm classList) _ = classList.LoadDataAsync();
        else if (currentForm is CourseListForm courseList) _ = courseList.LoadDataAsync();
        else if (currentForm is ExamListForm examList) _ = examList.LoadDataAsync();
        else if (currentForm is FeeListForm feeList) _ = feeList.LoadDataAsync();
        else if (currentForm is ParentListForm parentList) _ = parentList.LoadDataAsync();
        else if (currentForm is UserListForm userList) _ = userList.LoadDataAsync();
    }

    private void Logout()
    {
        if (XtraMessageBox.Show("Çıkış yapmak istediğinize emin misiniz?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            Program.CurrentSession = null;
            this.Close();
        }
    }
}
