using DevExpress.XtraEditors;
using SchoolAutomation.Common.Theme;
using SchoolAutomation.Entities.DTOs;

namespace SchoolAutomation.UI.Forms;

/// <summary>
/// Yapay zekânın yazdığı metni gösteren, düzenlemeye ve kopyalamaya izin veren pencere
/// </summary>
public class AiResultForm : XtraForm
{
    private AiResultForm(string title, string text)
    {
        this.Text = title;
        this.ClientSize = new Size(620, 440);
        this.MinimumSize = new Size(480, 320);
        this.StartPosition = FormStartPosition.CenterParent;
        this.MinimizeBox = false;
        this.BackColor = Color.White;

        var memo = new MemoEdit { Dock = DockStyle.Fill };
        memo.Properties.Appearance.Font = new Font("Segoe UI", 10.5f);
        memo.Text = text.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);

        var lblNote = new Label
        {
            Text = "Yapay zekâ taslağıdır, kullanmadan önce kontrol edin.",
            Dock = DockStyle.Top,
            Height = 34,
            Padding = new Padding(10, 0, 0, 0),
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 9),
            ForeColor = AppTheme.TextSecondary
        };

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 52, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8) };
        var btnClose = new SimpleButton { Text = "Kapat", Size = new Size(100, 34) };
        btnClose.Click += (s, e) => Close();
        var btnCopy = new SimpleButton { Text = "Kopyala", Size = new Size(120, 34), Appearance = { BackColor = AppTheme.Accent, ForeColor = Color.White } };
        btnCopy.Click += (s, e) =>
        {
            if (string.IsNullOrWhiteSpace(memo.Text)) return;
            Clipboard.SetText(memo.Text);
            btnCopy.Text = "Kopyalandı";
        };
        buttons.Controls.Add(btnClose);
        buttons.Controls.Add(btnCopy);

        this.Controls.Add(memo);
        this.Controls.Add(lblNote);
        this.Controls.Add(buttons);
        memo.BringToFront();
    }

    /// <summary>
    /// Düğmeyi bekleme durumuna alır, isteği çalıştırır ve sonucu gösterir
    /// </summary>
    public static async Task RunAsync(Form owner, SimpleButton button, string title, Func<Task<AiTextResultDto>> request)
    {
        var originalText = button.Text;
        button.Enabled = false;
        button.Text = "Hazırlanıyor...";

        try
        {
            var result = await request();
            if (owner.IsDisposed) return; // Beklerken ekran kapatıldıysa sonucu gösterme

            if (result.Success)
            {
                using var form = new AiResultForm(title, result.Text);
                form.ShowDialog(owner);
            }
            else
            {
                XtraMessageBox.Show(result.ErrorMessage ?? "Yapay zekâ yanıt veremedi.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        catch (Exception ex)
        {
            if (!owner.IsDisposed)
                XtraMessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!button.IsDisposed)
            {
                button.Text = originalText;
                button.Enabled = true;
            }
        }
    }
}
