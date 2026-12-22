using DevExpress.XtraEditors;
using SchoolAutomation.BLL.Interfaces;
using SchoolAutomation.Common.Localization;
using SchoolAutomation.Common.Theme;
using SchoolAutomation.Entities.DTOs;
using System.Drawing.Drawing2D;

namespace SchoolAutomation.UI.Forms;

/// <summary>
/// Login form with modern design
/// </summary>
public partial class LoginForm : XtraForm
{
    private readonly IAuthService _authService;

    // Controls
    private PanelControl mainPanel = null!;
    private LabelControl lblTitle = null!;
    private LabelControl lblSubtitle = null!;
    private TextEdit txtUsername = null!;
    private TextEdit txtPassword = null!;
    private SimpleButton btnLogin = null!;
    private LabelControl lblError = null!;
    private PictureEdit logoBox = null!;

    public LoginForm(IAuthService authService)
    {
        _authService = authService;
        InitializeComponent();
        ApplyTheme();
    }

    private void InitializeComponent()
    {
        this.SuspendLayout();

        // Form settings
        this.Text = LocalizationHelper.Strings.AppTitle;
        this.Size = new Size(450, 550);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.BackColor = AppTheme.Background;

        // Main panel with shadow effect
        mainPanel = new PanelControl
        {
            Size = new Size(380, 450),
            Location = new Point(35, 50),
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        };
        mainPanel.Paint += MainPanel_Paint;

        // Logo/Icon placeholder
        var logoPanel = new PanelControl
        {
            Size = new Size(80, 80),
            Location = new Point(150, 20),
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
            BackColor = AppTheme.Accent
        };
        logoPanel.Paint += LogoPanel_Paint;
        mainPanel.Controls.Add(logoPanel);

        // Title
        lblTitle = new LabelControl
        {
            Text = LocalizationHelper.Strings.AppTitle,
            Location = new Point(0, 120),
            Size = new Size(380, 30),
            AutoSizeMode = LabelAutoSizeMode.None,
            Appearance = { 
                Font = new Font("Segoe UI", 16, FontStyle.Bold), 
                ForeColor = AppTheme.TextPrimary,
                TextOptions = { HAlignment = DevExpress.Utils.HorzAlignment.Center }
            }
        };
        mainPanel.Controls.Add(lblTitle);

        // Subtitle
        lblSubtitle = new LabelControl
        {
            Text = "Yönetim Sistemi",
            Location = new Point(0, 155),
            Size = new Size(380, 20),
            AutoSizeMode = LabelAutoSizeMode.None,
            Appearance = { 
                Font = new Font("Segoe UI", 10), 
                ForeColor = AppTheme.TextSecondary,
                TextOptions = { HAlignment = DevExpress.Utils.HorzAlignment.Center }
            }
        };
        mainPanel.Controls.Add(lblSubtitle);

        // Username label
        var lblUsername = new LabelControl
        {
            Text = LocalizationHelper.Strings.LoginUsername,
            Location = new Point(40, 200),
            Appearance = { Font = new Font("Segoe UI", 9.5f), ForeColor = AppTheme.TextPrimary }
        };
        mainPanel.Controls.Add(lblUsername);

        // Username textbox
        txtUsername = new TextEdit
        {
            Location = new Point(40, 225),
            Size = new Size(300, 36),
            Properties = { 
                Appearance = { Font = new Font("Segoe UI", 11) },
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat
            }
        };
        txtUsername.Properties.Appearance.BackColor = AppTheme.Surface;
        mainPanel.Controls.Add(txtUsername);

        // Password label
        var lblPassword = new LabelControl
        {
            Text = LocalizationHelper.Strings.LoginPassword,
            Location = new Point(40, 275),
            Appearance = { Font = new Font("Segoe UI", 9.5f), ForeColor = AppTheme.TextPrimary }
        };
        mainPanel.Controls.Add(lblPassword);

        // Password textbox
        txtPassword = new TextEdit
        {
            Location = new Point(40, 300),
            Size = new Size(300, 36),
            Properties = { 
                Appearance = { Font = new Font("Segoe UI", 11) },
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat,
                UseSystemPasswordChar = true
            }
        };
        txtPassword.Properties.Appearance.BackColor = AppTheme.Surface;
        txtPassword.KeyDown += TxtPassword_KeyDown;
        mainPanel.Controls.Add(txtPassword);

        // Error label
        lblError = new LabelControl
        {
            Text = "",
            Location = new Point(40, 350),
            Size = new Size(300, 20),
            AutoSizeMode = LabelAutoSizeMode.None,
            Visible = false,
            Appearance = { 
                Font = new Font("Segoe UI", 9), 
                ForeColor = AppTheme.Danger,
                TextOptions = { HAlignment = DevExpress.Utils.HorzAlignment.Center }
            }
        };
        mainPanel.Controls.Add(lblError);

        // Login button
        btnLogin = new SimpleButton
        {
            Text = LocalizationHelper.Strings.LoginButton,
            Location = new Point(40, 380),
            Size = new Size(300, 45),
            Appearance = { 
                Font = new Font("Segoe UI Semibold", 11),
                BackColor = AppTheme.Accent,
                ForeColor = Color.White,
                BorderColor = AppTheme.Accent
            },
            AppearanceHovered = {
                BackColor = AppTheme.ButtonPrimaryHover,
                BorderColor = AppTheme.ButtonPrimaryHover
            }
        };
        btnLogin.Click += BtnLogin_Click;
        mainPanel.Controls.Add(btnLogin);

        this.Controls.Add(mainPanel);
        this.AcceptButton = btnLogin;

        this.ResumeLayout(false);
    }

