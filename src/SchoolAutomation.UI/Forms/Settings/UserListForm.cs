using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using SchoolAutomation.BLL.Interfaces;
using SchoolAutomation.Common.Theme;
using SchoolAutomation.DAL.Repositories;
using SchoolAutomation.Entities.Models;

namespace SchoolAutomation.UI.Forms.Settings;

/// <summary>
/// User management form
/// </summary>
public partial class UserListForm : XtraForm
{
    private readonly IAuthService _authService;
    private readonly IUnitOfWork _unitOfWork;
    private GridControl gridUsers = null!;
    private GridView gridView = null!;

    public UserListForm(IAuthService authService, IUnitOfWork unitOfWork)
    {
        _authService = authService;
        _unitOfWork = unitOfWork;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Kullanıcı Yönetimi";
        this.BackColor = AppTheme.Surface;

        var toolbar = new PanelControl { Dock = DockStyle.Top, Height = 50, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder, BackColor = Color.White };
        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };

        flow.Controls.Add(new LabelControl { Text = "👤 Kullanıcılar", Appearance = { Font = new Font("Segoe UI Semibold", 14), ForeColor = AppTheme.TextPrimary }, Margin = new Padding(5, 10, 20, 0) });

        var btnNew = new SimpleButton { Text = "➕ Yeni", Size = new Size(80, 32), Margin = new Padding(5, 8, 5, 0), Appearance = { BackColor = AppTheme.Accent, ForeColor = Color.White } };
        btnNew.Click += (s, e) => ShowEditDialog(null);
        flow.Controls.Add(btnNew);

        var btnEdit = new SimpleButton { Text = "✏️ Düzenle", Size = new Size(90, 32), Margin = new Padding(5, 8, 5, 0), Appearance = { BackColor = AppTheme.Primary } };
        btnEdit.Click += (s, e) => EditSelected();
        flow.Controls.Add(btnEdit);

        var btnResetPwd = new SimpleButton { Text = "🔑 Şifre Sıfırla", Size = new Size(110, 32), Margin = new Padding(5, 8, 5, 0), Appearance = { BackColor = AppTheme.Warning } };
        btnResetPwd.Click += async (s, e) => await ResetPasswordAsync();
        flow.Controls.Add(btnResetPwd);

        toolbar.Controls.Add(flow);
        this.Controls.Add(toolbar);

        var gridPanel = new PanelControl { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        gridUsers = new GridControl { Dock = DockStyle.Fill };
        gridView = new GridView(gridUsers) { OptionsView = { ShowGroupPanel = false, ShowIndicator = false } };
        gridView.Appearance.EvenRow.BackColor = AppTheme.GridRowAlternate;
        gridView.OptionsView.EnableAppearanceEvenRow = true;
        gridView.DoubleClick += (s, e) => EditSelected();
        gridUsers.MainView = gridView;
        gridPanel.Controls.Add(gridUsers);
        this.Controls.Add(gridPanel);
        gridPanel.BringToFront();

        this.Load += async (s, e) => await LoadDataAsync();
    }

