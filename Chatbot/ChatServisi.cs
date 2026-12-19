using System.Net;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Chatbot;

/// <summary>Ollama ile iletişimi ve konuşma geçmişini yönetir.</summary>
public class ChatServisi
{
    private static readonly JsonSerializerOptions DosyaAyarlari = new()
    {
        WriteIndented = true,
        // Türkçe karakterler dosyada okunabilir kalsın.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly HttpClient _httpClient;
    private readonly List<ChatMesaji> _gecmis = new();

    /// <summary>Cevap üretecek modelin adı.</summary>
    public string Model { get; set; } = "gemma3:4b";

    /// <summary>Botun rolünü ve nasıl cevap vereceğini belirleyen talimat.</summary>
    public string SistemTalimati { get; set; } =
        "Rolün: Nesne Tabanlı Programlama dersinin yardımcı asistanı. " +
        "Türkçe, kısa ve anlaşılır cevap ver. Kod örneklerini C# ile yaz. " +
        "Emin olmadığın konularda bunu açıkça söyle.";

    /// <summary>Konuşma geçmişi. Dışarıdan okunabilir ama değiştirilemez.</summary>
    public IReadOnlyList<ChatMesaji> Gecmis => _gecmis.AsReadOnly();

    public ChatServisi(string sunucuAdresi = "http://localhost:11434", TimeSpan? zamanAsimi = null)
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(sunucuAdresi),
            // Model ilk istekte belleğe yüklendiği için cevap gecikebilir.
            Timeout = zamanAsimi ?? TimeSpan.FromMinutes(2)
        };
    }

    /// <summary>Mesajı geçmişle birlikte modele gönderir ve cevabı döndürür.</summary>
    /// <exception cref="ChatServisiException">Cevap alınamazsa fırlatılır.</exception>
    public async Task<string> MesajGonderAsync(string metin)
    {
        var kullaniciMesaji = new ChatMesaji("user", metin);

        // Model önceki mesajları hatırlamaz; her istekte tüm geçmiş gönderilir.
        var gonderilecekler = new List<ChatMesaji> { new("system", SistemTalimati) };
        gonderilecekler.AddRange(_gecmis);
        gonderilecekler.Add(kullaniciMesaji);

        string json = JsonSerializer.Serialize(new
        {
            model = Model,
            messages = gonderilecekler,
            stream = false
        });

        string yanitJson = await IstekGonderAsync(HttpMethod.Post, "/api/chat", json);
        string cevap = CevabiCoz(yanitJson);

        // İstek başarısız olursa buraya gelinmez, geçmiş bozulmaz.
        _gecmis.Add(kullaniciMesaji);
        _gecmis.Add(new ChatMesaji("assistant", cevap));

        return cevap;
    }

    /// <summary>Konuşma geçmişini siler; bot önceki mesajları unutur.</summary>
    public void GecmisiTemizle()
    {
        _gecmis.Clear();
    }

    /// <summary>Konuşma geçmişini JSON dosyasına yazar.</summary>
    /// <exception cref="ChatServisiException">Dosya yazılamazsa fırlatılır.</exception>
    public async Task GecmisiKaydetAsync(string dosyaYolu)
    {
        try
        {
            string json = JsonSerializer.Serialize(_gecmis, DosyaAyarlari);
            await File.WriteAllTextAsync(dosyaYolu, json);
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
        {
            throw new ChatServisiException("Sohbet dosyaya kaydedilemedi.", hata);
        }
    }

    /// <summary>Kayıtlı bir sohbeti okur ve mevcut geçmişin yerine koyar.</summary>
    /// <exception cref="ChatServisiException">Dosya okunamazsa fırlatılır.</exception>
    public async Task GecmisiYukleAsync(string dosyaYolu)
    {
        List<ChatMesaji>? mesajlar;

        try
        {
            string json = await File.ReadAllTextAsync(dosyaYolu);
            mesajlar = JsonSerializer.Deserialize<List<ChatMesaji>>(json);
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
        {
            throw new ChatServisiException("Sohbet dosyası okunamadı.", hata);
        }
        catch (JsonException hata)
        {
            throw new ChatServisiException("Bu dosya geçerli bir sohbet dosyası değil.", hata);
        }

        if (mesajlar == null || !mesajlar.All(MesajGecerliMi))
        {
            throw new ChatServisiException("Bu dosya geçerli bir sohbet dosyası değil.");
        }

        // Dosya sorunsuz okunduysa eski geçmişin yerine geçer.
        _gecmis.Clear();
        _gecmis.AddRange(mesajlar);
    }

    private static bool MesajGecerliMi(ChatMesaji? mesaj)
    {
        return mesaj is { Rol: "user" or "assistant", Icerik: not null };
    }

    /// <summary>Ollama'da yüklü modellerin adlarını getirir.</summary>
    /// <exception cref="ChatServisiException">Liste alınamazsa fırlatılır.</exception>
    public async Task<List<string>> ModelleriGetirAsync()
    {
        string yanitJson = await IstekGonderAsync(HttpMethod.Get, "/api/tags");

        try
        {
            using JsonDocument belge = JsonDocument.Parse(yanitJson);

            return belge.RootElement
                .GetProperty("models")
                .EnumerateArray()
                .Select(model => model.GetProperty("name").GetString() ?? "")
                .Where(ad => ad.Length > 0)
                .ToList();
        }
        catch (Exception hata) when (hata is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new ChatServisiException("Model listesi okunamadı.", hata);
        }
    }

    /// <summary>Sunucuya istek gönderir ve yanıt metnini döndürür.</summary>
    private async Task<string> IstekGonderAsync(HttpMethod yontem, string yol, string? json = null)
    {
        try
        {
            using var istek = new HttpRequestMessage(yontem, yol);
            if (json != null)
            {
                istek.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }

            using HttpResponseMessage yanit = await _httpClient.SendAsync(istek);

            if (yanit.StatusCode == HttpStatusCode.NotFound)
            {
                throw new ChatServisiException(
                    $"'{Model}' modeli bulunamadı. Yüklemek için: ollama pull {Model}");
            }

            if (!yanit.IsSuccessStatusCode)
            {
                throw new ChatServisiException(
                    $"Sunucu bir hata döndürdü (kod: {(int)yanit.StatusCode}). Lütfen tekrar deneyin.");
            }

            return await yanit.Content.ReadAsStringAsync();
        }
        catch (HttpRequestException hata)
        {
            throw new ChatServisiException(
                $"Sohbet servisine ulaşılamadı ({_httpClient.BaseAddress}). Ollama'nın çalıştığından emin olun.", hata);
        }
        catch (TaskCanceledException hata)
        {
            throw new ChatServisiException(
                "Cevap çok uzun sürdü ve istek iptal edildi. Lütfen tekrar deneyin.", hata);
        }
    }

    /// <summary>Yanıttaki message.content alanını okur.</summary>
    private static string CevabiCoz(string yanitJson)
    {
        string? cevap;

        try
        {
            using JsonDocument belge = JsonDocument.Parse(yanitJson);

            cevap = belge.RootElement
                .GetProperty("message")
                .GetProperty("content")
                .GetString();
        }
        catch (Exception hata) when (hata is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new ChatServisiException("Sunucudan beklenmeyen bir yanıt geldi.", hata);
        }

        if (string.IsNullOrWhiteSpace(cevap))
        {
            throw new ChatServisiException("Model boş bir cevap döndürdü. Lütfen tekrar deneyin.");
        }

        return cevap.Trim();
    }
}
