namespace TeknikServis.Formlar
{
    partial class GirisSecenekleri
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
            pnlBlok = new Panel();
            kartPersonel = new Giris.KartPaneli();
            pnlPersonelSerit = new Panel();
            lblPersonelIkon = new Label();
            lblPersonelBaslik = new Label();
            lblPersonelAlt = new Label();
            kartHizli = new Giris.KartPaneli();
            pnlHizliSerit = new Panel();
            lblHizliIkon = new Label();
            lblHizliBaslik = new Label();
            lblHizliAlt = new Label();
            kartUye = new Giris.KartPaneli();
            pnlUyeSerit = new Panel();
            lblUyeIkon = new Label();
            lblUyeBaslik = new Label();
            lblUyeAlt = new Label();
            kartUyeOl = new Giris.KartPaneli();
            pnlUyeOlSerit = new Panel();
            lblUyeOlIkon = new Label();
            lblUyeOlBaslik = new Label();
            lblUyeOlAlt = new Label();
            pnlSerit = new Panel();
            lblLogoIkon = new Label();
            lblUrun = new Label();
            lblUrunAlt = new Label();
            pnlDurum = new Panel();
            lblHosgeldin = new Label();
            lblTarih = new Label();
            pnlBlok.SuspendLayout();
            kartPersonel.SuspendLayout();
            kartHizli.SuspendLayout();
            kartUye.SuspendLayout();
            kartUyeOl.SuspendLayout();
            pnlDurum.SuspendLayout();
            SuspendLayout();
            //
            // pnlSerit
            //
            pnlSerit.Dock = DockStyle.Top;
            pnlSerit.Name = "pnlSerit";
            pnlSerit.Size = new Size(1000, 4);
            pnlSerit.Tag = "serit";
            //
            // pnlBlok
            //
            pnlBlok.Controls.Add(kartUyeOl);
            pnlBlok.Controls.Add(kartUye);
            pnlBlok.Controls.Add(kartHizli);
            pnlBlok.Controls.Add(kartPersonel);
            pnlBlok.Controls.Add(lblUrunAlt);
            pnlBlok.Controls.Add(lblUrun);
            pnlBlok.Controls.Add(lblLogoIkon);
            pnlBlok.Location = new Point(302, 60);
            pnlBlok.Name = "pnlBlok";
            pnlBlok.Size = new Size(396, 456);
            pnlBlok.TabIndex = 0;
            //
            // lblLogoIkon
            //
            //
            lblLogoIkon.Font = new Font("Segoe MDL2 Assets", 30F);
            lblLogoIkon.Location = new Point(0, 0);
            lblLogoIkon.Name = "lblLogoIkon";
            lblLogoIkon.Size = new Size(64, 64);
            lblLogoIkon.Tag = "ikon";
            lblLogoIkon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblUrun
            //
            lblUrun.AutoSize = true;
            lblUrun.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblUrun.Location = new Point(70, 0);
            lblUrun.Name = "lblUrun";
            lblUrun.Text = "TeknikServis Pro";
            //
            // lblUrunAlt
            //
            lblUrunAlt.AutoSize = true;
            lblUrunAlt.Location = new Point(74, 40);
            lblUrunAlt.Name = "lblUrunAlt";
            lblUrunAlt.Tag = "soluk";
            lblUrunAlt.Text = "Teknik servis ürün takip otomasyonu";
            //
            // kartPersonel
            //
            kartPersonel.BorderStyle = BorderStyle.FixedSingle;
            kartPersonel.Controls.Add(lblPersonelAlt);
            kartPersonel.Controls.Add(lblPersonelBaslik);
            kartPersonel.Controls.Add(lblPersonelIkon);
            kartPersonel.Controls.Add(pnlPersonelSerit);
            kartPersonel.Location = new Point(0, 100);
            kartPersonel.Name = "kartPersonel";
            kartPersonel.Size = new Size(190, 170);
            kartPersonel.TabIndex = 0;
            kartPersonel.Tag = "yuzey";
            //
            // pnlPersonelSerit
            //
            pnlPersonelSerit.Dock = DockStyle.Top;
            pnlPersonelSerit.Name = "pnlPersonelSerit";
            pnlPersonelSerit.Size = new Size(188, 4);
            pnlPersonelSerit.Tag = "serit";
            //
            // lblPersonelIkon
            //
            lblPersonelIkon.Font = new Font("Segoe MDL2 Assets", 30F);
            lblPersonelIkon.Location = new Point(0, 26);
            lblPersonelIkon.Name = "lblPersonelIkon";
            lblPersonelIkon.Size = new Size(188, 56);
            lblPersonelIkon.Tag = "ikon";
            lblPersonelIkon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblPersonelBaslik
            //
            lblPersonelBaslik.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblPersonelBaslik.Location = new Point(0, 90);
            lblPersonelBaslik.Name = "lblPersonelBaslik";
            lblPersonelBaslik.Size = new Size(188, 26);
            lblPersonelBaslik.Text = "Personel girişi";
            lblPersonelBaslik.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblPersonelAlt
            //
            lblPersonelAlt.Location = new Point(0, 118);
            lblPersonelAlt.Name = "lblPersonelAlt";
            lblPersonelAlt.Size = new Size(188, 22);
            lblPersonelAlt.Tag = "soluk";
            lblPersonelAlt.Text = "Kullanıcı adı ve şifre";
            lblPersonelAlt.TextAlign = ContentAlignment.MiddleCenter;
            //
            // kartHizli
            //
            kartHizli.BorderStyle = BorderStyle.FixedSingle;
            kartHizli.Controls.Add(lblHizliAlt);
            kartHizli.Controls.Add(lblHizliBaslik);
            kartHizli.Controls.Add(lblHizliIkon);
            kartHizli.Controls.Add(pnlHizliSerit);
            kartHizli.Location = new Point(206, 100);
            kartHizli.Name = "kartHizli";
            kartHizli.Size = new Size(190, 170);
            kartHizli.TabIndex = 1;
            kartHizli.Tag = "yuzey";
            //
            // pnlHizliSerit
            //
            pnlHizliSerit.Dock = DockStyle.Top;
            pnlHizliSerit.Name = "pnlHizliSerit";
            pnlHizliSerit.Size = new Size(188, 4);
            pnlHizliSerit.Tag = "serit";
            //
            // lblHizliIkon
            //
            lblHizliIkon.Font = new Font("Segoe MDL2 Assets", 30F);
            lblHizliIkon.Location = new Point(0, 26);
            lblHizliIkon.Name = "lblHizliIkon";
            lblHizliIkon.Size = new Size(188, 56);
            lblHizliIkon.Tag = "ikon";
            lblHizliIkon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblHizliBaslik
            //
            lblHizliBaslik.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblHizliBaslik.Location = new Point(0, 90);
            lblHizliBaslik.Name = "lblHizliBaslik";
            lblHizliBaslik.Size = new Size(188, 26);
            lblHizliBaslik.Text = "Hızlı sorgu";
            lblHizliBaslik.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblHizliAlt
            //
            lblHizliAlt.Location = new Point(0, 118);
            lblHizliAlt.Name = "lblHizliAlt";
            lblHizliAlt.Size = new Size(188, 22);
            lblHizliAlt.Tag = "soluk";
            lblHizliAlt.Text = "Fiş no + telefon";
            lblHizliAlt.TextAlign = ContentAlignment.MiddleCenter;
            //
            // kartUye
            //
            kartUye.BorderStyle = BorderStyle.FixedSingle;
            kartUye.Controls.Add(lblUyeAlt);
            kartUye.Controls.Add(lblUyeBaslik);
            kartUye.Controls.Add(lblUyeIkon);
            kartUye.Controls.Add(pnlUyeSerit);
            kartUye.Location = new Point(0, 286);
            kartUye.Name = "kartUye";
            kartUye.Size = new Size(190, 170);
            kartUye.TabIndex = 2;
            kartUye.Tag = "yuzey";
            //
            // pnlUyeSerit
            //
            pnlUyeSerit.Dock = DockStyle.Top;
            pnlUyeSerit.Name = "pnlUyeSerit";
            pnlUyeSerit.Size = new Size(188, 4);
            pnlUyeSerit.Tag = "serit";
            //
            // lblUyeIkon
            //
            lblUyeIkon.Font = new Font("Segoe MDL2 Assets", 30F);
            lblUyeIkon.Location = new Point(0, 26);
            lblUyeIkon.Name = "lblUyeIkon";
            lblUyeIkon.Size = new Size(188, 56);
            lblUyeIkon.Tag = "ikon";
            lblUyeIkon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblUyeBaslik
            //
            lblUyeBaslik.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblUyeBaslik.Location = new Point(0, 90);
            lblUyeBaslik.Name = "lblUyeBaslik";
            lblUyeBaslik.Size = new Size(188, 26);
            lblUyeBaslik.Text = "Üye girişi";
            lblUyeBaslik.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblUyeAlt
            //
            lblUyeAlt.Location = new Point(0, 118);
            lblUyeAlt.Name = "lblUyeAlt";
            lblUyeAlt.Size = new Size(188, 22);
            lblUyeAlt.Tag = "soluk";
            lblUyeAlt.Text = "Cihazlarınızı takip edin";
            lblUyeAlt.TextAlign = ContentAlignment.MiddleCenter;
            //
            // kartUyeOl
            //
            kartUyeOl.BorderStyle = BorderStyle.FixedSingle;
            kartUyeOl.Controls.Add(lblUyeOlAlt);
            kartUyeOl.Controls.Add(lblUyeOlBaslik);
            kartUyeOl.Controls.Add(lblUyeOlIkon);
            kartUyeOl.Controls.Add(pnlUyeOlSerit);
            kartUyeOl.Location = new Point(206, 286);
            kartUyeOl.Name = "kartUyeOl";
            kartUyeOl.Size = new Size(190, 170);
            kartUyeOl.TabIndex = 3;
            kartUyeOl.Tag = "yuzey";
            //
            // pnlUyeOlSerit
            //
            pnlUyeOlSerit.Dock = DockStyle.Top;
            pnlUyeOlSerit.Name = "pnlUyeOlSerit";
            pnlUyeOlSerit.Size = new Size(188, 4);
            pnlUyeOlSerit.Tag = "serit";
            //
            // lblUyeOlIkon
            //
            lblUyeOlIkon.Font = new Font("Segoe MDL2 Assets", 30F);
            lblUyeOlIkon.Location = new Point(0, 26);
            lblUyeOlIkon.Name = "lblUyeOlIkon";
            lblUyeOlIkon.Size = new Size(188, 56);
            lblUyeOlIkon.Tag = "ikon";
            lblUyeOlIkon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblUyeOlBaslik
            //
            lblUyeOlBaslik.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblUyeOlBaslik.Location = new Point(0, 90);
            lblUyeOlBaslik.Name = "lblUyeOlBaslik";
            lblUyeOlBaslik.Size = new Size(188, 26);
            lblUyeOlBaslik.Text = "Üye ol";
            lblUyeOlBaslik.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblUyeOlAlt
            //
            lblUyeOlAlt.Location = new Point(0, 118);
            lblUyeOlAlt.Name = "lblUyeOlAlt";
            lblUyeOlAlt.Size = new Size(188, 22);
            lblUyeOlAlt.Tag = "soluk";
            lblUyeOlAlt.Text = "Yeni müşteri hesabı";
            lblUyeOlAlt.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pnlDurum
            //
            pnlDurum.Controls.Add(lblHosgeldin);
            pnlDurum.Controls.Add(lblTarih);
            pnlDurum.Dock = DockStyle.Bottom;
            pnlDurum.Name = "pnlDurum";
            pnlDurum.Padding = new Padding(12, 0, 12, 0);
            pnlDurum.Size = new Size(1000, 28);
            pnlDurum.Tag = "bar";
            //
            // lblHosgeldin
            //
            lblHosgeldin.Dock = DockStyle.Fill;
            lblHosgeldin.Name = "lblHosgeldin";
            lblHosgeldin.Tag = "soluk";
            lblHosgeldin.Text = "Hoş geldiniz · giriş türünü seçin";
            lblHosgeldin.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblTarih
            //
            lblTarih.Dock = DockStyle.Right;
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(120, 28);
            lblTarih.Tag = "soluk";
            lblTarih.Text = "01.01.2026";
            lblTarih.TextAlign = ContentAlignment.MiddleRight;
            //
            // GirisSecenekleri
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(pnlBlok);
            Controls.Add(pnlDurum);
            Controls.Add(pnlSerit);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "GirisSecenekleri";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TeknikServis Pro — Giriş";
            kartPersonel.ResumeLayout(false);
            kartHizli.ResumeLayout(false);
            kartUye.ResumeLayout(false);
            kartUyeOl.ResumeLayout(false);
            pnlDurum.ResumeLayout(false);
            pnlBlok.ResumeLayout(false);
            pnlBlok.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlBlok;
        private Giris.KartPaneli kartPersonel;
        private Panel pnlPersonelSerit;
        private Label lblPersonelIkon;
        private Label lblPersonelBaslik;
        private Label lblPersonelAlt;
        private Giris.KartPaneli kartHizli;
        private Panel pnlHizliSerit;
        private Label lblHizliIkon;
        private Label lblHizliBaslik;
        private Label lblHizliAlt;
        private Giris.KartPaneli kartUye;
        private Panel pnlUyeSerit;
        private Label lblUyeIkon;
        private Label lblUyeBaslik;
        private Label lblUyeAlt;
        private Giris.KartPaneli kartUyeOl;
        private Panel pnlUyeOlSerit;
        private Label lblUyeOlIkon;
        private Label lblUyeOlBaslik;
        private Label lblUyeOlAlt;
        private Panel pnlSerit;
        private Label lblLogoIkon;
        private Label lblUrun;
        private Label lblUrunAlt;
        private Panel pnlDurum;
        private Label lblHosgeldin;
        private Label lblTarih;
    }
}