    private void MainPanel_Paint(object? sender, PaintEventArgs e)
    {
        var panel = sender as PanelControl;
        if (panel == null) return;

        using var path = CreateRoundedRectangle(new Rectangle(0, 0, panel.Width - 1, panel.Height - 1), 15);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        
        using var brush = new SolidBrush(Color.White);
        e.Graphics.FillPath(brush, path);
        
        using var pen = new Pen(AppTheme.GridBorder, 1);
        e.Graphics.DrawPath(pen, path);
    }

    private void LogoPanel_Paint(object? sender, PaintEventArgs e)
    {
        var panel = sender as PanelControl;
        if (panel == null) return;

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        
        using var path = CreateRoundedRectangle(new Rectangle(0, 0, panel.Width - 1, panel.Height - 1), 12);
        using var brush = new SolidBrush(AppTheme.Accent);
        e.Graphics.FillPath(brush, path);

        // Draw school icon (simple representation)
        using var iconFont = new Font("Segoe UI", 28, FontStyle.Bold);
        using var iconBrush = new SolidBrush(Color.White);
        var text = "🎓";
        var textSize = e.Graphics.MeasureString(text, iconFont);
        e.Graphics.DrawString(text, iconFont, iconBrush, 
            (panel.Width - textSize.Width) / 2, 
            (panel.Height - textSize.Height) / 2);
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

    private void ApplyTheme()
    {
        this.BackColor = AppTheme.Surface;
    }

    private void TxtPassword_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            BtnLogin_Click(sender, e);
        }
    }

    private async void BtnLogin_Click(object? sender, EventArgs e)
    {
        lblError.Visible = false;

        if (string.IsNullOrWhiteSpace(txtUsername.Text))
        {
            ShowError("Kullanıcı adı giriniz.");
            txtUsername.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtPassword.Text))
        {
            ShowError("Şifre giriniz.");
            txtPassword.Focus();
            return;
        }

        btnLogin.Enabled = false;
        btnLogin.Text = "Giriş yapılıyor...";

        try
        {
            var result = await _authService.LoginAsync(new LoginDto
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text
            });

            if (result.Success && result.User != null)
            {
                Program.CurrentSession = new UserSession
                {
                    UserId = result.User.UserId,
                    Username = result.User.Username,
                    FullName = result.User.FullName ?? result.User.Username,
                    RoleId = result.User.RoleId,
                    RoleName = result.User.RoleName,
                    Permissions = result.User.Permissions
                };

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                ShowError(result.Message ?? "Giriş başarısız.");
            }
        }
        catch (Exception ex)
        {
            ShowError($"Hata: {ex.Message}");
        }
        finally
        {
            btnLogin.Enabled = true;
            btnLogin.Text = LocalizationHelper.Strings.LoginButton;
        }
    }

    private void ShowError(string message)
    {
        lblError.Text = message;
        lblError.Visible = true;
    }
}
