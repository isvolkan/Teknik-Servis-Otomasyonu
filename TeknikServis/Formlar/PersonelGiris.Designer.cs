namespace TeknikServis.Formlar
{
    partial class PersonelGiris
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
            // pnlSerit
            //
            pnlSerit.Dock = DockStyle.Top;
            pnlSerit.Name = "pnlSerit";
            pnlSerit.Size = new Size(400, 4);
            pnlSerit.Tag = "serit";
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblBaslik.Location = new Point(30, 24);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "Personel girişi";
            //
            // lblAciklama
            //
            lblAciklama.AutoSize = true;
            lblAciklama.Location = new Point(32, 58);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Tag = "soluk";
            lblAciklama.Text = "Kullanıcı adınız ve şifrenizle giriş yapın.";
            //
            // lblKullaniciAdi
            //
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Location = new Point(30, 96);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Text = "Kullanıcı adı";
            //
            // txtKullaniciAdi
            //
            txtKullaniciAdi.Location = new Point(32, 120);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(336, 25);
            txtKullaniciAdi.TabIndex = 0;
            //
            // lblSifre
            //
            lblSifre.AutoSize = true;
            lblSifre.Location = new Point(30, 158);
            lblSifre.Name = "lblSifre";
            lblSifre.Text = "Şifre";
            //
            // txtSifre
            //
            txtSifre.Location = new Point(32, 182);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(336, 25);
            txtSifre.TabIndex = 1;
            txtSifre.UseSystemPasswordChar = true;
            //
            // lblHata
            //
            lblHata.AutoSize = true;
            lblHata.Location = new Point(30, 218);
            lblHata.Name = "lblHata";
            lblHata.Tag = "hata";
            lblHata.Text = "Kullanıcı adı veya şifre hatalı";
            lblHata.Visible = false;
            //
            // btnGiris
            //
            btnGiris.Location = new Point(208, 252);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(160, 38);
            btnGiris.TabIndex = 2;
            btnGiris.Tag = "vurgu";
            btnGiris.Text = "Giriş yap";
            btnGiris.Click += btnGiris_Click;
            //
            // btnIptal
            //
            btnIptal.DialogResult = DialogResult.Cancel;
            btnIptal.Location = new Point(32, 252);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(110, 38);
            btnIptal.TabIndex = 3;
            btnIptal.Text = "Vazgeç";
            //
            // PersonelGiris
            //
            AcceptButton = btnGiris;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new Size(400, 316);
            Controls.Add(btnIptal);
            Controls.Add(btnGiris);
            Controls.Add(lblHata);
            Controls.Add(txtSifre);
            Controls.Add(lblSifre);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(lblAciklama);
            Controls.Add(lblBaslik);
            Controls.Add(pnlSerit);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PersonelGiris";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Personel girişi";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSerit;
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
