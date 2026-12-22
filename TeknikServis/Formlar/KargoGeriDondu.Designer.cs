namespace TeknikServis.Formlar
{
    partial class KargoGeriDondu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlSerit = new Panel();
            lblBilgi = new Label();
            lblNeden = new Label();
            rdoMusteriHatasi = new RadioButton();
            rdoKargoHatasi = new RadioButton();
            lblAdres = new Label();
            txtAdres = new TextBox();
            lblGerekce = new Label();
            txtGerekce = new TextBox();
            lblUcret = new Label();
            lblHata = new Label();
            btnIptal = new Button();
            btnKaydet = new Button();
            SuspendLayout();
            //
            // pnlSerit
            //
            pnlSerit.Dock = DockStyle.Top;
            pnlSerit.Location = new Point(0, 0);
            pnlSerit.Name = "pnlSerit";
            pnlSerit.Size = new Size(460, 4);
            pnlSerit.Tag = "serit";
            //
            // lblBilgi
            //
            lblBilgi.Location = new Point(30, 17);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(400, 40);
            lblBilgi.Text = "";
            //
            // lblNeden
            //
            lblNeden.AutoSize = true;
            lblNeden.Location = new Point(30, 64);
            lblNeden.Name = "lblNeden";
            lblNeden.Tag = "soluk";
            lblNeden.Text = "Geri dönüş nedeni";
            //
            // rdoMusteriHatasi
            //
            rdoMusteriHatasi.AutoSize = true;
            rdoMusteriHatasi.Checked = true;
            rdoMusteriHatasi.Location = new Point(30, 88);
            rdoMusteriHatasi.Name = "rdoMusteriHatasi";
            rdoMusteriHatasi.TabIndex = 0;
            rdoMusteriHatasi.TabStop = true;
            rdoMusteriHatasi.Text = "Müşteri adres hatası (yeni kargo ücreti alınır)";
            rdoMusteriHatasi.CheckedChanged += rdoNeden_CheckedChanged;
            //
            // rdoKargoHatasi
            //
            rdoKargoHatasi.AutoSize = true;
            rdoKargoHatasi.Location = new Point(30, 114);
            rdoKargoHatasi.Name = "rdoKargoHatasi";
            rdoKargoHatasi.TabIndex = 1;
            rdoKargoHatasi.Text = "Kargo ya da servis kaynaklı (ücretsiz)";
            rdoKargoHatasi.CheckedChanged += rdoNeden_CheckedChanged;
            //
            // lblAdres
            //
            lblAdres.AutoSize = true;
            lblAdres.Location = new Point(30, 148);
            lblAdres.Name = "lblAdres";
            lblAdres.Tag = "soluk";
            lblAdres.Text = "Yeniden gönderim adresi";
            //
            // txtAdres
            //
            txtAdres.Location = new Point(30, 172);
            txtAdres.MaxLength = 300;
            txtAdres.Multiline = true;
            txtAdres.Name = "txtAdres";
            txtAdres.ScrollBars = ScrollBars.Vertical;
            txtAdres.Size = new Size(400, 56);
            txtAdres.TabIndex = 2;
            //
            // lblGerekce
            //
            lblGerekce.AutoSize = true;
            lblGerekce.Location = new Point(30, 238);
            lblGerekce.Name = "lblGerekce";
            lblGerekce.Tag = "soluk";
            lblGerekce.Text = "Gerekçe (yalnız personel görür)";
            //
            // txtGerekce
            //
            txtGerekce.Location = new Point(30, 262);
            txtGerekce.MaxLength = 500;
            txtGerekce.Multiline = true;
            txtGerekce.Name = "txtGerekce";
            txtGerekce.ScrollBars = ScrollBars.Vertical;
            txtGerekce.Size = new Size(400, 56);
            txtGerekce.TabIndex = 3;
            //
            // lblUcret
            //
            lblUcret.Location = new Point(30, 326);
            lblUcret.Name = "lblUcret";
            lblUcret.Size = new Size(400, 22);
            lblUcret.Tag = "soluk";
            lblUcret.Text = "";
            //
            // lblHata
            //
            lblHata.Location = new Point(30, 350);
            lblHata.Name = "lblHata";
            lblHata.Size = new Size(400, 40);
            lblHata.Tag = "hata";
            lblHata.Text = "";
            //
            // btnIptal
            //
            btnIptal.DialogResult = DialogResult.Cancel;
            btnIptal.Location = new Point(210, 396);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(100, 32);
            btnIptal.TabIndex = 5;
            btnIptal.Text = "Vazgeç";
            //
            // btnKaydet
            //
            btnKaydet.Location = new Point(320, 396);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(110, 32);
            btnKaydet.TabIndex = 4;
            btnKaydet.Tag = "vurgu";
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // KargoGeriDondu
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new Size(460, 450);
            Controls.Add(pnlSerit);
            Controls.Add(lblBilgi);
            Controls.Add(lblNeden);
            Controls.Add(rdoMusteriHatasi);
            Controls.Add(rdoKargoHatasi);
            Controls.Add(lblAdres);
            Controls.Add(txtAdres);
            Controls.Add(lblGerekce);
            Controls.Add(txtGerekce);
            Controls.Add(lblUcret);
            Controls.Add(lblHata);
            Controls.Add(btnIptal);
            Controls.Add(btnKaydet);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "KargoGeriDondu";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kargo geri döndü";
            Load += KargoGeriDondu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSerit;
        private Label lblBilgi;
        private Label lblNeden;
        private RadioButton rdoMusteriHatasi;
        private RadioButton rdoKargoHatasi;
        private Label lblAdres;
        private TextBox txtAdres;
        private Label lblGerekce;
        private TextBox txtGerekce;
        private Label lblUcret;
        private Label lblHata;
        private Button btnIptal;
        private Button btnKaydet;
    }
}
