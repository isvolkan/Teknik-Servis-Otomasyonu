namespace TeknikServis.Formlar.Giris
{
    partial class PersonelGirisPaneli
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
            lblAciklama = new Label();
            lblKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            lblSifre = new Label();
            txtSifre = new TextBox();
            lblHata = new Label();
            btnGiris = new Button();
            btnIptal = new Button();
            SuspendLayout();
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblBaslik.Location = new Point(24, 24);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "Personel girişi";
            //
            // lblAciklama
            //
            lblAciklama.AutoSize = true;
            lblAciklama.Location = new Point(26, 58);
            lblAciklama.MaximumSize = new Size(288, 0);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Tag = "soluk";
            lblAciklama.Text = "Kullanıcı adınız ve şifrenizle giriş yapın.";
            //
            // lblKullaniciAdi
            //
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Location = new Point(24, 100);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Text = "Kullanıcı adı";
            //
            // txtKullaniciAdi
            //
            txtKullaniciAdi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKullaniciAdi.Location = new Point(26, 124);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(288, 25);
            txtKullaniciAdi.TabIndex = 0;
            //
            // lblSifre
            //
            lblSifre.AutoSize = true;
            lblSifre.Location = new Point(24, 162);
            lblSifre.Name = "lblSifre";
            lblSifre.Text = "Şifre";
            //
            // txtSifre
            //
            txtSifre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSifre.Location = new Point(26, 186);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(288, 25);
            txtSifre.TabIndex = 1;
            txtSifre.UseSystemPasswordChar = true;
            //
            // lblHata
            //
            lblHata.AutoSize = true;
            lblHata.Location = new Point(24, 222);
            lblHata.MaximumSize = new Size(288, 0);
            lblHata.Name = "lblHata";
            lblHata.Tag = "hata";
            lblHata.Text = "Kullanıcı adı veya şifre hatalı";
            lblHata.Visible = false;
            //
            // btnGiris
            //
            btnGiris.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnGiris.Location = new Point(26, 256);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(288, 40);
            btnGiris.TabIndex = 2;
            btnGiris.Tag = "vurgu";
            btnGiris.Text = "Giriş yap";
            btnGiris.Click += btnGiris_Click;
            //
            // btnIptal
            //
            btnIptal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnIptal.Location = new Point(26, 304);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(288, 38);
            btnIptal.TabIndex = 3;
            btnIptal.Text = "Vazgeç";
            btnIptal.Click += btnIptal_Click;
            //
            // PersonelGirisPaneli
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnIptal);
            Controls.Add(btnGiris);
            Controls.Add(lblHata);
            Controls.Add(txtSifre);
            Controls.Add(lblSifre);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(lblAciklama);
            Controls.Add(lblBaslik);
            Font = new Font("Segoe UI", 10F);
            Name = "PersonelGirisPaneli";
            Size = new Size(340, 568);
            Tag = "yuzey";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAciklama;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblSifre;
        private TextBox txtSifre;
        private Label lblHata;
        private Button btnGiris;
        private Button btnIptal;
    }
}
