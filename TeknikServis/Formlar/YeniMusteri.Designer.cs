namespace TeknikServis.Formlar
{
    partial class YeniMusteri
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
            lblAd = new Label();
            txtAd = new TextBox();
            lblTelefon = new Label();
            txtTelefon = new TextBox();
            lblEposta = new Label();
            txtEposta = new TextBox();
            lblAdres = new Label();
            txtAdres = new TextBox();
            lblHata = new Label();
            btnIptal = new Button();
            btnKaydet = new Button();
            SuspendLayout();
            //
            // pnlSerit
            //
            pnlSerit.Location = new Point(0, 0);
            pnlSerit.Name = "pnlSerit";
            pnlSerit.Size = new Size(420, 4);
            pnlSerit.Dock = DockStyle.Top;
            pnlSerit.Tag = "serit";
            //
            // lblAd
            //
            lblAd.Location = new Point(30, 17);
            lblAd.Name = "lblAd";
            lblAd.AutoSize = true;
            lblAd.Tag = "soluk";
            lblAd.Text = "Ad soyad";
            //
            // txtAd
            //
            txtAd.Location = new Point(30, 42);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(360, 25);
            txtAd.TabIndex = 0;
            //
            // lblTelefon
            //
            lblTelefon.Location = new Point(30, 77);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.AutoSize = true;
            lblTelefon.Tag = "soluk";
            lblTelefon.Text = "Telefon";
            //
            // txtTelefon
            //
            txtTelefon.Location = new Point(30, 102);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(360, 25);
            txtTelefon.TabIndex = 1;
            //
            // lblEposta
            //
            lblEposta.Location = new Point(30, 137);
            lblEposta.Name = "lblEposta";
            lblEposta.AutoSize = true;
            lblEposta.Tag = "soluk";
            lblEposta.Text = "E-posta (isteğe bağlı)";
            //
            // txtEposta
            //
            txtEposta.Location = new Point(30, 162);
            txtEposta.Name = "txtEposta";
            txtEposta.Size = new Size(360, 25);
            txtEposta.TabIndex = 2;
            //
            // lblAdres
            //
            lblAdres.Location = new Point(30, 197);
            lblAdres.Name = "lblAdres";
            lblAdres.AutoSize = true;
            lblAdres.Tag = "soluk";
            lblAdres.Text = "Adres (isteğe bağlı)";
            //
            // txtAdres
            //
            txtAdres.Location = new Point(30, 222);
            txtAdres.Name = "txtAdres";
            txtAdres.Size = new Size(360, 70);
            txtAdres.Multiline = true;
            txtAdres.ScrollBars = ScrollBars.Vertical;
            txtAdres.TabIndex = 3;
            //
            // lblHata
            //
            lblHata.Location = new Point(30, 310);
            lblHata.Name = "lblHata";
            lblHata.AutoSize = true;
            lblHata.MaximumSize = new Size(360, 0);
            lblHata.Tag = "hata";
            lblHata.Text = "";
            //
            // btnIptal
            //
            btnIptal.Location = new Point(170, 354);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(100, 32);
            btnIptal.DialogResult = DialogResult.Cancel;
            btnIptal.TabIndex = 4;
            btnIptal.Text = "İptal";
            //
            // btnKaydet
            //
            btnKaydet.Location = new Point(280, 354);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(110, 32);
            btnKaydet.TabIndex = 5;
            btnKaydet.Tag = "vurgu";
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // YeniMusteri
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 420);
            Controls.Add(pnlSerit);
            Controls.Add(lblAd);
            Controls.Add(txtAd);
            Controls.Add(lblTelefon);
            Controls.Add(txtTelefon);
            Controls.Add(lblEposta);
            Controls.Add(txtEposta);
            Controls.Add(lblAdres);
            Controls.Add(txtAdres);
            Controls.Add(lblHata);
            Controls.Add(btnIptal);
            Controls.Add(btnKaydet);
            Font = new Font("Segoe UI", 10F);
            Name = "YeniMusteri";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Yeni müşteri";
            AcceptButton = btnKaydet;
            CancelButton = btnIptal;
            Load += YeniMusteri_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSerit;
        private Label lblAd;
        private TextBox txtAd;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private Label lblEposta;
        private TextBox txtEposta;
        private Label lblAdres;
        private TextBox txtAdres;
        private Label lblHata;
        private Button btnIptal;
        private Button btnKaydet;
    }
}
