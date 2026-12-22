using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using SchoolAutomation.Common.Theme;
using SchoolAutomation.DAL.Repositories;
using SchoolAutomation.Entities.Models;

namespace SchoolAutomation.UI.Forms.Parents;

/// <summary>
/// Parent list form
/// </summary>
public partial class ParentListForm : XtraForm
{
    private readonly IUnitOfWork _unitOfWork;
    private GridControl gridParents = null!;
    private GridView gridView = null!;
    private SearchControl searchBox = null!;

    public ParentListForm(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Veli Listesi";
        this.BackColor = AppTheme.Surface;

        var toolbar = new PanelControl { Dock = DockStyle.Top, Height = 50, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder, BackColor = Color.White };
        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };

        flow.Controls.Add(new LabelControl { Text = "👨‍👩‍👧 Veliler", Appearance = { Font = new Font("Segoe UI Semibold", 14), ForeColor = AppTheme.TextPrimary }, Margin = new Padding(5, 10, 20, 0) });

        searchBox = new SearchControl { Size = new Size(200, 30), Margin = new Padding(10, 8, 10, 0) };
        searchBox.EditValueChanged += (s, e) => gridView.ActiveFilterString = $"[FullName] LIKE '%{searchBox.Text}%'";
        flow.Controls.Add(searchBox);

        var btnNew = new SimpleButton { Text = "➕ Yeni Veli", Size = new Size(100, 32), Margin = new Padding(5, 8, 5, 0), Appearance = { BackColor = AppTheme.Accent, ForeColor = Color.White } };
        btnNew.Click += (s, e) => ShowEditDialog(null);
        flow.Controls.Add(btnNew);

        var btnEdit = new SimpleButton { Text = "✏️ Düzenle", Size = new Size(90, 32), Margin = new Padding(5, 8, 5, 0), Appearance = { BackColor = AppTheme.Primary } };
        btnEdit.Click += (s, e) => EditSelected();
        flow.Controls.Add(btnEdit);

        toolbar.Controls.Add(flow);
        this.Controls.Add(toolbar);

        var gridPanel = new PanelControl { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        gridParents = new GridControl { Dock = DockStyle.Fill };
        gridView = new GridView(gridParents) { OptionsView = { ShowGroupPanel = false, ShowIndicator = false } };
        gridView.Appearance.EvenRow.BackColor = AppTheme.GridRowAlternate;
        gridView.OptionsView.EnableAppearanceEvenRow = true;
        gridView.DoubleClick += (s, e) => EditSelected();
        gridParents.MainView = gridView;
        gridPanel.Controls.Add(gridParents);
        this.Controls.Add(gridPanel);
        gridPanel.BringToFront();

        this.Load += async (s, e) => await LoadDataAsync();
    }

    public async Task LoadDataAsync()
    {
        var parents = await _unitOfWork.Parents.Query()
            .OrderBy(p => p.Surname).ThenBy(p => p.Name)
            .Select(p => new { p.ParentId, p.Name, p.Surname, FullName = p.Name + " " + p.Surname, p.Phone, p.Email, p.Occupation })
            .ToListAsync();

        gridParents.DataSource = parents;
        gridView.PopulateColumns();
        gridView.Columns["ParentId"].Visible = false;
        gridView.Columns["Name"].Visible = false;
        gridView.Columns["Surname"].Visible = false;
        if (gridView.Columns["FullName"] != null) gridView.Columns["FullName"].Caption = "Ad Soyad";
        if (gridView.Columns["Phone"] != null) gridView.Columns["Phone"].Caption = "Telefon";
        if (gridView.Columns["Email"] != null) gridView.Columns["Email"].Caption = "E-posta";
        if (gridView.Columns["Occupation"] != null) gridView.Columns["Occupation"].Caption = "Meslek";
    }

    private void EditSelected()
    {
        if (gridView.FocusedRowHandle < 0) return;
        var id = (int)gridView.GetRowCellValue(gridView.FocusedRowHandle, "ParentId");
        ShowEditDialog(id);
    }

    private async void ShowEditDialog(int? parentId)
    {
        using var form = new ParentEditForm(_unitOfWork) { ParentId = parentId };
        if (form.ShowDialog(this) == DialogResult.OK)
            await LoadDataAsync();
    }
}

