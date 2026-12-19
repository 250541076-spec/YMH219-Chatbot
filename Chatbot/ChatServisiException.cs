namespace Chatbot;

/// <summary>Mesajı kullanıcıya doğrudan gösterilebilecek servis hatası.</summary>
public class ChatServisiException : Exception
{
    public ChatServisiException(string mesaj, Exception? icHata = null)
        : base(mesaj, icHata)
    {
    }
}
