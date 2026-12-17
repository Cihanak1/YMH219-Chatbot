# Test sonuçları

## Release derlemesi

`dotnet build YMH219-Chatbot.sln -c Release`: 0 hata, 0 uyarı.
Çözüm, Windows Forms uygulamasını ve bağımsız konsol testlerini içerir.

## Terminal üzerinden gerçekleştirilen testler

`dotnet run --project Testler/Testler.csproj -c Release --no-build`: 28 kontrol geçti.

| Kontrol | Ortam | Sonuç |
| --- | --- | --- |
| Kurulu model listesinde qwen3.5:4b bulunması | Gerçek Ollama | Geçti |
| Gerçek model yanıtı | Gerçek Ollama | Geçti |
| “Benim adım Cihan.” sonrası adın hatırlanması | Gerçek Ollama | Geçti |
| Temizleme sonrası önceki adın hatırlanmaması | Gerçek Ollama | Geçti |
| Bozuk JSON, boş içerik, yanlış JSON türü, eksik alan | Kontrollü HTTP işleyicisi | Geçti |
| Tamamlanmamış yanıt, yanlış rol, sayısal içerik | Kontrollü HTTP işleyicisi | Geçti |
| HTTP 500, bağlantı hatası, zaman aşımı | Kontrollü HTTP işleyicisi | Geçti |
| On hata senaryosunun her birinden sonra geçmişi koruma | Kontrollü HTTP işleyicisi | Geçti |
| Temizleme sonrası yalnızca sistem ve yeni mesaj gönderme | Kontrollü HTTP işleyicisi | Geçti |
| Boş mesaj reddi, geçerli ve geçersiz model listesi | Kontrollü HTTP işleyicisi | Geçti |

Testler bellekteki örnek mesajlarla çalışır; sohbet kayıt dosyası oluşturmaz.
Bağlantı ve zaman aşımı testlerinde çalışan Ollama durdurulmadı veya model ayarları değiştirilmedi.
Kontrollü yanıtlar yalnızca test projesindedir; uygulama gerçek yerel modele bağlanır.

## Ekran görüntüleri

Önceki aşamada gerçek uygulamadan alınan iki PNG açılarak doğrulandı. İkisi de 822 × 627 pikseldir. Dosyalar korunmuştur.

- ekran1.png SHA256: `A6DFB41337F3C1507A23B8C8C56DCA2CED9F005A4F825EA8C4BCF98564D3D62F`
- ekran2.png SHA256: `A0BF436253B54C79B5B361DC6E081A2799BEA037865DF91084A7B96EDBA76D91`

Önceki aşamada Türkçe mesajların görüntülenmesi, gerçek sohbet, bağlam, boş mesaj uyarısı ve beklerken Gönder düğmesinin kapanması gözlendi.
Son aşamada fare, klavye veya arayüz otomasyonu kullanılmadı; yeni ekran görüntüsü alınmadı.

## Kullanıcının paylaştığı manuel test görüntüleri

Kullanıcı daha sonra dört gerçek uygulama görüntüsü paylaştı. Dosyalar değiştirilmeden kopyalandı; kaynak ve kopyaların SHA256 değerleri karşılaştırılarak eşleştiği doğrulandı. Önceki ekran1.png ve ekran2.png korundu.

| Dosya | Görüntüden doğrulanan durum |
| --- | --- |
| baslangic.png | qwen3.5:4b seçili ve Ollama bağlı etiketi görünüyor |
| turkce-sohbet.png | Kullanıcı mesajı ve Türkçe asistan yanıtı görünüyor |
| kod-ornegi.png | Modelin Python kod örneği yanıtı ve sohbet geçmişi görünüyor |
| sohbet-temizleme.png | Sohbet alanı boş ve temizleme durum etiketi görünüyor |

Statik görseller, istek sırasında pencerenin donmadığını veya hata etiketlerinin çalıştığını doğrulamaz. Temizleme sonrasında modelin eski bağlamı hatırlamaması terminalde test edildi; bu dört görsel bu kontrolü göstermiyor. Görseldeki Python kodu çalıştırılmadı veya doğrulanmadı.

## Manuel arayüz kontrol listesi

Uygulamayı `dotnet run --project Chatbot/Chatbot.csproj -c Release` ile açın.

1. qwen3.5:4b seçiliyken boş Gönder'e basın; uyarıyı görün.
2. “Benim adım Cihan.” ve ardından “Benim adım neydi?” gönderin; Türkçe yazıları ve adı kontrol edin.
3. Yanıt beklenirken Gönder'in kapalı olduğunu ve pencerenin taşınıp boyutlandırılabildiğini kontrol edin.
4. Sohbeti Temizle'ye basın; ekranın temizlendiğini ve yeniden sorulduğunda eski adın hatırlanmadığını kontrol edin.
5. Sonradan doğal bir bağlantı hatası oluşursa durum etiketini, geçmişin korunmasını ve yeniden denemeyi kontrol edin. Bu kontrol için çalışan Ollama servisini durdurmayın.

Üçüncü ve beşinci maddelerin arayüz davranışları son aşamada doğrulanmadı. Dördüncü maddedeki ekran temizliği kullanıcının görseliyle doğrulandı; model bağlamının temizliği terminalde test edildi. Karşılık gelen servis hata yolları da terminalde test edildi.
