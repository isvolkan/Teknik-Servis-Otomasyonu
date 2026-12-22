namespace TeknikServis.Formlar
{
    partial class StokSiparisi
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
            lblParca = new Label();
            lblStok = new Label();
            lblAdet = new Label();
            nudAdet = new TeknikServis.Siniflar.SayiKutusu();
            lblTedarikci = new Label();
            txtTedarikci = new TextBox();
            lblHata = new Label();
            btnIptal = new Button();
            btnTamam = new Button();
            ((System.ComponentModel.ISupportInitialize)nudAdet).BeginInit();
            SuspendLayout();
            //
            // pnlSerit
            //
            pnlSerit.Dock = DockStyle.Top;
            pnlSerit.Location = new Point(0, 0);
            pnlSerit.Name = "pnlSerit";
            pnlSerit.Size = new Size(420, 4);
            pnlSerit.Tag = "serit";
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblBaslik.Location = new Point(26, 20);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "Stok siparişi";
            //
            // lblParca
            //
            lblParca.AutoSize = true;
            lblParca.MaximumSize = new Size(368, 0);
            lblParca.Location = new Point(26, 58);
            lblParca.Name = "lblParca";
            lblParca.Text = "Parça";
            //
            // lblStok
            //
            lblStok.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblStok.AutoSize = true;
            lblStok.Location = new Point(26, 82);
            lblStok.Name = "lblStok";
            lblStok.Tag = "soluk";
            lblStok.Text = "Stok: 0 · Kritik: 0";
            //
            // lblAdet
            //
            lblAdet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblAdet.AutoSize = true;
            lblAdet.Location = new Point(26, 114);
            lblAdet.Name = "lblAdet";
            lblAdet.Text = "Adet";
            //
            // nudAdet
            //
            nudAdet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            nudAdet.Location = new Point(28, 140);
            nudAdet.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            nudAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAdet.Name = "nudAdet";
            nudAdet.Size = new Size(90, 25);
            nudAdet.TabIndex = 0;
            nudAdet.TamSayi = true;
            nudAdet.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblTedarikci
            //
            lblTedarikci.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTedarikci.AutoSize = true;
            lblTedarikci.Location = new Point(26, 176);
            lblTedarikci.Name = "lblTedarikci";
            lblTedarikci.Text = "Tedarikçi";
            //
            // txtTedarikci
            //
            txtTedarikci.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtTedarikci.Location = new Point(28, 202);
            txtTedarikci.MaxLength = 80;
            txtTedarikci.Name = "txtTedarikci";
            txtTedarikci.PlaceholderText = "Örn. Teknoparça Dağıtım";
            txtTedarikci.Size = new Size(364, 25);
            txtTedarikci.TabIndex = 1;
            //
            // lblHata
            //
            lblHata.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblHata.Location = new Point(26, 232);
            lblHata.Name = "lblHata";
            lblHata.Size = new Size(368, 38);
            lblHata.Tag = "hata";
            lblHata.Text = "";
            //
            // btnIptal
            //
            btnIptal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnIptal.Cursor = Cursors.Hand;
            btnIptal.DialogResult = DialogResult.Cancel;
            btnIptal.Location = new Point(28, 276);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(110, 36);
            btnIptal.TabIndex = 3;
            btnIptal.Text = "Vazgeç";
            //
            // btnTamam
            //
            btnTamam.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnTamam.Cursor = Cursors.Hand;
            btnTamam.Location = new Point(252, 276);
            btnTamam.Name = "btnTamam";
            btnTamam.Size = new Size(140, 36);
            btnTamam.TabIndex = 2;
            btnTamam.Tag = "vurgu";
            btnTamam.Text = "Sipariş ver";
            btnTamam.Click += btnTamam_Click;
            //
            // StokSiparisi
            //
            AcceptButton = btnTamam;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new Size(420, 334);
            Controls.Add(btnTamam);
            Controls.Add(btnIptal);
            Controls.Add(lblHata);
            Controls.Add(txtTedarikci);
            Controls.Add(lblTedarikci);
            Controls.Add(nudAdet);
            Controls.Add(lblAdet);
            Controls.Add(lblStok);
            Controls.Add(lblParca);
            Controls.Add(lblBaslik);
            Controls.Add(pnlSerit);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "StokSiparisi";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Stok siparişi";
            Load += StokSiparisi_Load;
            ((System.ComponentModel.ISupportInitialize)nudAdet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSerit;
        private Label lblBaslik;
        private Label lblParca;
        private Label lblStok;
        private Label lblAdet;
        private TeknikServis.Siniflar.SayiKutusu nudAdet;
        private Label lblTedarikci;
        private TextBox txtTedarikci;
        private Label lblHata;
        private Button btnIptal;
        private Button btnTamam;
    }
}
