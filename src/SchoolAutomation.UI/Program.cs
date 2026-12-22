using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SchoolAutomation.AI.Configuration;
using SchoolAutomation.AI.Interfaces;
using SchoolAutomation.AI.Services;
using SchoolAutomation.BLL.Interfaces;
using SchoolAutomation.BLL.Services;
using SchoolAutomation.DAL.Context;
using SchoolAutomation.DAL.Repositories;
using SchoolAutomation.UI.Forms;
using SchoolAutomation.UI.Forms.Teachers;
using SchoolAutomation.UI.Forms.Classes;
using SchoolAutomation.UI.Forms.Courses;
using SchoolAutomation.UI.Forms.Attendance;
using SchoolAutomation.UI.Forms.Exams;
using SchoolAutomation.UI.Forms.Fees;
using SchoolAutomation.UI.Forms.Parents;
using SchoolAutomation.UI.Forms.Reports;
using SchoolAutomation.UI.Forms.Settings;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.XtraEditors;

namespace SchoolAutomation.UI;

internal static class Program
{
    public static IServiceProvider ServiceProvider { get; private set; } = null!;
    public static UserSession? CurrentSession { get; set; }

    [STAThread]
    static void Main()
    {
        // DevExpress settings
        DevExpress.Utils.AppearanceObject.DefaultFont = new System.Drawing.Font("Segoe UI", 9.5f);
        WindowsFormsSettings.SetDPIAware();
        WindowsFormsSettings.EnableFormSkins();
        WindowsFormsSettings.TouchUIMode = DevExpress.LookAndFeel.TouchUIMode.False;
        
        // Apply theme
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.Office2019Colorful);
        
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        // Configure DI Container
        var services = new ServiceCollection();
        ConfigureServices(services);
        ServiceProvider = services.BuildServiceProvider();

        // Ensure database is created
        using (var scope = ServiceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<SchoolDbContext>();
            context.Database.EnsureCreated();
        }

        // Show login form
        using var loginForm = ServiceProvider.GetRequiredService<LoginForm>();
        if (loginForm.ShowDialog() == DialogResult.OK && CurrentSession != null)
        {
            // Show main form
            Application.Run(ServiceProvider.GetRequiredService<MainRibbonForm>());
        }
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        // Load configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .Build();

        // Database Context
        services.AddDbContext<SchoolDbContext>(options =>
            options.UseSqlServer(
                "Server=(localdb)\\mssqllocaldb;Database=SchoolAutomationDB;Trusted_Connection=True;MultipleActiveResultSets=true",
                b => b.MigrationsAssembly("SchoolAutomation.DAL")));

        // Repositories
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        // Services
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<IStudentRiskService, StudentRiskService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAttendanceService, AttendanceService>();
        services.AddScoped<IFeeService, FeeService>();
        services.AddScoped<IDashboardService, DashboardService>();
        
        // AI Services
        services.Configure<AiSettings>(configuration.GetSection("AiSettings"));
        services.AddHttpClient<IAiTextService, GroqAiTextService>();
        services.AddScoped<IParentMessageService, ParentMessageService>();
        services.AddScoped<IAiInsightService, AiInsightService>();

        // Main Forms
        services.AddTransient<LoginForm>();
        services.AddTransient<MainRibbonForm>();
        services.AddTransient<DashboardForm>();

        // Student Module
        services.AddTransient<StudentListForm>();
        services.AddTransient<StudentEditForm>();

        // Teacher Module
        services.AddTransient<TeacherListForm>();
        services.AddTransient<TeacherEditForm>();

        // Class Module
        services.AddTransient<ClassListForm>();

        // Course Module
        services.AddTransient<CourseListForm>();

        // Attendance Module
        services.AddTransient<AttendanceForm>();

        // Exam & Grade Module
        services.AddTransient<ExamListForm>();
        services.AddTransient<ExamEditForm>();
        services.AddTransient<GradeEntryForm>();

        // Fee & Payment Module
        services.AddTransient<FeeListForm>();
        services.AddTransient<FeeEditForm>();
        services.AddTransient<PaymentForm>();

        // Parent Module
        services.AddTransient<ParentListForm>();

        // Settings Module
        services.AddTransient<UserListForm>();

        // Reports Module
        services.AddTransient<GeneralReportForm>();
    }
}

/// <summary>
/// Current user session holder
/// </summary>
public class UserSession
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public List<string> Permissions { get; set; } = new();

    public bool HasPermission(string permissionKey)
    {
        return Permissions.Contains(permissionKey);
    }
}
