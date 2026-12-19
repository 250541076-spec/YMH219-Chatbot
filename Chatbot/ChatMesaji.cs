using System.Text.Json.Serialization;

namespace Chatbot;

/// <summary>Konuşmadaki tek bir mesajı temsil eder.</summary>
public class ChatMesaji
{
    /// <summary>Mesajın sahibi: "system", "user" veya "assistant".</summary>
    [JsonPropertyName("role")]
    public string Rol { get; }

    [JsonPropertyName("content")]
    public string Icerik { get; }

    public ChatMesaji(string rol, string icerik)
    {
        Rol = rol;
        Icerik = icerik;
    }
}
