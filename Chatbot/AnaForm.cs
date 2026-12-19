namespace Chatbot;

public partial class AnaForm : Form
{
    private readonly ChatServisi _chatServisi = new();

    public AnaForm()
    {
        InitializeComponent();
        cmbModel.Items.Add(_chatServisi.Model);
        cmbModel.SelectedIndex = 0;
    }

    private async void AnaForm_Load(object sender, EventArgs e)
    {
        try
        {
            List<string> modeller = await _chatServisi.ModelleriGetirAsync();

            foreach (string model in modeller)
            {
                if (!cmbModel.Items.Contains(model))
                {
                    cmbModel.Items.Add(model);
                }
            }
        }
        catch (ChatServisiException hata)
        {
            MesajYaz("Hata", hata.Message, Color.Firebrick);
        }
    }

    private void cmbModel_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cmbModel.SelectedItem is string model)
        {
            _chatServisi.Model = model;
        }
    }

    private void btnTemizle_Click(object sender, EventArgs e)
    {
        DialogResult secim = MessageBox.Show(
            "Konuşma geçmişi silinsin mi?",
            "Geçmişi Temizle",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (secim == DialogResult.Yes)
        {
            _chatServisi.GecmisiTemizle();
            rtbSohbet.Clear();
            txtMesaj.Focus();
        }
    }

    private async void btnKaydet_Click(object sender, EventArgs e)
    {
        if (_chatServisi.Gecmis.Count == 0)
        {
            MessageBox.Show("Kaydedilecek bir konuşma yok.", "Sohbeti Kaydet");
            return;
        }

        using var pencere = new SaveFileDialog
        {
            Filter = "Sohbet dosyası (*.json)|*.json",
            FileName = $"sohbet-{DateTime.Now:yyyy-MM-dd-HHmm}.json"
        };

        if (pencere.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            await _chatServisi.GecmisiKaydetAsync(pencere.FileName);
            lblDurum.Text = "Sohbet kaydedildi";
        }
        catch (ChatServisiException hata)
        {
            MesajYaz("Hata", hata.Message, Color.Firebrick);
        }
    }

    private async void btnAc_Click(object sender, EventArgs e)
    {
        using var pencere = new OpenFileDialog
        {
            Filter = "Sohbet dosyası (*.json)|*.json"
        };

        if (pencere.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            await _chatServisi.GecmisiYukleAsync(pencere.FileName);
            GecmisiGoster();
            lblDurum.Text = "Sohbet açıldı";
        }
        catch (ChatServisiException hata)
        {
            MesajYaz("Hata", hata.Message, Color.Firebrick);
        }
    }

    private async void btnGonder_Click(object sender, EventArgs e)
    {
        string metin = txtMesaj.Text.Trim();
        if (metin.Length == 0)
        {
            return;
        }

        KullaniciMesajiYaz(metin);
        txtMesaj.Clear();
        BeklemeDurumu(true);

        try
        {
            string cevap = await _chatServisi.MesajGonderAsync(metin);
            BotMesajiYaz(cevap);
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

    /// <summary>Sohbet alanını servisteki geçmişe göre yeniden yazar.</summary>
    private void GecmisiGoster()
    {
        rtbSohbet.Clear();

        foreach (ChatMesaji mesaj in _chatServisi.Gecmis)
        {
            if (mesaj.Rol == "user")
            {
                KullaniciMesajiYaz(mesaj.Icerik);
            }
            else
            {
                BotMesajiYaz(mesaj.Icerik);
            }
        }
    }

    private void KullaniciMesajiYaz(string metin) => MesajYaz("Sen", metin, Color.RoyalBlue);

    private void BotMesajiYaz(string metin) => MesajYaz("Bot", metin, Color.SeaGreen);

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
        cmbModel.Enabled = !bekleniyor;
        btnTemizle.Enabled = !bekleniyor;
        btnKaydet.Enabled = !bekleniyor;
        btnAc.Enabled = !bekleniyor;
        lblDurum.Text = bekleniyor ? "Bot yazıyor..." : "Hazır";

        if (!bekleniyor)
        {
            txtMesaj.Focus();
        }
    }
}
