using Chatbot;
using System.Net;
using System.Text;
using System.Text.Json;

int basarili = 0;
void Dogrula(bool kosul, string ad)
{
    if (!kosul) throw new Exception("BAŞARISIZ: " + ad);
    Console.WriteLine("GEÇTİ: " + ad);
    basarili++;
}

using (ChatServisi servis = new())
{
    Dogrula((await servis.ModelleriGetirAsync()).Contains("qwen3.5:4b"), "Gerçek Ollama model listesi");
    string ilk = await servis.MesajGonderAsync("qwen3.5:4b", "Benim adım Cihan.");
    Dogrula(!string.IsNullOrWhiteSpace(ilk), "Gerçek model yanıtı");
    string cevap = await servis.MesajGonderAsync("qwen3.5:4b", "Benim adım neydi?");
    Console.WriteLine("Bağlam yanıtı: " + cevap);
    Dogrula(cevap.Contains("Cihan", StringComparison.OrdinalIgnoreCase), "Gerçek model konuşma bağlamı");
    servis.SohbetiTemizle();
    string temiz = await servis.MesajGonderAsync("qwen3.5:4b", "Benim adım neydi?");
    Console.WriteLine("Temizleme sonrası yanıt: " + temiz);
    Dogrula(!temiz.Contains("Cihan", StringComparison.OrdinalIgnoreCase), "Gerçek modelde eski bağlam temizliği");
}

// Hata yollarında gerçek modele ait olmayan yanıtlar yalnızca test içindir.
DenemeIsleyicisi isleyici = new();
using HttpClient istemci = new(isleyici) { Timeout = TimeSpan.FromMilliseconds(100) };
using ChatServisi deneme = new(istemci);
await deneme.MesajGonderAsync("test", "İlk mesaj");
foreach (string hataTuru in new[] { "bozuk-json", "bos-yanit", "yanlis-tip", "eksik", "eksik-tamamlanma", "yanlis-rol", "sayisal-icerik", "http", "baglanti", "zaman-asimi" })
{
    isleyici.Durum = hataTuru;
    bool hataAlindi = false;
    try { await deneme.MesajGonderAsync("test", "Başarısız mesaj"); }
    catch (Exception hata) when (hata is JsonException or HttpRequestException or OperationCanceledException)
    { hataAlindi = true; }
    Dogrula(hataAlindi, hataTuru + " yönetimi");
    isleyici.Durum = "normal";
    await deneme.MesajGonderAsync("test", "Tekrar deneme");
    Dogrula(!isleyici.SonIstek.Contains("Başarısız mesaj") && isleyici.SonIstek.Contains("İlk mesaj"), hataTuru + " sonrası geçmişin korunması");
}
deneme.SohbetiTemizle();
await deneme.MesajGonderAsync("test", "Yeni konuşma");
using (JsonDocument belge = JsonDocument.Parse(isleyici.SonIstek))
    Dogrula(belge.RootElement.GetProperty("messages").GetArrayLength() == 2, "Temizle sonrası yalnızca sistem ve yeni mesaj gönderimi");
bool bosEngellendi = false;
try { await deneme.MesajGonderAsync("test", "   "); }
catch (ArgumentException) { bosEngellendi = true; }
Dogrula(bosEngellendi, "Boş mesaj reddi");
isleyici.Durum = "normal";
Dogrula((await deneme.ModelleriGetirAsync()).Contains("test"), "Kontrollü model listesi");
isleyici.Durum = "liste-bozuk";
bool listeReddedildi = false;
try { await deneme.ModelleriGetirAsync(); }
catch (JsonException) { listeReddedildi = true; }
Dogrula(listeReddedildi, "Geçersiz model listesi reddi");
Console.WriteLine($"Toplam {basarili} kontrol geçti.");

class DenemeIsleyicisi : HttpMessageHandler
{
    public string Durum { get; set; } = "normal";
    public string SonIstek { get; private set; } = "";

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage istek, CancellationToken iptal)
    {
        if (istek.Method == HttpMethod.Get)
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(Durum == "liste-bozuk" ? "{\"models\":42}" : "{\"models\":[{\"name\":\"test\"}]}")
            };
        string json = await istek.Content!.ReadAsStringAsync(iptal);
        using (JsonDocument belge = JsonDocument.Parse(json))
            SonIstek = JsonSerializer.Serialize(belge.RootElement, new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
        if (Durum == "baglanti") throw new HttpRequestException("Test bağlantı hatası");
        if (Durum == "zaman-asimi") await Task.Delay(2000, iptal);
        string icerik = Durum switch
        {
            "bozuk-json" => "{bozuk",
            "bos-yanit" => "{\"done\":true,\"message\":{\"role\":\"assistant\",\"content\":\" \"}}",
            "yanlis-tip" => "[]",
            "eksik" => "{}",
            "eksik-tamamlanma" => "{\"done\":false,\"message\":{\"role\":\"assistant\",\"content\":\"Yarım yanıt\"}}",
            "yanlis-rol" => "{\"done\":true,\"message\":{\"role\":\"user\",\"content\":\"Yanlış rol\"}}",
            "sayisal-icerik" => "{\"done\":true,\"message\":{\"role\":\"assistant\",\"content\":42}}",
            _ => "{\"done\":true,\"message\":{\"role\":\"assistant\",\"content\":\"Test yanıtı\"}}"
        };
        return new HttpResponseMessage(Durum == "http" ? HttpStatusCode.InternalServerError : HttpStatusCode.OK)
        { Content = new StringContent(icerik, Encoding.UTF8, "application/json") };
    }
}
