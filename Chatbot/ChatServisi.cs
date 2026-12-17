using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace Chatbot;

public class ChatServisi : IDisposable
{
    private readonly HttpClient istemci;
    private readonly List<Mesaj> gecmis = new();

    public ChatServisi(HttpClient? httpIstemcisi = null)
    {
        istemci = httpIstemcisi ?? new HttpClient { Timeout = TimeSpan.FromMinutes(3) };
    }

    public async Task<List<string>> ModelleriGetirAsync()
    {
        using HttpResponseMessage yanit = await istemci.GetAsync("http://localhost:11434/api/tags");
        yanit.EnsureSuccessStatusCode();
        using JsonDocument belge = JsonDocument.Parse(await yanit.Content.ReadAsStringAsync());
        if (belge.RootElement.ValueKind != JsonValueKind.Object ||
            !belge.RootElement.TryGetProperty("models", out JsonElement modeller) ||
            modeller.ValueKind != JsonValueKind.Array)
            throw new JsonException("Model listesi geçersiz.");

        List<string> isimler = new();
        foreach (JsonElement model in modeller.EnumerateArray())
        {
            if (model.ValueKind == JsonValueKind.Object &&
                model.TryGetProperty("name", out JsonElement isim) &&
                isim.ValueKind == JsonValueKind.String &&
                !string.IsNullOrWhiteSpace(isim.GetString()))
                isimler.Add(isim.GetString()!);
        }
        return isimler;
    }

    public async Task<string> MesajGonderAsync(string model, string metin)
    {
        if (string.IsNullOrWhiteSpace(model) || string.IsNullOrWhiteSpace(metin))
            throw new ArgumentException("Model seçin ve boş olmayan bir mesaj yazın.");

        List<Mesaj> mesajlar = new()
        {
            new Mesaj { Rol = "system", Icerik = "Türkçe yanıt veren yardımcı bir sohbet asistanısın. Kısa ve anlaşılır cevaplar ver." }
        };
        mesajlar.AddRange(gecmis);
        Mesaj kullaniciMesaji = new() { Rol = "user", Icerik = metin.Trim() };
        mesajlar.Add(kullaniciMesaji);
        var istek = new { model, messages = mesajlar, stream = false, think = false };
        using StringContent icerik = new(JsonSerializer.Serialize(istek), Encoding.UTF8, "application/json");
        using HttpResponseMessage yanit = await istemci.PostAsync("http://localhost:11434/api/chat", icerik);
        yanit.EnsureSuccessStatusCode();
        using JsonDocument belge = JsonDocument.Parse(await yanit.Content.ReadAsStringAsync());
        JsonElement kok = belge.RootElement;
        if (kok.ValueKind != JsonValueKind.Object ||
            !kok.TryGetProperty("done", out JsonElement tamam) || tamam.ValueKind != JsonValueKind.True ||
            !kok.TryGetProperty("message", out JsonElement mesaj) || mesaj.ValueKind != JsonValueKind.Object ||
            !mesaj.TryGetProperty("role", out JsonElement rol) || rol.ValueKind != JsonValueKind.String ||
            rol.GetString() != "assistant" ||
            !mesaj.TryGetProperty("content", out JsonElement cevap) || cevap.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(cevap.GetString()))
            throw new JsonException("Model geçerli bir yanıt göndermedi.");

        string metinYaniti = cevap.GetString()!.Trim();
        gecmis.Add(kullaniciMesaji);
        gecmis.Add(new Mesaj { Rol = "assistant", Icerik = metinYaniti });
        return metinYaniti;
    }

    public void SohbetiTemizle()
    {
        gecmis.Clear();
    }

    public void Dispose()
    {
        istemci.Dispose();
    }
}
