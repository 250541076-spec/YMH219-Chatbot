# YMH219-Chatbot

Yerel bir büyük dil modeliyle (LLM) sohbet eden Windows Forms uygulaması. Bot, Nesne Tabanlı Programlama dersi için yardımcı bir asistan rolündedir ve konuşma geçmişini tutarak önceki mesajların bağlamını korur.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi olarak hazırlanmıştır.

## Öğrenci bilgileri

- **Ad soyad:** Sabiha Nur Çay
- **Öğrenci numarası:** 250541076

## Ekran görüntüleri

Bot, önceki mesajda söylenen adı hatırlıyor:

![Sohbet ekranı](ekran-goruntuleri/sohbet.jpg)

Ollama kapalıyken uygulama çökmüyor, anlaşılır bir hata mesajı gösteriyor:

![Hata mesajı](ekran-goruntuleri/hata.jpg)

## Özellikler

- Mesaj gönderme ve botun cevabını ekranda görme
- Konuşma geçmişini tutma (bağlam yönetimi)
- Bota ders asistanı rolü veren sistem talimatı
- Yüklü modeller arasından seçim yapma
- Sohbeti JSON dosyasına kaydetme ve dosyadan açma
- Geçmişi temizleme
- Bağlantı, model, zaman aşımı ve dosya hatalarında anlaşılır mesajlar

## Kullanılan teknolojiler

- C# / .NET 8, Windows Forms
- [Ollama](https://ollama.com) ve `gemma3:4b` modeli
- `HttpClient` ve `System.Text.Json`

Model bilgisayarda yerel olarak çalışır, API anahtarı gerekmez. Ek NuGet paketi kullanılmamıştır; gereken her şey .NET ile birlikte gelir.

## Kurulum ve çalıştırma

Gerekenler: Windows, ".NET masaüstü geliştirme" iş yükü kurulu Visual Studio ve Ollama.

1. [Ollama'yı](https://ollama.com/download) kurun.
2. Terminalde modeli indirin (yaklaşık 3,3 GB):

   ```
   ollama pull gemma3:4b
   ```

3. Depoyu kopyalayın:

   ```
   git clone https://github.com/250541076-spec/YMH219-Chatbot.git
   ```

4. `Chatbot.sln` dosyasını Visual Studio ile açın ve **F5** ile çalıştırın.

Bilgisayarda .NET 8 yoksa uygulama, yüklü olan daha yeni bir .NET sürümüyle çalışır.

## Proje yapısı

| Dosya | Görevi |
|---|---|
| `AnaForm.cs` | Arayüz olayları ve mesajların ekranda gösterilmesi |
| `ChatServisi.cs` | Ollama ile iletişim, konuşma geçmişi, kaydetme ve açma |
| `ChatMesaji.cs` | Tek bir mesaj (rol ve içerik) |
| `ChatServisiException.cs` | Kullanıcıya gösterilebilecek servis hataları |

Form, HTTP veya JSON ayrıntılarını bilmez; sohbet mantığı `ChatServisi` sınıfında kapsüllenmiştir.

## Bilinen sınırlamalar

- Küçük bir yerel model kullanıldığı için cevaplar hatalı olabilir, önemli bilgiler kontrol edilmelidir.
- İlk cevap, model belleğe yüklendiği için gecikebilir. İki dakikada cevap gelmezse istek iptal edilir.
- Cevap parça parça değil, tamamlandığında tek seferde gösterilir.
- Cevaplardaki Markdown biçimlendirmesi (kalın yazı, kod blokları) düz metin olarak görünür.
- Çok uzun konuşmalarda model en eski mesajları dikkate almayabilir.
- Model listesi yalnızca uygulama açılırken yüklenir.
