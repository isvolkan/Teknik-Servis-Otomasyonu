namespace TeknikServis.Formlar.Giris
{
    partial class HizliSorguPaneli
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
            lblSorguBaslik = new Label();
            lblSorguAciklama = new Label();
            lblFisNo = new Label();
            txtFisNo = new TextBox();
            lblTelefon = new Label();
            txtTelefon = new TextBox();
            btnSorgula = new Button();
            lblSonuc = new Label();
            btnIptal = new Button();
            SuspendLayout();
            //
            // lblSorguBaslik
            //
            lblSorguBaslik.AutoSize = true;
            lblSorguBaslik.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblSorguBaslik.Location = new Point(24, 24);
            lblSorguBaslik.Name = "lblSorguBaslik";
            lblSorguBaslik.Text = "Hızlı sorgu";
            //
            // lblSorguAciklama
            //
            lblSorguAciklama.AutoSize = true;
            lblSorguAciklama.Location = new Point(26, 58);
            lblSorguAciklama.MaximumSize = new Size(288, 0);
            lblSorguAciklama.Name = "lblSorguAciklama";
            lblSorguAciklama.Tag = "soluk";
            lblSorguAciklama.Text = "Üye olmadan cihazınızın durumunu görün.";
            //
            // lblFisNo
            //
            lblFisNo.AutoSize = true;
            lblFisNo.Location = new Point(24, 100);
            lblFisNo.Name = "lblFisNo";
            lblFisNo.Text = "Fiş no (örnek: SRV-2026-0001)";
            //
            // txtFisNo
            //
            txtFisNo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFisNo.CharacterCasing = CharacterCasing.Upper;
            txtFisNo.Location = new Point(26, 124);
            txtFisNo.Name = "txtFisNo";
            txtFisNo.PlaceholderText = "SRV-2026-0001";
            txtFisNo.Size = new Size(288, 25);
            txtFisNo.TabIndex = 0;
            //
            // lblTelefon
            //
            lblTelefon.AutoSize = true;
            lblTelefon.Location = new Point(24, 162);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Text = "Telefon";
            //
            // txtTelefon
            //
            txtTelefon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTelefon.Location = new Point(26, 186);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.PlaceholderText = "05xx xxx xx xx";
            txtTelefon.Size = new Size(288, 25);
            txtTelefon.TabIndex = 1;
            //
            // btnSorgula
            //
            btnSorgula.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnSorgula.Location = new Point(26, 256);
            btnSorgula.Name = "btnSorgula";
            btnSorgula.Size = new Size(288, 40);
            btnSorgula.TabIndex = 2;
            btnSorgula.Tag = "vurgu";
            btnSorgula.Text = "Sorgula";
            btnSorgula.Click += btnSorgula_Click;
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
            // lblSonuc
            //
            lblSonuc.AutoSize = true;
            lblSonuc.Location = new Point(24, 222);
            lblSonuc.MaximumSize = new Size(288, 0);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Tag = "hata";
            lblSonuc.Text = "Kayıt bulunamadı";
            lblSonuc.Visible = false;
            //
            // HizliSorguPaneli
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnIptal);
            Controls.Add(lblSonuc);
            Controls.Add(btnSorgula);
            Controls.Add(txtTelefon);
            Controls.Add(lblTelefon);
            Controls.Add(txtFisNo);
            Controls.Add(lblFisNo);
            Controls.Add(lblSorguAciklama);
            Controls.Add(lblSorguBaslik);
            Font = new Font("Segoe UI", 10F);
            Name = "HizliSorguPaneli";
            Size = new Size(340, 568);
            Tag = "yuzey";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSorguBaslik;
        private Label lblSorguAciklama;
        private Label lblFisNo;
        private TextBox txtFisNo;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private Button btnSorgula;
        private Label lblSonuc;
        private Button btnIptal;
    }
}
