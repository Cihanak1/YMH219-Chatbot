#nullable enable
namespace Chatbot;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblModel = null!;
    private ComboBox cmbModeller = null!;
    private Button btnModelleriYenile = null!;
    private RichTextBox rtbSohbet = null!;
    private TextBox txtMesaj = null!;
    private Button btnGonder = null!;
    private Button btnTemizle = null!;
    private Label lblDurum = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        Font = new Font("Segoe UI", 10F);
        lblModel = new Label();
        cmbModeller = new ComboBox();
        btnModelleriYenile = new Button();
        rtbSohbet = new RichTextBox();
        txtMesaj = new TextBox();
        btnGonder = new Button();
        btnTemizle = new Button();
        lblDurum = new Label();
        SuspendLayout();
        lblModel.AutoSize = true;
        lblModel.Location = new Point(18, 23);
        lblModel.Text = "Yerel model:";
        cmbModeller.Name = "cmbModeller";
        cmbModeller.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbModeller.Location = new Point(115, 18);
        cmbModeller.Size = new Size(315, 28);
        cmbModeller.TabIndex = 0;
        btnModelleriYenile.Name = "btnModelleriYenile";
        btnModelleriYenile.Location = new Point(445, 16);
        btnModelleriYenile.Size = new Size(135, 32);
        btnModelleriYenile.Text = "Modelleri Yenile";
        btnModelleriYenile.TabIndex = 1;
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnTemizle.Location = new Point(640, 16);
        btnTemizle.Size = new Size(162, 32);
        btnTemizle.Text = "Sohbeti Temizle";
        btnTemizle.TabIndex = 2;
        rtbSohbet.Name = "rtbSohbet";
        rtbSohbet.AccessibleName = "Sohbet geçmişi";
        rtbSohbet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        rtbSohbet.Location = new Point(18, 65);
        rtbSohbet.Size = new Size(784, 375);
        rtbSohbet.ReadOnly = true;
        rtbSohbet.BackColor = Color.White;
        rtbSohbet.DetectUrls = false;
        rtbSohbet.TabIndex = 3;
        txtMesaj.Name = "txtMesaj";
        txtMesaj.AccessibleName = "Mesajınız";
        txtMesaj.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtMesaj.Location = new Point(18, 457);
        txtMesaj.Size = new Size(650, 64);
        txtMesaj.Multiline = true;
        txtMesaj.ScrollBars = ScrollBars.Vertical;
        txtMesaj.TabIndex = 4;
        btnGonder.Name = "btnGonder";
        btnGonder.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnGonder.Location = new Point(684, 457);
        btnGonder.Size = new Size(118, 64);
        btnGonder.Text = "Gönder";
        btnGonder.TabIndex = 5;
        lblDurum.Name = "lblDurum";
        lblDurum.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblDurum.Location = new Point(18, 537);
        lblDurum.Size = new Size(784, 50);
        lblDurum.Text = "Ollama bağlantısı bekleniyor...";
        lblDurum.AutoEllipsis = true;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(820, 595);
        MinimumSize = new Size(836, 634);
        Controls.AddRange(new Control[] { lblModel, cmbModeller, btnModelleriYenile, btnTemizle, rtbSohbet, txtMesaj, btnGonder, lblDurum });
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 - Yerel LLM Sohbet Botu | Cihan Akalın";
        ResumeLayout(false);
        PerformLayout();
    }
}
