namespace TeknikServis.Ekranlar
{
    partial class Profilim
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                picAvatar?.Image?.Dispose();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            pnlIcerik = new Panel();
            pnlSol = new Panel();
            picAvatar = new PictureBox();
            lblAvatarBuyuk = new Label();
            lblAdGorunen = new Label();
            lblRolGorunen = new Label();
            btnFotoDegistir = new Button();
            pnlSag = new Panel();
            pnlBilgiler = new Panel();
            lblBilgilerBaslik = new Label();
            lblAdSoyad = new Label();
            txtAdSoyad = new TextBox();
            lblKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            lblTelefon = new Label();
            txtTelefon = new TextBox();
            pnlSifre = new Panel();
            lblSifreBaslik = new Label();
            lblEskiSifre = new Label();
            txtEskiSifre = new TextBox();
            lblYeniSifre = new Label();
            txtYeniSifre = new TextBox();
            lblYeniSifre2 = new Label();
            txtYeniSifre2 = new TextBox();
            pnlTema = new Panel();
            lblTemaBaslik = new Label();
            rbAcik = new RadioButton();
            rbKoyu = new RadioButton();
            pnlAlt = new Panel();
            lblMesaj = new Label();
            btnKaydet = new Button();
            pnlIcerik.SuspendLayout();
            pnlSol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar).BeginInit();
            pnlSag.SuspendLayout();
            pnlBilgiler.SuspendLayout();
            pnlSifre.SuspendLayout();
            pnlTema.SuspendLayout();
            pnlAlt.SuspendLayout();
            SuspendLayout();
            //
            // pnlIcerik
            //
            pnlIcerik.AutoScroll = true;
            pnlIcerik.Controls.Add(pnlSag);
            pnlIcerik.Controls.Add(pnlSol);
            pnlIcerik.Dock = DockStyle.Fill;
            pnlIcerik.Location = new Point(0, 0);
            pnlIcerik.Name = "pnlIcerik";
            pnlIcerik.Padding = new Padding(16);
            pnlIcerik.Size = new Size(1000, 616);
            //
            // pnlSol
            //
            pnlSol.BorderStyle = BorderStyle.FixedSingle;
            pnlSol.Controls.Add(btnFotoDegistir);
            pnlSol.Controls.Add(lblRolGorunen);
            pnlSol.Controls.Add(lblAdGorunen);
            pnlSol.Controls.Add(lblAvatarBuyuk);
            pnlSol.Controls.Add(picAvatar);
            pnlSol.Location = new Point(16, 16);
            pnlSol.Name = "pnlSol";
            pnlSol.Size = new Size(256, 360);
            pnlSol.Tag = "yuzey";
            //
            // picAvatar
            //
            picAvatar.Location = new Point(56, 32);
            picAvatar.Name = "picAvatar";
            picAvatar.Size = new Size(144, 144);
            picAvatar.SizeMode = PictureBoxSizeMode.Zoom;
            picAvatar.TabStop = false;
            picAvatar.Visible = false;
            //
            // lblAvatarBuyuk
            //
            lblAvatarBuyuk.Font = new Font("Segoe UI Semibold", 42F, FontStyle.Bold);
            lblAvatarBuyuk.Location = new Point(56, 32);
            lblAvatarBuyuk.Name = "lblAvatarBuyuk";
            lblAvatarBuyuk.Size = new Size(144, 144);
            lblAvatarBuyuk.Tag = "sabit";
            lblAvatarBuyuk.Text = "??";
            lblAvatarBuyuk.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblAdGorunen
            //
            lblAdGorunen.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblAdGorunen.Location = new Point(12, 192);
            lblAdGorunen.Name = "lblAdGorunen";
            lblAdGorunen.Size = new Size(230, 26);
            lblAdGorunen.Text = "Kullanıcı";
            lblAdGorunen.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblRolGorunen
            //
            lblRolGorunen.Location = new Point(12, 220);
            lblRolGorunen.Name = "lblRolGorunen";
            lblRolGorunen.Size = new Size(230, 22);
            lblRolGorunen.Tag = "soluk";
            lblRolGorunen.Text = "Rol";
            lblRolGorunen.TextAlign = ContentAlignment.MiddleCenter;
            //
            // btnFotoDegistir
            //
            btnFotoDegistir.Cursor = Cursors.Hand;
            btnFotoDegistir.Location = new Point(38, 268);
            btnFotoDegistir.Name = "btnFotoDegistir";
            btnFotoDegistir.Size = new Size(180, 34);
            btnFotoDegistir.TabIndex = 0;
            btnFotoDegistir.Text = "Fotoğraf değiştir";
            btnFotoDegistir.Click += btnFotoDegistir_Click;
            //
            // pnlSag
            //
            pnlSag.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSag.Controls.Add(pnlTema);
            pnlSag.Controls.Add(pnlSifre);
            pnlSag.Controls.Add(pnlBilgiler);
            pnlSag.Location = new Point(288, 16);
            pnlSag.Name = "pnlSag";
            pnlSag.Size = new Size(696, 560);
            //
            // pnlBilgiler
            //
            pnlBilgiler.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlBilgiler.BorderStyle = BorderStyle.FixedSingle;
            pnlBilgiler.Controls.Add(txtTelefon);
            pnlBilgiler.Controls.Add(lblTelefon);
            pnlBilgiler.Controls.Add(txtKullaniciAdi);
            pnlBilgiler.Controls.Add(lblKullaniciAdi);
            pnlBilgiler.Controls.Add(txtAdSoyad);
            pnlBilgiler.Controls.Add(lblAdSoyad);
            pnlBilgiler.Controls.Add(lblBilgilerBaslik);
            pnlBilgiler.Location = new Point(0, 0);
            pnlBilgiler.Name = "pnlBilgiler";
            pnlBilgiler.Size = new Size(696, 232);
            pnlBilgiler.Tag = "yuzey";
            //
            // lblBilgilerBaslik
            //
            lblBilgilerBaslik.AutoSize = true;
            lblBilgilerBaslik.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblBilgilerBaslik.Location = new Point(18, 14);
            lblBilgilerBaslik.Name = "lblBilgilerBaslik";
            lblBilgilerBaslik.Text = "Bilgilerim";
            //
            // lblAdSoyad
            //
            lblAdSoyad.AutoSize = true;
            lblAdSoyad.Location = new Point(18, 48);
            lblAdSoyad.Name = "lblAdSoyad";
            lblAdSoyad.Tag = "soluk";
            lblAdSoyad.Text = "Ad soyad";
            //
            // txtAdSoyad
            //
            txtAdSoyad.Location = new Point(20, 70);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(360, 25);
            txtAdSoyad.TabIndex = 1;
            //
            // lblKullaniciAdi
            //
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Location = new Point(18, 106);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Tag = "soluk";
            lblKullaniciAdi.Text = "Kullanıcı adı (değiştirilemez)";
            //
            // txtKullaniciAdi
            //
            txtKullaniciAdi.Location = new Point(20, 128);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.ReadOnly = true;
            txtKullaniciAdi.Size = new Size(360, 25);
            txtKullaniciAdi.TabStop = false;
            //
            // lblTelefon
            //
            lblTelefon.AutoSize = true;
            lblTelefon.Location = new Point(18, 164);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Tag = "soluk";
            lblTelefon.Text = "Telefon";
            //
            // txtTelefon
            //
            txtTelefon.Location = new Point(20, 186);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(360, 25);
            txtTelefon.TabIndex = 2;
            //
            // pnlSifre
            //
            pnlSifre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSifre.BorderStyle = BorderStyle.FixedSingle;
            pnlSifre.Controls.Add(txtYeniSifre2);
            pnlSifre.Controls.Add(lblYeniSifre2);
            pnlSifre.Controls.Add(txtYeniSifre);
            pnlSifre.Controls.Add(lblYeniSifre);
            pnlSifre.Controls.Add(txtEskiSifre);
            pnlSifre.Controls.Add(lblEskiSifre);
            pnlSifre.Controls.Add(lblSifreBaslik);
            pnlSifre.Location = new Point(0, 248);
            pnlSifre.Name = "pnlSifre";
            pnlSifre.Size = new Size(696, 120);
            pnlSifre.Tag = "yuzey";
            pnlSifre.Resize += pnlSifre_Resize;
            //
            // lblSifreBaslik
            //
            lblSifreBaslik.AutoSize = true;
            lblSifreBaslik.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblSifreBaslik.Location = new Point(18, 14);
            lblSifreBaslik.Name = "lblSifreBaslik";
            lblSifreBaslik.Text = "Şifre değiştir (isteğe bağlı)";
            //
            // lblEskiSifre
            //
            lblEskiSifre.AutoSize = true;
            lblEskiSifre.Location = new Point(18, 48);
            lblEskiSifre.Name = "lblEskiSifre";
            lblEskiSifre.Tag = "soluk";
            lblEskiSifre.Text = "Eski şifre";
            //
            // txtEskiSifre
            //
            txtEskiSifre.Location = new Point(20, 70);
            txtEskiSifre.Name = "txtEskiSifre";
            txtEskiSifre.Size = new Size(205, 25);
            txtEskiSifre.TabIndex = 3;
            txtEskiSifre.UseSystemPasswordChar = true;
            //
            // lblYeniSifre
            //
            lblYeniSifre.AutoSize = true;
            lblYeniSifre.Location = new Point(240, 48);
            lblYeniSifre.Name = "lblYeniSifre";
            lblYeniSifre.Tag = "soluk";
            lblYeniSifre.Text = "Yeni şifre";
            //
            // txtYeniSifre
            //
            txtYeniSifre.Location = new Point(242, 70);
            txtYeniSifre.Name = "txtYeniSifre";
            txtYeniSifre.Size = new Size(205, 25);
            txtYeniSifre.TabIndex = 4;
            txtYeniSifre.UseSystemPasswordChar = true;
            //
            // lblYeniSifre2
            //
            lblYeniSifre2.AutoSize = true;
            lblYeniSifre2.Location = new Point(462, 48);
            lblYeniSifre2.Name = "lblYeniSifre2";
            lblYeniSifre2.Tag = "soluk";
            lblYeniSifre2.Text = "Yeni şifre (tekrar)";
            //
            // txtYeniSifre2
            //
            txtYeniSifre2.Location = new Point(464, 70);
            txtYeniSifre2.Name = "txtYeniSifre2";
            txtYeniSifre2.Size = new Size(205, 25);
            txtYeniSifre2.TabIndex = 5;
            txtYeniSifre2.UseSystemPasswordChar = true;
            //
            // pnlTema
            //
            pnlTema.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlTema.BorderStyle = BorderStyle.FixedSingle;
            pnlTema.Controls.Add(rbKoyu);
            pnlTema.Controls.Add(rbAcik);
            pnlTema.Controls.Add(lblTemaBaslik);
            pnlTema.Location = new Point(0, 384);
            pnlTema.Name = "pnlTema";
            pnlTema.Size = new Size(696, 94);
            pnlTema.Tag = "yuzey";
            //
            // lblTemaBaslik
            //
            lblTemaBaslik.AutoSize = true;
            lblTemaBaslik.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblTemaBaslik.Location = new Point(18, 14);
            lblTemaBaslik.Name = "lblTemaBaslik";
            lblTemaBaslik.Text = "Tema";
            //
            // rbAcik
            //
            rbAcik.AutoSize = true;
            rbAcik.Cursor = Cursors.Hand;
            rbAcik.Location = new Point(20, 50);
            rbAcik.Name = "rbAcik";
            rbAcik.Size = new Size(92, 23);
            rbAcik.TabIndex = 6;
            rbAcik.Text = "Açık tema";
            rbAcik.CheckedChanged += TemaSecimiDegisti;
            //
            // rbKoyu
            //
            rbKoyu.AutoSize = true;
            rbKoyu.Cursor = Cursors.Hand;
            rbKoyu.Location = new Point(148, 50);
            rbKoyu.Name = "rbKoyu";
            rbKoyu.Size = new Size(96, 23);
            rbKoyu.TabIndex = 7;
            rbKoyu.Text = "Koyu tema";
            rbKoyu.CheckedChanged += TemaSecimiDegisti;
            //
            // pnlAlt
            //
            pnlAlt.Controls.Add(btnKaydet);
            pnlAlt.Controls.Add(lblMesaj);
            pnlAlt.Dock = DockStyle.Bottom;
            pnlAlt.Location = new Point(0, 616);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Size = new Size(1000, 64);
            //
            // lblMesaj
            //
            lblMesaj.AutoSize = true;
            lblMesaj.Location = new Point(18, 22);
            lblMesaj.Name = "lblMesaj";
            lblMesaj.Tag = "soluk";
            lblMesaj.Text = "";
            //
            // btnKaydet
            //
            btnKaydet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKaydet.Cursor = Cursors.Hand;
            btnKaydet.Location = new Point(844, 14);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(140, 36);
            btnKaydet.TabIndex = 8;
            btnKaydet.Tag = "vurgu";
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // Profilim
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlIcerik);
            Controls.Add(pnlAlt);
            Font = new Font("Segoe UI", 10F);
            Name = "Profilim";
            Size = new Size(1000, 680);
            Load += Profilim_Load;
            pnlIcerik.ResumeLayout(false);
            pnlSol.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picAvatar).EndInit();
            pnlSag.ResumeLayout(false);
            pnlBilgiler.ResumeLayout(false);
            pnlBilgiler.PerformLayout();
            pnlSifre.ResumeLayout(false);
            pnlSifre.PerformLayout();
            pnlTema.ResumeLayout(false);
            pnlTema.PerformLayout();
            pnlAlt.ResumeLayout(false);
            pnlAlt.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlIcerik;
        private Panel pnlSol;
        private PictureBox picAvatar;
        private Label lblAvatarBuyuk;
        private Label lblAdGorunen;
        private Label lblRolGorunen;
        private Button btnFotoDegistir;
        private Panel pnlSag;
        private Panel pnlBilgiler;
        private Label lblBilgilerBaslik;
        private Label lblAdSoyad;
        private TextBox txtAdSoyad;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private Panel pnlSifre;
        private Label lblSifreBaslik;
        private Label lblEskiSifre;
        private TextBox txtEskiSifre;
        private Label lblYeniSifre;
        private TextBox txtYeniSifre;
        private Label lblYeniSifre2;
        private TextBox txtYeniSifre2;
        private Panel pnlTema;
        private Label lblTemaBaslik;
        private RadioButton rbAcik;
        private RadioButton rbKoyu;
        private Panel pnlAlt;
        private Label lblMesaj;
        private Button btnKaydet;
    }
}
