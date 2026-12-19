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
        SuspendLayout();
        //
        // rtbSohbet
        //
        rtbSohbet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        rtbSohbet.BackColor = Color.White;
        rtbSohbet.Font = new Font("Segoe UI", 11F);
        rtbSohbet.Location = new Point(12, 12);
        rtbSohbet.Name = "rtbSohbet";
        rtbSohbet.ReadOnly = true;
        rtbSohbet.Size = new Size(776, 508);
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
        // AnaForm
        //
        AcceptButton = btnGonder;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 600);
        Controls.Add(lblDurum);
        Controls.Add(btnGonder);
        Controls.Add(txtMesaj);
        Controls.Add(rtbSohbet);
        MinimumSize = new Size(480, 360);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Sohbet Botu";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private RichTextBox rtbSohbet;
    private TextBox txtMesaj;
    private Button btnGonder;
    private Label lblDurum;
}
