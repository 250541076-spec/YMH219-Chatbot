namespace Chatbot;

public partial class AnaForm : Form
{
    private readonly ChatServisi _chatServisi = new();

    public AnaForm()
    {
        InitializeComponent();
    }

    private async void btnGonder_Click(object sender, EventArgs e)
    {
        string metin = txtMesaj.Text.Trim();
        if (metin.Length == 0)
        {
            return;
        }

        MesajYaz("Sen", metin, Color.RoyalBlue);
        txtMesaj.Clear();
        BeklemeDurumu(true);

        try
        {
            string cevap = await _chatServisi.MesajGonderAsync(metin);
            MesajYaz("Bot", cevap, Color.SeaGreen);
        }
        catch (ChatServisiException hata)
        {
            MesajYaz("Hata", hata.Message, Color.Firebrick);

            // Kullanıcı mesajını yeniden yazmadan tekrar deneyebilsin.
            txtMesaj.Text = metin;
        }
        finally
        {
            BeklemeDurumu(false);
        }
    }

    /// <summary>Sohbet alanına renkli başlıkla bir mesaj ekler.</summary>
    private void MesajYaz(string gonderen, string metin, Color renk)
    {
        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.SelectionColor = renk;
        rtbSohbet.AppendText($"{gonderen}: ");
        rtbSohbet.SelectionColor = rtbSohbet.ForeColor;
        rtbSohbet.AppendText(metin + Environment.NewLine + Environment.NewLine);
        rtbSohbet.ScrollToCaret();
    }

    /// <summary>Cevap beklenirken yeni mesaj gönderilmesini engeller.</summary>
    private void BeklemeDurumu(bool bekleniyor)
    {
        btnGonder.Enabled = !bekleniyor;
        txtMesaj.Enabled = !bekleniyor;
        lblDurum.Text = bekleniyor ? "Bot yazıyor..." : "Hazır";

        if (!bekleniyor)
        {
            txtMesaj.Focus();
        }
    }
}
