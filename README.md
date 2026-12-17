# YMH219-Chatbot

## Projenin amacı

Nesne Tabanlı Programlama dersi kapsamında geliştirilen bu masaüstü uygulaması, bilgisayardaki Ollama servisi üzerinden yerel dil modeliyle Türkçe sohbet etmeyi sağlar. Önceki mesajlar her istekte gönderilerek konuşma bağlamı korunur.

## Kullanılan teknolojiler ve kütüphaneler

- C#, .NET 8 ve Windows Forms
- HTTP istekleri için `HttpClient`
- JSON işlemleri için `System.Text.Json`
- Asenkron çalışma için `async/await`
- Yerel dil modelini çalıştırmak için Ollama

Harici NuGet paketi, ücretli API, bulut servisi veya API anahtarı kullanılmaz.

## Ollama ve yerel model bilgileri

Geliştirme ve testte mevcut **Ollama 0.40.15** ve **qwen3.5:4b** kullanıldı. Model kimliği `d8b0f5e9760c`, boyutu yaklaşık 3,3 GB ve nicemlemesi Q4_K_M'dir. Yeni model indirilmedi; mevcut model dosyaları ve ayarları değiştirilmedi.

- Sohbet: `POST http://localhost:11434/api/chat`
- Kurulu modeller: `GET http://localhost:11434/api/tags`
- İstek: `model`, `messages`, `stream: false`, `think: false`
- Mesaj: `role` ve `content`
- Yanıt kontrolü: `done`, `message.role` ve `message.content`

