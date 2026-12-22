namespace TeknikServis.Formlar
{
    partial class EkTeklif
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
            lblBilgi = new Label();
            lblHizmet = new Label();
            cmbHizmet = new ComboBox();
            lblParca = new Label();
            cmbParca = new ComboBox();
            lblAciklama = new Label();
            txtAciklama = new TextBox();
            lblTutar = new Label();
            nudTutar = new TeknikServis.Siniflar.SayiKutusu();
            lblToplam = new Label();
            lblHata = new Label();
            btnIptal = new Button();
            btnKaydet = new Button();
            ((System.ComponentModel.ISupportInitialize)nudTutar).BeginInit();
            SuspendLayout();
            //
            // pnlSerit
            //
            pnlSerit.Dock = DockStyle.Top;
            pnlSerit.Location = new Point(0, 0);
            pnlSerit.Name = "pnlSerit";
            pnlSerit.Size = new Size(460, 4);
            pnlSerit.Tag = "serit";
            //
            // lblBilgi
            //
            lblBilgi.Location = new Point(30, 17);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(400, 58);
            lblBilgi.Text = "";
            //
            // lblHizmet
            //
            lblHizmet.AutoSize = true;
            lblHizmet.Location = new Point(30, 79);
            lblHizmet.Name = "lblHizmet";
            lblHizmet.Tag = "soluk";
            lblHizmet.Text = "İşçilik";
            //
            // cmbHizmet
            //
            cmbHizmet.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHizmet.Location = new Point(30, 104);
            cmbHizmet.Name = "cmbHizmet";
            cmbHizmet.Size = new Size(400, 25);
            cmbHizmet.TabIndex = 0;
            cmbHizmet.SelectedIndexChanged += cmbOge_SelectedIndexChanged;
            //
            // lblParca
            //
            lblParca.AutoSize = true;
            lblParca.Location = new Point(30, 133);
            lblParca.Name = "lblParca";
            lblParca.Tag = "soluk";
            lblParca.Text = "Parça";
            //
            // cmbParca
            //
            cmbParca.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbParca.Location = new Point(30, 158);
            cmbParca.Name = "cmbParca";
            cmbParca.Size = new Size(400, 25);
            cmbParca.TabIndex = 1;
            cmbParca.SelectedIndexChanged += cmbOge_SelectedIndexChanged;
            //
            // lblAciklama
            //
            lblAciklama.AutoSize = true;
            lblAciklama.Location = new Point(30, 187);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Tag = "soluk";
            lblAciklama.Text = "Açıklama (müşteri görür)";
            //
            // txtAciklama
            //
            txtAciklama.Location = new Point(30, 212);
            txtAciklama.MaxLength = 200;
            txtAciklama.Multiline = true;
            txtAciklama.Name = "txtAciklama";
            txtAciklama.ScrollBars = ScrollBars.Vertical;
            txtAciklama.Size = new Size(400, 48);
            txtAciklama.TabIndex = 2;
            //
            // lblTutar
            //
            lblTutar.AutoSize = true;
            lblTutar.Location = new Point(30, 265);
            lblTutar.Name = "lblTutar";
            lblTutar.Tag = "soluk";
            lblTutar.Text = "Ek tutar (₺)";
            //
            // nudTutar
            //
            nudTutar.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            nudTutar.Location = new Point(30, 290);
            nudTutar.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudTutar.Name = "nudTutar";
            nudTutar.Size = new Size(150, 25);
            nudTutar.TabIndex = 3;
            nudTutar.ThousandsSeparator = true;
            nudTutar.ValueChanged += nudTutar_ValueChanged;
            //
            // lblToplam
            //
            lblToplam.Location = new Point(190, 290);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(240, 25);
            lblToplam.Text = "";
            //
            // lblHata
            //
            lblHata.Location = new Point(30, 324);
            lblHata.Name = "lblHata";
            lblHata.Size = new Size(400, 40);
            lblHata.Tag = "hata";
            lblHata.Text = "";
            //
            // btnIptal
            //
            btnIptal.DialogResult = DialogResult.Cancel;
            btnIptal.Location = new Point(150, 376);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(100, 32);
            btnIptal.TabIndex = 5;
            btnIptal.Text = "Vazgeç";
            //
            // btnKaydet
            //
            btnKaydet.Location = new Point(260, 376);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(170, 32);
            btnKaydet.TabIndex = 4;
            btnKaydet.Tag = "vurgu";
            btnKaydet.Text = "Müşteriye gönder";
            btnKaydet.Click += btnKaydet_Click;
            //
            // EkTeklif
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new Size(460, 428);
            Controls.Add(pnlSerit);
            Controls.Add(lblBilgi);
            Controls.Add(lblHizmet);
            Controls.Add(cmbHizmet);
            Controls.Add(lblParca);
            Controls.Add(cmbParca);
            Controls.Add(lblAciklama);
            Controls.Add(txtAciklama);
            Controls.Add(lblTutar);
            Controls.Add(nudTutar);
            Controls.Add(lblToplam);
            Controls.Add(lblHata);
            Controls.Add(btnIptal);
            Controls.Add(btnKaydet);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EkTeklif";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ek teklif";
            Load += EkTeklif_Load;
            ((System.ComponentModel.ISupportInitialize)nudTutar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSerit;
        private Label lblBilgi;
        private Label lblHizmet;
        private ComboBox cmbHizmet;
        private Label lblParca;
        private ComboBox cmbParca;
        private Label lblAciklama;
        private TextBox txtAciklama;
        private Label lblTutar;
        private TeknikServis.Siniflar.SayiKutusu nudTutar;
        private Label lblToplam;
        private Label lblHata;
        private Button btnIptal;
        private Button btnKaydet;
    }
}
