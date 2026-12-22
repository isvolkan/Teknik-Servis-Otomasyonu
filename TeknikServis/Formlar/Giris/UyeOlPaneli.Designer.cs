namespace TeknikServis.Formlar.Giris
{
    partial class UyeOlPaneli
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            lblBaslik = new Label();
            lblHata = new Label();
            btnKaydet = new Button();
            btnIptal = new Button();
            lblAdSoyad = new Label();
            txtAdSoyad = new TextBox();
            lblTelefon = new Label();
            txtTelefon = new TextBox();
            lblFisNo = new Label();
            txtFisNo = new TextBox();
            lblEposta = new Label();
            txtEposta = new TextBox();
            lblAdres = new Label();
            txtAdres = new TextBox();
            lblKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            lblSifre = new Label();
            txtSifre = new TextBox();
            lblSifre2 = new Label();
            txtSifre2 = new TextBox();
            SuspendLayout();
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblBaslik.Location = new Point(24, 24);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "Üye ol";
            //
            // lblAdSoyad
            //
            lblAdSoyad.AutoSize = true;
            lblAdSoyad.Location = new Point(24, 56);
            lblAdSoyad.Name = "lblAdSoyad";
            lblAdSoyad.Text = "Ad soyad";
            //
            // txtAdSoyad
            //
            txtAdSoyad.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAdSoyad.Location = new Point(26, 76);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(288, 25);
            txtAdSoyad.TabIndex = 0;
            //
            // lblTelefon
            //
            lblTelefon.AutoSize = true;
            lblTelefon.Location = new Point(24, 105);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Text = "Telefon";
            //
            // txtTelefon
            //
            txtTelefon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTelefon.Location = new Point(26, 125);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(288, 25);
            txtTelefon.TabIndex = 1;
            //
            // lblFisNo
            //
            lblFisNo.AutoSize = true;
            lblFisNo.Location = new Point(24, 154);
            lblFisNo.Name = "lblFisNo";
            lblFisNo.Text = "Fiş no (varsa)";
            //
            // txtFisNo
            //
            txtFisNo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFisNo.Location = new Point(26, 174);
            txtFisNo.Name = "txtFisNo";
            txtFisNo.PlaceholderText = "Örn. SRV-2026-0003";
            txtFisNo.Size = new Size(288, 25);
            txtFisNo.TabIndex = 2;
            //
            // lblEposta
            //
            lblEposta.AutoSize = true;
            lblEposta.Location = new Point(24, 203);
            lblEposta.Name = "lblEposta";
            lblEposta.Text = "E-posta (isteğe bağlı)";
            //
            // txtEposta
            //
            txtEposta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtEposta.Location = new Point(26, 223);
            txtEposta.Name = "txtEposta";
            txtEposta.Size = new Size(288, 25);
            txtEposta.TabIndex = 3;
            //
            // lblAdres
            //
            lblAdres.AutoSize = true;
            lblAdres.Location = new Point(24, 252);
            lblAdres.Name = "lblAdres";
            lblAdres.Text = "Adres (isteğe bağlı)";
            //
            // txtAdres
            //
            txtAdres.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAdres.Location = new Point(26, 272);
            txtAdres.Name = "txtAdres";
            txtAdres.Size = new Size(288, 25);
            txtAdres.TabIndex = 4;
            //
            // lblKullaniciAdi
            //
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Location = new Point(24, 301);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Text = "Kullanıcı adı";
            //
            // txtKullaniciAdi
            //
            txtKullaniciAdi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKullaniciAdi.Location = new Point(26, 321);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(288, 25);
            txtKullaniciAdi.TabIndex = 5;
            //
            // lblSifre
            //
            lblSifre.AutoSize = true;
            lblSifre.Location = new Point(24, 350);
            lblSifre.Name = "lblSifre";
            lblSifre.Text = "Şifre";
            //
            // txtSifre
            //
            txtSifre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSifre.Location = new Point(26, 370);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(288, 25);
            txtSifre.TabIndex = 6;
            txtSifre.UseSystemPasswordChar = true;
            //
            // lblSifre2
            //
            lblSifre2.AutoSize = true;
            lblSifre2.Location = new Point(24, 399);
            lblSifre2.Name = "lblSifre2";
            lblSifre2.Text = "Şifre (tekrar)";
            //
            // txtSifre2
            //
            txtSifre2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSifre2.Location = new Point(26, 419);
            txtSifre2.Name = "txtSifre2";
            txtSifre2.Size = new Size(288, 25);
            txtSifre2.TabIndex = 7;
            txtSifre2.UseSystemPasswordChar = true;
            //
            // lblHata
            //
            lblHata.AutoSize = true;
            lblHata.Location = new Point(24, 446);
            lblHata.MaximumSize = new Size(288, 0);
            lblHata.Name = "lblHata";
            lblHata.Tag = "hata";
            lblHata.Text = "";
            //
            // btnKaydet
            //
            btnKaydet.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnKaydet.Location = new Point(26, 486);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(288, 36);
            btnKaydet.TabIndex = 8;
            btnKaydet.Tag = "vurgu";
            btnKaydet.Text = "Hesap oluştur";
            btnKaydet.Click += btnKaydet_Click;
            //
            // btnIptal
            //
            btnIptal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnIptal.Location = new Point(26, 528);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(288, 32);
            btnIptal.TabIndex = 9;
            btnIptal.Text = "Vazgeç";
            btnIptal.Click += btnIptal_Click;
            //
            // UyeOlPaneli
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            Controls.Add(btnIptal);
            Controls.Add(btnKaydet);
            Controls.Add(lblHata);
            Controls.Add(txtSifre2);
            Controls.Add(lblSifre2);
            Controls.Add(txtSifre);
            Controls.Add(lblSifre);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(txtAdres);
            Controls.Add(lblAdres);
            Controls.Add(txtEposta);
            Controls.Add(lblEposta);
            Controls.Add(txtFisNo);
            Controls.Add(lblFisNo);
            Controls.Add(txtTelefon);
            Controls.Add(lblTelefon);
            Controls.Add(txtAdSoyad);
            Controls.Add(lblAdSoyad);
            Controls.Add(lblBaslik);
            Font = new Font("Segoe UI", 10F);
            Name = "UyeOlPaneli";
            Size = new Size(340, 568);
            Tag = "yuzey";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblHata;
        private Button btnKaydet;
        private Button btnIptal;
        private Label lblAdSoyad;
        private TextBox txtAdSoyad;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private Label lblFisNo;
        private TextBox txtFisNo;
        private Label lblEposta;
        private TextBox txtEposta;
        private Label lblAdres;
        private TextBox txtAdres;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblSifre;
        private TextBox txtSifre;
        private Label lblSifre2;
        private TextBox txtSifre2;
    }
}
