namespace TeknikServis.Formlar
{
    partial class PersonelDuzenle
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                onizleme?.Dispose();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlFoto = new Panel();
            btnFoto = new Button();
            lblAdBaslik = new Label();
            txtAd = new TextBox();
            lblKullaniciBaslik = new Label();
            txtKullanici = new TextBox();
            lblRolBaslik = new Label();
            cmbRol = new ComboBox();
            lblTelefonBaslik = new Label();
            txtTelefon = new TextBox();
            chkSifirla = new CheckBox();
            lblSifreBaslik = new Label();
            txtSifre = new TextBox();
            lblSifreTekrarBaslik = new Label();
            txtSifreTekrar = new TextBox();
            btnKaydet = new Button();
            btnVazgec = new Button();
            SuspendLayout();
            //
            // pnlFoto
            //
            pnlFoto.Location = new Point(24, 22);
            pnlFoto.Name = "pnlFoto";
            pnlFoto.Size = new Size(130, 130);
            pnlFoto.Paint += pnlFoto_Paint;
            //
            // btnFoto
            //
            btnFoto.Location = new Point(24, 162);
            btnFoto.Name = "btnFoto";
            btnFoto.Size = new Size(130, 32);
            btnFoto.TabIndex = 7;
            btnFoto.Text = "Fotoğraf seç";
            btnFoto.Click += btnFoto_Click;
            //
            // lblAdBaslik
            //
            lblAdBaslik.AutoSize = true;
            lblAdBaslik.Location = new Point(176, 18);
            lblAdBaslik.Name = "lblAdBaslik";
            lblAdBaslik.Tag = "soluk";
            lblAdBaslik.Text = "Ad soyad";
            //
            // txtAd
            //
            txtAd.Location = new Point(176, 38);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(260, 25);
            txtAd.TabIndex = 0;
            //
            // lblKullaniciBaslik
            //
            lblKullaniciBaslik.AutoSize = true;
            lblKullaniciBaslik.Location = new Point(176, 72);
            lblKullaniciBaslik.Name = "lblKullaniciBaslik";
            lblKullaniciBaslik.Tag = "soluk";
            lblKullaniciBaslik.Text = "Kullanıcı adı";
            //
            // txtKullanici
            //
            txtKullanici.Location = new Point(176, 92);
            txtKullanici.Name = "txtKullanici";
            txtKullanici.Size = new Size(260, 25);
            txtKullanici.TabIndex = 1;
            //
            // lblRolBaslik
            //
            lblRolBaslik.AutoSize = true;
            lblRolBaslik.Location = new Point(176, 126);
            lblRolBaslik.Name = "lblRolBaslik";
            lblRolBaslik.Tag = "soluk";
            lblRolBaslik.Text = "Rol";
            //
            // cmbRol
            //
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.Items.AddRange(new object[] { "Kabul", "Teknisyen", "Depo", "Müdür" });
            cmbRol.Location = new Point(176, 146);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(260, 25);
            cmbRol.TabIndex = 2;
            //
            // lblTelefonBaslik
            //
            lblTelefonBaslik.AutoSize = true;
            lblTelefonBaslik.Location = new Point(176, 180);
            lblTelefonBaslik.Name = "lblTelefonBaslik";
            lblTelefonBaslik.Tag = "soluk";
            lblTelefonBaslik.Text = "Telefon";
            //
            // txtTelefon
            //
            txtTelefon.Location = new Point(176, 200);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(260, 25);
            txtTelefon.TabIndex = 3;
            //
            // chkSifirla
            //
            chkSifirla.AutoSize = true;
            chkSifirla.Location = new Point(176, 238);
            chkSifirla.Name = "chkSifirla";
            chkSifirla.TabIndex = 4;
            chkSifirla.Text = "Şifreyi sıfırla";
            chkSifirla.CheckedChanged += chkSifirla_CheckedChanged;
            //
            // lblSifreBaslik
            //
            lblSifreBaslik.AutoSize = true;
            lblSifreBaslik.Location = new Point(176, 268);
            lblSifreBaslik.Name = "lblSifreBaslik";
            lblSifreBaslik.Tag = "soluk";
            lblSifreBaslik.Text = "Şifre (en az 4 karakter)";
            //
            // txtSifre
            //
            txtSifre.Location = new Point(176, 288);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(260, 25);
            txtSifre.TabIndex = 5;
            txtSifre.UseSystemPasswordChar = true;
            //
            // lblSifreTekrarBaslik
            //
            lblSifreTekrarBaslik.AutoSize = true;
            lblSifreTekrarBaslik.Location = new Point(176, 322);
            lblSifreTekrarBaslik.Name = "lblSifreTekrarBaslik";
            lblSifreTekrarBaslik.Tag = "soluk";
            lblSifreTekrarBaslik.Text = "Şifre (tekrar)";
            //
            // txtSifreTekrar
            //
            txtSifreTekrar.Location = new Point(176, 342);
            txtSifreTekrar.Name = "txtSifreTekrar";
            txtSifreTekrar.Size = new Size(260, 25);
            txtSifreTekrar.TabIndex = 6;
            txtSifreTekrar.UseSystemPasswordChar = true;
            //
            // btnKaydet
            //
            btnKaydet.Location = new Point(226, 390);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(100, 34);
            btnKaydet.TabIndex = 8;
            btnKaydet.Tag = "vurgu";
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // btnVazgec
            //
            btnVazgec.DialogResult = DialogResult.Cancel;
            btnVazgec.Location = new Point(336, 390);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 9;
            btnVazgec.Text = "Vazgeç";
            //
            // PersonelDuzenle
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnVazgec;
            ClientSize = new Size(462, 442);
            Controls.Add(pnlFoto);
            Controls.Add(btnFoto);
            Controls.Add(lblAdBaslik);
            Controls.Add(txtAd);
            Controls.Add(lblKullaniciBaslik);
            Controls.Add(txtKullanici);
            Controls.Add(lblRolBaslik);
            Controls.Add(cmbRol);
            Controls.Add(lblTelefonBaslik);
            Controls.Add(txtTelefon);
            Controls.Add(chkSifirla);
            Controls.Add(lblSifreBaslik);
            Controls.Add(txtSifre);
            Controls.Add(lblSifreTekrarBaslik);
            Controls.Add(txtSifreTekrar);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PersonelDuzenle";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Personel";
            Load += PersonelDuzenle_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlFoto;
        private Button btnFoto;
        private Label lblAdBaslik;
        private TextBox txtAd;
        private Label lblKullaniciBaslik;
        private TextBox txtKullanici;
        private Label lblRolBaslik;
        private ComboBox cmbRol;
        private Label lblTelefonBaslik;
        private TextBox txtTelefon;
        private CheckBox chkSifirla;
        private Label lblSifreBaslik;
        private TextBox txtSifre;
        private Label lblSifreTekrarBaslik;
        private TextBox txtSifreTekrar;
        private Button btnKaydet;
        private Button btnVazgec;
    }
}
