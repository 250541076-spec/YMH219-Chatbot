using System.Net;
using System.Text;
using System.Text.Json;

namespace Chatbot;

/// <summary>Ollama ile iletişimi ve konuşma geçmişini yönetir.</summary>
public class ChatServisi
{
    private readonly HttpClient _httpClient;
    private readonly List<ChatMesaji> _gecmis = new();

    /// <summary>Cevap üretecek modelin adı.</summary>
    public string Model { get; set; } = "gemma3:4b";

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
        var gonderilecekler = new List<ChatMesaji>(_gecmis) { kullaniciMesaji };

        string json = JsonSerializer.Serialize(new
        {
            model = Model,
            messages = gonderilecekler,
            stream = false
        });

        string yanitJson = await IstekGonderAsync(json);
        string cevap = CevabiCoz(yanitJson);

        // İstek başarısız olursa buraya gelinmez, geçmiş bozulmaz.
        _gecmis.Add(kullaniciMesaji);
        _gecmis.Add(new ChatMesaji("assistant", cevap));

        return cevap;
    }

    /// <summary>JSON gövdeyi sunucuya POST eder ve yanıt metnini döndürür.</summary>
    private async Task<string> IstekGonderAsync(string json)
    {
        try
        {
            using var govde = new StringContent(json, Encoding.UTF8, "application/json");
            using HttpResponseMessage yanit = await _httpClient.PostAsync("/api/chat", govde);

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
