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

    public ChatServisi(string sunucuAdresi = "http://localhost:11434")
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(sunucuAdresi),
            // Model ilk istekte belleğe yüklendiği için cevap gecikebilir.
            Timeout = TimeSpan.FromMinutes(2)
        };
    }

    /// <summary>Mesajı geçmişle birlikte modele gönderir ve cevabı döndürür.</summary>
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

        using var govde = new StringContent(json, Encoding.UTF8, "application/json");
        using HttpResponseMessage yanit = await _httpClient.PostAsync("/api/chat", govde);
        yanit.EnsureSuccessStatusCode();

        string yanitJson = await yanit.Content.ReadAsStringAsync();
        string cevap = CevabiCoz(yanitJson);

        // İstek başarısız olursa buraya gelinmez, geçmiş bozulmaz.
        _gecmis.Add(kullaniciMesaji);
        _gecmis.Add(new ChatMesaji("assistant", cevap));

        return cevap;
    }

    /// <summary>Yanıttaki message.content alanını okur.</summary>
    private static string CevabiCoz(string yanitJson)
    {
        using JsonDocument belge = JsonDocument.Parse(yanitJson);

        string? cevap = belge.RootElement
            .GetProperty("message")
            .GetProperty("content")
            .GetString();

        return cevap?.Trim() ?? "";
    }
}