/// <summary>
/// Parent edit form
/// </summary>
public class ParentEditForm : XtraForm
{
    private readonly IUnitOfWork _unitOfWork;
    public int? ParentId { get; set; }

    private TextEdit txtTcNo = null!, txtName = null!, txtSurname = null!, txtPhone = null!, txtEmail = null!, txtOccupation = null!;
    private MemoEdit txtAddress = null!;

    public ParentEditForm(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Veli";
        this.Size = new Size(500, 400);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.BackColor = Color.White;

        var layout = new TableLayoutPanel { Dock = DockStyle.Top, Height = 300, ColumnCount = 2, Padding = new Padding(20) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        int row = 0;
        layout.Controls.Add(new LabelControl { Text = "TC No" }, 0, row);
        txtTcNo = new TextEdit { Width = 150 }; layout.Controls.Add(txtTcNo, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Ad *" }, 0, row);
        txtName = new TextEdit { Width = 200 }; layout.Controls.Add(txtName, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Soyad *" }, 0, row);
        txtSurname = new TextEdit { Width = 200 }; layout.Controls.Add(txtSurname, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Telefon" }, 0, row);
        txtPhone = new TextEdit { Width = 150 }; layout.Controls.Add(txtPhone, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "E-posta" }, 0, row);
        txtEmail = new TextEdit { Width = 200 }; layout.Controls.Add(txtEmail, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Meslek" }, 0, row);
        txtOccupation = new TextEdit { Width = 200 }; layout.Controls.Add(txtOccupation, 1, row++);

        layout.Controls.Add(new LabelControl { Text = "Adres" }, 0, row);
        txtAddress = new MemoEdit { Width = 300, Height = 50 }; layout.Controls.Add(txtAddress, 1, row++);

        this.Controls.Add(layout);

        var btnPanel = new PanelControl { Dock = DockStyle.Bottom, Height = 50, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        var btnSave = new SimpleButton { Text = "💾 Kaydet", Size = new Size(90, 35), Location = new Point(290, 8), Appearance = { BackColor = AppTheme.Accent, ForeColor = Color.White } };
        btnSave.Click += async (s, e) => await SaveAsync();
        var btnCancel = new SimpleButton { Text = "İptal", Size = new Size(80, 35), Location = new Point(390, 8) };
        btnCancel.Click += (s, e) => Close();
        btnPanel.Controls.AddRange(new Control[] { btnSave, btnCancel });
        this.Controls.Add(btnPanel);

        this.Load += async (s, e) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        if (ParentId.HasValue && ParentId > 0)
        {
            var parent = await _unitOfWork.Parents.GetByIdAsync(ParentId.Value);
            if (parent != null)
            {
                txtTcNo.Text = parent.TcNo;
                txtName.Text = parent.Name;
                txtSurname.Text = parent.Surname;
                txtPhone.Text = parent.Phone;
                txtEmail.Text = parent.Email;
                txtOccupation.Text = parent.Occupation;
                txtAddress.Text = parent.Address;
                this.Text = "Veli Düzenle";
            }
        }
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtSurname.Text))
        {
            XtraMessageBox.Show("Ad ve Soyad zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Parent parent;
        if (ParentId.HasValue && ParentId > 0)
            parent = await _unitOfWork.Parents.GetByIdAsync(ParentId.Value) ?? new Parent();
        else
            parent = new Parent { CreatedAt = DateTime.Now };

        parent.TcNo = txtTcNo.Text;
        parent.Name = txtName.Text;
        parent.Surname = txtSurname.Text;
        parent.Phone = txtPhone.Text;
        parent.Email = txtEmail.Text;
        parent.Occupation = txtOccupation.Text;
        parent.Address = txtAddress.Text;
        parent.UpdatedAt = DateTime.Now;

        if (!ParentId.HasValue || ParentId == 0)
            await _unitOfWork.Parents.AddAsync(parent);
        else
            _unitOfWork.Parents.Update(parent);

        await _unitOfWork.SaveChangesAsync();
        this.DialogResult = DialogResult.OK;
        Close();
    }
}