    public async Task LoadDataAsync()
    {
        var users = await _unitOfWork.Users.Query()
            .Include(u => u.Role)
            .OrderBy(u => u.Username)
            .Select(u => new { u.UserId, u.Username, u.FullName, RoleName = u.Role!.RoleName, u.IsActive, u.LastLoginAt })
            .ToListAsync();

        gridUsers.DataSource = users;
        gridView.PopulateColumns();
        gridView.Columns["UserId"].Visible = false;
        if (gridView.Columns["Username"] != null) gridView.Columns["Username"].Caption = "Kullanıcı Adı";
        if (gridView.Columns["FullName"] != null) gridView.Columns["FullName"].Caption = "Ad Soyad";
        if (gridView.Columns["RoleName"] != null) gridView.Columns["RoleName"].Caption = "Rol";
        if (gridView.Columns["IsActive"] != null) gridView.Columns["IsActive"].Caption = "Aktif";
        if (gridView.Columns["LastLoginAt"] != null) { gridView.Columns["LastLoginAt"].Caption = "Son Giriş"; gridView.Columns["LastLoginAt"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm"; }
    }

    private void EditSelected()
    {
        if (gridView.FocusedRowHandle < 0) return;
        var id = (int)gridView.GetRowCellValue(gridView.FocusedRowHandle, "UserId");
        ShowEditDialog(id);
    }

    private async void ShowEditDialog(int? userId)
    {
        using var form = new UserEditForm(_authService, _unitOfWork) { UserId = userId };
        if (form.ShowDialog(this) == DialogResult.OK)
            await LoadDataAsync();
    }

    private async Task ResetPasswordAsync()
    {
        if (gridView.FocusedRowHandle < 0) return;
        var userId = (int)gridView.GetRowCellValue(gridView.FocusedRowHandle, "UserId");

        var newPassword = XtraInputBox.Show("Yeni şifreyi giriniz:", "Yeni Şifre", "")?.ToString();

        if (!string.IsNullOrWhiteSpace(newPassword))
        {
            var result = await _authService.ChangePasswordAsync(userId, newPassword);
            if (result.Success)
                XtraMessageBox.Show("Şifre değiştirildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                XtraMessageBox.Show(result.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

/// <summary>
/// User edit form
/// </summary>
public class UserEditForm : XtraForm
{
    private readonly IAuthService _authService;
    private readonly IUnitOfWork _unitOfWork;
    public int? UserId { get; set; }

    private TextEdit txtUsername = null!, txtFullName = null!, txtEmail = null!, txtPassword = null!;
    private ComboBoxEdit cmbRole = null!;
    private CheckEdit chkActive = null!;

    public UserEditForm(IAuthService authService, IUnitOfWork unitOfWork)
    {
        _authService = authService;
        _unitOfWork = unitOfWork;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Kullanıcı";
        this.Size = new Size(450, 350);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.BackColor = Color.White;

        var layout = new TableLayoutPanel { Dock = DockStyle.Top, Height = 250, ColumnCount = 2, Padding = new Padding(20) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        int row = 0;
        layout.Controls.Add(new LabelControl { Text = "Kullanıcı Adı *" }, 0, row);
        txtUsername = new TextEdit { Width = 200 }; layout.Controls.Add(txtUsername, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Ad Soyad *" }, 0, row);
        txtFullName = new TextEdit { Width = 250 }; layout.Controls.Add(txtFullName, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "E-posta" }, 0, row);
        txtEmail = new TextEdit { Width = 250 }; layout.Controls.Add(txtEmail, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Şifre" }, 0, row);
        txtPassword = new TextEdit { Width = 200 };
        txtPassword.Properties.PasswordChar = '*';
        layout.Controls.Add(txtPassword, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Rol *" }, 0, row);
        cmbRole = new ComboBoxEdit { Width = 150 };
        cmbRole.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        layout.Controls.Add(cmbRole, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Aktif" }, 0, row);
        chkActive = new CheckEdit { Checked = true }; layout.Controls.Add(chkActive, 1, row++);

        this.Controls.Add(layout);

        var btnPanel = new PanelControl { Dock = DockStyle.Bottom, Height = 50, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        var btnSave = new SimpleButton { Text = "💾 Kaydet", Size = new Size(90, 35), Location = new Point(240, 8), Appearance = { BackColor = AppTheme.Accent, ForeColor = Color.White } };
        btnSave.Click += async (s, e) => await SaveAsync();
        var btnCancel = new SimpleButton { Text = "İptal", Size = new Size(80, 35), Location = new Point(340, 8) };
        btnCancel.Click += (s, e) => Close();
        btnPanel.Controls.AddRange(new Control[] { btnSave, btnCancel });
        this.Controls.Add(btnPanel);

        this.Load += async (s, e) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        var roles = await _unitOfWork.Roles.Query().Where(r => r.IsActive).OrderBy(r => r.RoleName).ToListAsync();
        foreach (var r in roles) cmbRole.Properties.Items.Add(new RoleItem { RoleId = r.RoleId, Name = r.RoleName });
        if (cmbRole.Properties.Items.Count > 0) cmbRole.SelectedIndex = 0;

        if (UserId.HasValue && UserId > 0)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(UserId.Value);
            if (user != null)
            {
                txtUsername.Text = user.Username;
                txtFullName.Text = user.FullName;
                txtEmail.Text = user.Email;
                chkActive.Checked = user.IsActive;
                SelectRole(user.RoleId);
                this.Text = "Kullanıcı Düzenle";
            }
        }
    }

    private void SelectRole(int roleId)
    {
        for (int i = 0; i < cmbRole.Properties.Items.Count; i++)
        {
            if (cmbRole.Properties.Items[i] is RoleItem r && r.RoleId == roleId) { cmbRole.SelectedIndex = i; return; }
        }
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtFullName.Text))
        {
            XtraMessageBox.Show("Kullanıcı adı ve Ad Soyad zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        User user;
        if (UserId.HasValue && UserId > 0)
            user = await _unitOfWork.Users.GetByIdAsync(UserId.Value) ?? new User();
        else
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                XtraMessageBox.Show("Yeni kullanıcı için şifre zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            user = new User { CreatedAt = DateTime.Now };
        }

        user.Username = txtUsername.Text;
        user.FullName = txtFullName.Text;
        user.Email = txtEmail.Text;
        user.RoleId = (cmbRole.SelectedItem as RoleItem)?.RoleId ?? 1;
        user.IsActive = chkActive.Checked;
        user.UpdatedAt = DateTime.Now;

        if (!UserId.HasValue || UserId == 0)
        {
            user.PasswordHash = _authService.HashPassword(txtPassword.Text);
            await _unitOfWork.Users.AddAsync(user);
        }
        else
        {
            if (!string.IsNullOrWhiteSpace(txtPassword.Text))
                user.PasswordHash = _authService.HashPassword(txtPassword.Text);
            _unitOfWork.Users.Update(user);
        }

        await _unitOfWork.SaveChangesAsync();
        this.DialogResult = DialogResult.OK;
        Close();
    }

    private class RoleItem { public int RoleId { get; set; } public string Name { get; set; } = ""; public override string ToString() => Name; }
}
