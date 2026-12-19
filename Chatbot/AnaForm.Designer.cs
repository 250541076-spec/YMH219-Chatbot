namespace Chatbot;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        rtbSohbet = new RichTextBox();
        txtMesaj = new TextBox();
        btnGonder = new Button();
        lblDurum = new Label();
        lblModel = new Label();
        cmbModel = new ComboBox();
        btnTemizle = new Button();
        btnKaydet = new Button();
        btnAc = new Button();
        SuspendLayout();
        //
        // rtbSohbet
        //
        rtbSohbet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        rtbSohbet.BackColor = Color.White;
        rtbSohbet.Font = new Font("Segoe UI", 11F);
        rtbSohbet.Location = new Point(12, 50);
        rtbSohbet.Name = "rtbSohbet";
        rtbSohbet.ReadOnly = true;
        rtbSohbet.Size = new Size(776, 470);
        rtbSohbet.TabIndex = 2;
        rtbSohbet.Text = "";
        //
        // txtMesaj
        //
        txtMesaj.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtMesaj.Font = new Font("Segoe UI", 11F);
        txtMesaj.Location = new Point(12, 532);
        txtMesaj.Name = "txtMesaj";
        txtMesaj.PlaceholderText = "Mesajınızı yazın...";
        txtMesaj.Size = new Size(670, 27);
        txtMesaj.TabIndex = 0;
        //
        // btnGonder
        //
        btnGonder.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnGonder.Location = new Point(692, 531);
        btnGonder.Name = "btnGonder";
        btnGonder.Size = new Size(96, 29);
        btnGonder.TabIndex = 1;
        btnGonder.Text = "Gönder";
        btnGonder.UseVisualStyleBackColor = true;
        btnGonder.Click += btnGonder_Click;
        //
        // lblDurum
        //
        lblDurum.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblDurum.AutoSize = true;
        lblDurum.Location = new Point(12, 571);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(36, 15);
        lblDurum.TabIndex = 3;
        lblDurum.Text = "Hazır";
        //
        // lblModel
        //
        lblModel.AutoSize = true;
        lblModel.Location = new Point(12, 18);
        lblModel.Name = "lblModel";
        lblModel.Size = new Size(44, 15);
        lblModel.TabIndex = 4;
        lblModel.Text = "Model:";
        //
        // cmbModel
        //
        cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbModel.Location = new Point(62, 14);
        cmbModel.Name = "cmbModel";
        cmbModel.Size = new Size(200, 23);
        cmbModel.TabIndex = 5;
        cmbModel.SelectedIndexChanged += cmbModel_SelectedIndexChanged;
        //
        // btnTemizle
        //
        btnTemizle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnTemizle.Location = new Point(668, 11);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(120, 29);
        btnTemizle.TabIndex = 6;
        btnTemizle.Text = "Geçmişi Temizle";
        btnTemizle.UseVisualStyleBackColor = true;
        btnTemizle.Click += btnTemizle_Click;
        //
        // btnKaydet
        //
        btnKaydet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnKaydet.Location = new Point(464, 11);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(96, 29);
        btnKaydet.TabIndex = 7;
        btnKaydet.Text = "Kaydet";
        btnKaydet.UseVisualStyleBackColor = true;
        btnKaydet.Click += btnKaydet_Click;
        //
        // btnAc
        //
        btnAc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAc.Location = new Point(566, 11);
        btnAc.Name = "btnAc";
        btnAc.Size = new Size(96, 29);
        btnAc.TabIndex = 8;
        btnAc.Text = "Aç";
        btnAc.UseVisualStyleBackColor = true;
        btnAc.Click += btnAc_Click;
        //
        // AnaForm
        //
        AcceptButton = btnGonder;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 600);
        Controls.Add(btnAc);
        Controls.Add(btnKaydet);
        Controls.Add(btnTemizle);
        Controls.Add(cmbModel);
        Controls.Add(lblModel);
        Controls.Add(lblDurum);
        Controls.Add(btnGonder);
        Controls.Add(txtMesaj);
        Controls.Add(rtbSohbet);
        MinimumSize = new Size(640, 360);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Sohbet Botu";
        Load += AnaForm_Load;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private RichTextBox rtbSohbet;
    private TextBox txtMesaj;
    private Button btnGonder;
    private Label lblDurum;
    private Label lblModel;
    private ComboBox cmbModel;
    private Button btnTemizle;
    private Button btnKaydet;
    private Button btnAc;
}
