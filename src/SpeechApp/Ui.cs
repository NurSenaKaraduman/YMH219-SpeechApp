using System.Drawing.Imaging;
namespace SpeechApp;

public class AppForm : Form
{
    protected readonly Label Status = new();
    protected static readonly Color Navy = Color.FromArgb(24, 39, 69);
    protected static readonly Color Pink = Color.FromArgb(185, 61, 105);
    protected AppForm(string title, string subtitle)
    {
        Text = title + " | YMH219"; ClientSize = new Size(1000, 690);
        FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen; Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(246, 247, 251); ForeColor = Navy;
        AutoScaleMode = AutoScaleMode.Dpi; KeyPreview = true;
        var header = new Panel { Bounds = new Rectangle(0, 0, 1000, 102), BackColor = Navy };
        header.Controls.Add(new Label { Text = title, Bounds = new Rectangle(25, 16, 940, 36), ForeColor = Color.White, Font = new Font(Font.FontFamily, 20, FontStyle.Bold) });
        header.Controls.Add(new Label { Text = subtitle, Bounds = new Rectangle(27, 61, 940, 30), ForeColor = Color.FromArgb(212, 222, 242) });
        Controls.Add(header); Status.SetBounds(24, 641, 950, 40); Status.Text = "Hazır"; Controls.Add(Status);
    }
    protected Label LabelAt(string text, int x, int y, int width = 900, int height = 30)
    {
        var label = new Label { Text = text, Bounds = new Rectangle(x, y, width, height) }; Controls.Add(label); return label;
    }
    protected Button ButtonAt(string text, int x, int y, int width, Action action)
    {
        var button = new Button { Text = text, Bounds = new Rectangle(x, y, width, 38), BackColor = Navy, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        button.FlatAppearance.BorderSize = 0;
        button.EnabledChanged += (_, _) => button.BackColor = button.Enabled ? Navy : Color.FromArgb(218, 224, 235);
        button.Click += (_, _) => action(); Controls.Add(button); return button;
    }
    protected TextBox TextAt(int x, int y, int width, string text = "")
    {
        var box = new TextBox { Text = text, Bounds = new Rectangle(x, y, width, 30) }; Controls.Add(box); return box;
    }
    protected void Report(string message, bool error = false)
    {
        OnUi(() => { Status.Text = message; Status.ForeColor = error ? Color.FromArgb(175, 32, 53) : Navy; });
        if (!IsHandleCreated) { Status.Text = message; Status.ForeColor = error ? Color.DarkRed : Navy; }
    }
    protected void OnUi(Action action)
    {
        if (IsDisposed || Disposing || !IsHandleCreated) return;
        if (InvokeRequired) BeginInvoke(() => { if (!IsDisposed) action(); }); else action();
    }
    // Kullanıcı seçerse gerçek form görüntüsünü yerel PNG olarak kaydeder.
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F12)
        {
            using var dialog = new SaveFileDialog { Filter = "PNG görüntüsü|*.png", FileName = "ekran.png" };
            if (dialog.ShowDialog(this) == DialogResult.OK)
                try { SaveScreenshot(dialog.FileName); Report("Ekran görüntüsü kaydedildi."); }
                catch (Exception ex) { Report("Görüntü kaydedilemedi: " + ex.Message, true); }
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }
    public void SaveScreenshot(string path)
    {
        Refresh(); using var image = new Bitmap(Width, Height);
        DrawToBitmap(image, new Rectangle(0, 0, Width, Height)); image.Save(path, ImageFormat.Png);
    }
}
