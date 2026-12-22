namespace TeknikServis.Formlar
{
    partial class UyeOl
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
            // pnlSerit
            //
            pnlSerit.Dock = DockStyle.Top;
            pnlSerit.Name = "pnlSerit";
            pnlSerit.Size = new Size(420, 4);
            pnlSerit.Tag = "serit";
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblBaslik.Location = new Point(30, 22);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "Üye ol";
            //
            // lblAdSoyad
            //
            lblAdSoyad.AutoSize = true;
            lblAdSoyad.Location = new Point(30, 64);
            lblAdSoyad.Name = "lblAdSoyad";
            lblAdSoyad.Text = "Ad soyad";
            //
            // txtAdSoyad
            //
            txtAdSoyad.Location = new Point(32, 86);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(356, 25);
            txtAdSoyad.TabIndex = 0;
            //
            // lblTelefon
            //
            lblTelefon.AutoSize = true;
            lblTelefon.Location = new Point(30, 120);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Text = "Telefon";
            //
            // txtTelefon
            //
            txtTelefon.Location = new Point(32, 142);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(356, 25);
            txtTelefon.TabIndex = 1;
            //
            // lblFisNo
            //
            lblFisNo.AutoSize = true;
            lblFisNo.Location = new Point(30, 176);
            lblFisNo.Name = "lblFisNo";
            lblFisNo.Text = "Fiş no (varsa)";
            //
            // txtFisNo
            //
            txtFisNo.Location = new Point(32, 198);
            txtFisNo.Name = "txtFisNo";
            txtFisNo.PlaceholderText = "Örn. SRV-2026-0003";
            txtFisNo.Size = new Size(356, 25);
            txtFisNo.TabIndex = 2;
            //
            // lblEposta
            //
            lblEposta.AutoSize = true;
            lblEposta.Location = new Point(30, 232);
            lblEposta.Name = "lblEposta";
            lblEposta.Text = "E-posta (isteğe bağlı)";
            //
            // txtEposta
            //
            txtEposta.Location = new Point(32, 254);
            txtEposta.Name = "txtEposta";
            txtEposta.Size = new Size(356, 25);
            txtEposta.TabIndex = 3;
            //
            // lblAdres
            //
            lblAdres.AutoSize = true;
            lblAdres.Location = new Point(30, 288);
            lblAdres.Name = "lblAdres";
            lblAdres.Text = "Adres (isteğe bağlı)";
            //
            // txtAdres
            //
            txtAdres.Location = new Point(32, 310);
            txtAdres.Name = "txtAdres";
            txtAdres.Size = new Size(356, 25);
            txtAdres.TabIndex = 4;
            //
            // lblKullaniciAdi
            //
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Location = new Point(30, 344);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Text = "Kullanıcı adı";
            //
            // txtKullaniciAdi
            //
            txtKullaniciAdi.Location = new Point(32, 366);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(356, 25);
            txtKullaniciAdi.TabIndex = 5;
            //
            // lblSifre
            //
            lblSifre.AutoSize = true;
            lblSifre.Location = new Point(30, 400);
            lblSifre.Name = "lblSifre";
            lblSifre.Text = "Şifre";
            //
            // txtSifre
            //
            txtSifre.Location = new Point(32, 422);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(356, 25);
            txtSifre.TabIndex = 6;
            txtSifre.UseSystemPasswordChar = true;
            //
            // lblSifre2
            //
            lblSifre2.AutoSize = true;
            lblSifre2.Location = new Point(30, 456);
            lblSifre2.Name = "lblSifre2";
            lblSifre2.Text = "Şifre (tekrar)";
            //
            // txtSifre2
            //
            txtSifre2.Location = new Point(32, 478);
            txtSifre2.Name = "txtSifre2";
            txtSifre2.Size = new Size(356, 25);
            txtSifre2.TabIndex = 7;
            txtSifre2.UseSystemPasswordChar = true;
            //
            // lblHata
            //
            lblHata.AutoSize = true;
            lblHata.Location = new Point(30, 514);
            lblHata.MaximumSize = new Size(360, 0);
            lblHata.Name = "lblHata";
            lblHata.Tag = "hata";
            lblHata.Text = "";
            //
            // btnKaydet
            //
            btnKaydet.Location = new Point(228, 556);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(160, 38);
            btnKaydet.TabIndex = 8;
            btnKaydet.Tag = "vurgu";
            btnKaydet.Text = "Hesap oluştur";
            btnKaydet.Click += btnKaydet_Click;
            //
            // btnIptal
            //
            btnIptal.DialogResult = DialogResult.Cancel;
            btnIptal.Location = new Point(32, 556);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(110, 38);
            btnIptal.TabIndex = 9;
            btnIptal.Text = "Vazgeç";
            //
            // UyeOl
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new Size(420, 620);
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
            Controls.Add(pnlSerit);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "UyeOl";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Üye ol";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSerit;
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