İstek biçimi mevcut sürümde gerçek model yanıtıyla doğrulandı. `think: false` yalnızca o isteğin düşünme çıktısını kapatır, model ayarlarını kalıcı değiştirmez. [Ollama sohbet API belgesi](https://docs.ollama.com/api/chat) istek biçimini açıklar.

## Kurulum ve çalıştırma adımları

Windows, .NET 8 SDK veya uyumlu daha yeni SDK ve sohbet modeli bulunan mevcut Ollama kurulumu gerekir. Visual Studio için .NET masaüstü geliştirme bileşeni gereklidir.

```powershell
git clone https://github.com/Cihanak1/YMH219-Chatbot.git
cd YMH219-Chatbot
ollama list
dotnet build YMH219-Chatbot.sln -c Release
dotnet run --project Chatbot/Chatbot.csproj -c Release
```

Ollama çalışmıyorsa mevcut kurulumu ayrı bir terminalde `ollama serve` ile başlatın. Zaten çalışan servisi yeniden başlatmayın. Bu proje model indirmez; `ollama pull` çalıştırmayın.

Visual Studio ile `YMH219-Chatbot.sln` dosyasını açın, **Chatbot** projesini başlangıç projesi seçip F5 ile çalıştırın. Açılışta mevcut modeller yüklenir; varsa `qwen3.5:4b` seçilir. Bağlantı tekrar sağlanınca **Modelleri Yenile** kullanılabilir.

## Uygulamanın özellikleri

- RichTextBox üzerinde kullanıcı ve asistan mesajlarını gösterme
- Çok satırlı mesaj kutusu, Gönder ve Sohbeti Temizle düğmeleri
- Kurulu modelleri seçme ve listeyi yenileme
- Bağlantı, bekleme ve hata durumlarını gösterme
- Boş mesajı ve model seçilmeden gönderimi engelleme
- Yanıt beklenirken Gönder düğmesini kapatma ve asenkron çalışma
- Bağlantı, HTTP, üç dakikalık zaman aşımı, bozuk JSON ve geçersiz/boş yanıt kontrolleri
- Hata durumunda tamamlanmış sohbeti ve tekrar gönderilecek metni koruma
- Sohbet temizlenince hem ekrandaki geçmişi hem modele gönderilen bağlamı silme

`Mesaj.cs` rol ve içeriği tutar. `ChatServisi.cs`, HTTP/JSON işlemlerini ve `List<Mesaj>` geçmişini kapsüller. `Form1.cs` kullanıcı işlemlerini yönetir. `Form1.Designer.cs`, standart Windows Forms kontrolleriyle hazırlanan form tasarımını içerir. Başarısız istekler konuşma geçmişine eklenmez. Sohbetler dosyaya kaydedilmez.

## Ekran görüntüleri

İki görüntü önceki geliştirme aşamasında çalışan uygulamadan alındı. Son kontrollerde dosyalar değiştirilmeden PNG biçimleri ve bütünlükleri doğrulandı.

### Başarılı Türkçe sohbet

![Türkçe sohbet](screenshots/ekran1.png)

### Konuşma bağlamı

Önce “Benim adım Cihan.”, sonra “Benim adım neydi?” gönderildi. Gerçek model önceki mesajı hatırladı.

![Bağlam testi](screenshots/ekran2.png)

### Kullanıcının manuel test görüntüleri

Aşağıdaki görüntüler kullanıcı tarafından çalışan uygulamadan alınıp paylaşıldı. Başlangıç bağlantısını, Türkçe sohbeti, kod örneği yanıtını ve Sohbeti Temizle işleminden sonraki ekranı gösterir.

![Ollama bağlantısı ve başlangıç ekranı](screenshots/baslangic.png)

![Manuel Türkçe sohbet testi](screenshots/turkce-sohbet.png)

![Modelin kod örneği yanıtı](screenshots/kod-ornegi.png)

Kod örneği görseli modelin yanıt ürettiğini gösterir; üretilen Python kodunun doğruluğu veya çalışması test edilmedi.

![Sohbeti Temizle sonrası ekran](screenshots/sohbet-temizleme.png)

## Testler

```powershell
dotnet run --project Testler/Testler.csproj -c Release
```

Test projesi ek paket gerektirmez. Gerçek Ollama ve `qwen3.5:4b` ile model listesi, yanıt üretimi, adın hatırlanması ve temizleme sonrası eski bağlamın kaldırılması kontrol edilir.

Ardından yalnızca test projesindeki kontrollü HTTP işleyicisiyle bozuk JSON, boş yanıt, yanlış JSON türü, eksik alan, tamamlanmamış yanıt, yanlış rol, sayısal içerik, HTTP hatası, bağlantı hatası ve zaman aşımı denenir. Her hatadan sonra geçmişin korunması ve başarısız mesajın geçmişe alınmaması kontrol edilir. Boş mesaj, model listesi ve temizleme sonrası gönderilen mesajlar da doğrulanır. Test yanıtları uygulamada kullanılmaz; Ollama servisi durdurulmaz.

Son çalıştırmada **28 kontrol geçti**. Ayrıntılar ve manuel kontrol listesi [TEST_SONUCLARI.md](TEST_SONUCLARI.md) dosyasındadır. Servis testleri, arayüz davranışlarının tamamının test edildiği anlamına gelmez.

## Bilinen sınırlamalar

- Yalnızca Windows üzerinde çalışır.
- Mevcut Ollama servisi ve kurulu, sohbet destekleyen model gerekir. Liste kurulu modelleri gösterir; sohbet desteklemeyen model seçilirse hata alınabilir.
- Yanıt kalitesi modele bağlıdır. İlk yükleme donanıma göre uzun sürebilir.
- Yanıt tamamlanınca tek parça gösterilir; akışlı yazım ve istek iptal düğmesi yoktur.
- Uzun konuşmalar modelin bağlam sınırına ulaşabilir. Gerekirse sohbet temizlenmelidir.
- Markdown biçimlendirmesi düz metin görünür.
- Geçmiş yalnızca bellekte tutulur. Model değişince geçmiş korunur; yeni konuşma için Sohbeti Temizle kullanılmalıdır.
- Son aşamada arayüz otomasyonu yapılmadı. Kullanıcının görselleri Türkçe sohbeti ve düğmeyle ekrandaki geçmişin temizlendiğini gösteriyor. Yanıt sırasında pencerenin yanıt vermesi ve hata etiketleri için manuel kontrol bekliyor.

## Öğrenci bilgileri

- Ad Soyad: **Cihan Akalın**
- Öğrenci Numarası: **250541107**
- Bölüm: Yazılım Mühendisliği
- Ders: Nesne Tabanlı Programlama (YMH 219)
