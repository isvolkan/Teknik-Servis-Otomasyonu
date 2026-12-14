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
            lblAdSoyad.Location = new Point(24, 70);
            lblAdSoyad.Name = "lblAdSoyad";
            lblAdSoyad.Text = "Ad soyad";
            //
            // txtAdSoyad
            //
            txtAdSoyad.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAdSoyad.Location = new Point(26, 92);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(288, 25);
            txtAdSoyad.TabIndex = 0;
            //
            // lblTelefon
            //
            lblTelefon.AutoSize = true;
            lblTelefon.Location = new Point(24, 126);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Text = "Telefon";
            //
            // txtTelefon
            //
            txtTelefon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTelefon.Location = new Point(26, 148);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(288, 25);
            txtTelefon.TabIndex = 1;
            //
            // lblKullaniciAdi
            //
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Location = new Point(24, 182);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Text = "Kullanıcı adı";
            //
            // txtKullaniciAdi
            //
            txtKullaniciAdi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKullaniciAdi.Location = new Point(26, 204);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(288, 25);
            txtKullaniciAdi.TabIndex = 2;
            //
            // lblSifre
            //
            lblSifre.AutoSize = true;
            lblSifre.Location = new Point(24, 238);
            lblSifre.Name = "lblSifre";
            lblSifre.Text = "Şifre";
            //
            // txtSifre
            //
            txtSifre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSifre.Location = new Point(26, 260);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(288, 25);
            txtSifre.TabIndex = 3;
            txtSifre.UseSystemPasswordChar = true;
            //
            // lblSifre2
            //
            lblSifre2.AutoSize = true;
            lblSifre2.Location = new Point(24, 294);
            lblSifre2.Name = "lblSifre2";
            lblSifre2.Text = "Şifre (tekrar)";
            //
            // txtSifre2
            //
            txtSifre2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSifre2.Location = new Point(26, 316);
            txtSifre2.Name = "txtSifre2";
            txtSifre2.Size = new Size(288, 25);
            txtSifre2.TabIndex = 4;
            txtSifre2.UseSystemPasswordChar = true;
            //
            // lblHata
            //
            lblHata.AutoSize = true;
            lblHata.Location = new Point(24, 352);
            lblHata.MaximumSize = new Size(288, 0);
            lblHata.Name = "lblHata";
            lblHata.Tag = "hata";
            lblHata.Text = "";
            //
            // btnKaydet
            //
            btnKaydet.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnKaydet.Location = new Point(26, 386);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(288, 40);
            btnKaydet.TabIndex = 5;
            btnKaydet.Tag = "vurgu";
            btnKaydet.Text = "Hesap oluştur";
            btnKaydet.Click += btnKaydet_Click;
            //
            // btnIptal
            //
            btnIptal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnIptal.Location = new Point(26, 434);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(288, 38);
            btnIptal.TabIndex = 6;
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
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblSifre;
        private TextBox txtSifre;
        private Label lblSifre2;
        private TextBox txtSifre2;
    }
}
