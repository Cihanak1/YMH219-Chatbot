using System.Net.Http;
using System.Text.Json;

namespace Chatbot;

public partial class Form1 : Form
{
    private readonly ChatServisi chatServisi = new();
    private bool islemSuruyor;

    public Form1()
    {
        InitializeComponent();
        Shown += Form1_Shown;
        btnGonder.Click += BtnGonder_Click;
        btnTemizle.Click += BtnTemizle_Click;
        btnModelleriYenile.Click += BtnModelleriYenile_Click;
        FormClosed += Form1_FormClosed;
    }

    private async void Form1_Shown(object? sender, EventArgs e)
    {
        await ModelleriYukleAsync();
    }

    private async void BtnModelleriYenile_Click(object? sender, EventArgs e)
    {
        await ModelleriYukleAsync();
    }

    private async Task ModelleriYukleAsync()
    {
        if (islemSuruyor) return;
        IslemDurumunuAyarla(true);
        lblDurum.Text = "Ollama bağlantısı kontrol ediliyor...";
        try
        {
            string? seciliModel = cmbModeller.SelectedItem as string;
            List<string> modeller = await chatServisi.ModelleriGetirAsync();
            if (IsDisposed) return;
            cmbModeller.Items.Clear();
            foreach (string model in modeller) cmbModeller.Items.Add(model);
            if (seciliModel != null && modeller.Contains(seciliModel))
                cmbModeller.SelectedItem = seciliModel;
            else if (modeller.Contains("qwen3.5:4b"))
                cmbModeller.SelectedItem = "qwen3.5:4b";
            else if (modeller.Count > 0)
                cmbModeller.SelectedIndex = 0;
            lblDurum.Text = modeller.Count > 0
                ? "Ollama bağlı. Mesajınızı yazıp Gönder düğmesine basın."
                : "Kurulu model bulunamadı. Mevcut bir sohbet modeli gereklidir.";
        }
        catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException or JsonException)
        {
            if (!IsDisposed) HataGoster(hata);
        }
        finally
        {
            if (!IsDisposed) IslemDurumunuAyarla(false);
        }
    }

    private async void BtnGonder_Click(object? sender, EventArgs e)
    {
        if (islemSuruyor) return;
        string metin = txtMesaj.Text.Trim();
        if (metin.Length == 0)
        {
            lblDurum.Text = "Lütfen boş olmayan bir mesaj yazın.";
            txtMesaj.Focus();
            return;
        }
        if (cmbModeller.SelectedItem is not string model)
        {
            lblDurum.Text = "Önce Modelleri Yenile düğmesiyle bir model seçin.";
            return;
        }

        IslemDurumunuAyarla(true);
        lblDurum.Text = "Model yanıtı bekleniyor... İlk yanıt biraz uzun sürebilir.";
        try
        {
            string cevap = await chatServisi.MesajGonderAsync(model, metin);
            if (IsDisposed) return;
            MesajiEkle("Siz", metin);
            MesajiEkle("Asistan", cevap);
            txtMesaj.Clear();
            lblDurum.Text = "Yanıt alındı. Yeni mesaj gönderebilirsiniz.";
        }
        catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException or JsonException)
        {
            if (!IsDisposed) HataGoster(hata);
        }
        finally
        {
            if (!IsDisposed)
            {
                IslemDurumunuAyarla(false);
                txtMesaj.Focus();
            }
        }
    }

    private void MesajiEkle(string baslik, string metin)
    {
        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.SelectionColor = baslik == "Siz" ? Color.DarkBlue : Color.DarkGreen;
        rtbSohbet.AppendText(baslik + ":\n");
        rtbSohbet.SelectionColor = Color.Black;
        rtbSohbet.AppendText(metin + "\n\n");
        rtbSohbet.ScrollToCaret();
    }

    private void BtnTemizle_Click(object? sender, EventArgs e)
    {
        if (islemSuruyor) return;
        chatServisi.SohbetiTemizle();
        rtbSohbet.Clear();
        txtMesaj.Clear();
        lblDurum.Text = "Sohbet ve modelin konuşma bağlamı temizlendi.";
        txtMesaj.Focus();
    }

    private void IslemDurumunuAyarla(bool suruyor)
    {
        islemSuruyor = suruyor;
        btnGonder.Enabled = !suruyor;
        btnTemizle.Enabled = !suruyor;
        btnModelleriYenile.Enabled = !suruyor;
        cmbModeller.Enabled = !suruyor;
        txtMesaj.ReadOnly = suruyor;
    }

    private void HataGoster(Exception hata)
    {
        if (hata is OperationCanceledException)
            lblDurum.Text = "İstek zaman aşımına uğradı. Tekrar deneyin. Sohbet korundu.";
        else if (hata is JsonException)
            lblDurum.Text = "Ollama geçersiz veya boş yanıt verdi. Sohbet korundu.";
        else
            lblDurum.Text = "Ollama bağlantı hatası. Servisin çalıştığını kontrol edin. Sohbet korundu.";
    }

    private void Form1_FormClosed(object? sender, FormClosedEventArgs e)
    {
        chatServisi.Dispose();
    }
}
