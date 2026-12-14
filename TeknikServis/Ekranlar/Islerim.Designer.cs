namespace TeknikServis.Ekranlar
{
    partial class Islerim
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
            pnlKartAtanan = new Panel();
            pnlKartAtananSerit = new Panel();
            lblAtananBaslik = new Label();
            lblAtananSayi = new Label();
            pnlKartTeklif = new Panel();
            pnlKartTeklifSerit = new Panel();
            lblTeklifBaslik = new Label();
            lblTeklifSayi = new Label();
            pnlKartTamir = new Panel();
            pnlKartTamirSerit = new Panel();
            lblTamirBaslik = new Label();
            lblTamirSayi = new Label();
            txtAra = new TextBox();
            lblDurum = new Label();
            cmbDurum = new ComboBox();
            btnDetay = new Button();
            dgvIsler = new DataGridView();
            lblAlt = new Label();
            pnlKartAtanan.SuspendLayout();
            pnlKartTeklif.SuspendLayout();
            pnlKartTamir.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIsler).BeginInit();
            SuspendLayout();
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            lblBaslik.Location = new Point(20, 16);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "İşlerim";
            //
            // pnlKartAtanan
            //
            pnlKartAtanan.Controls.Add(lblAtananSayi);
            pnlKartAtanan.Controls.Add(lblAtananBaslik);
            pnlKartAtanan.Controls.Add(pnlKartAtananSerit);
            pnlKartAtanan.Location = new Point(24, 64);
            pnlKartAtanan.Name = "pnlKartAtanan";
            pnlKartAtanan.Size = new Size(220, 84);
            pnlKartAtanan.Tag = "yuzey";
            //
            // pnlKartAtananSerit
            //
            pnlKartAtananSerit.Dock = DockStyle.Left;
            pnlKartAtananSerit.Name = "pnlKartAtananSerit";
            pnlKartAtananSerit.Size = new Size(4, 84);
            pnlKartAtananSerit.Tag = "serit";
            //
            // lblAtananBaslik
            //
            lblAtananBaslik.AutoSize = true;
            lblAtananBaslik.Location = new Point(18, 12);
            lblAtananBaslik.Name = "lblAtananBaslik";
            lblAtananBaslik.Tag = "soluk";
            lblAtananBaslik.Text = "Bana atanan";
            //
            // lblAtananSayi
            //
            lblAtananSayi.AutoSize = true;
            lblAtananSayi.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblAtananSayi.Location = new Point(14, 34);
            lblAtananSayi.Name = "lblAtananSayi";
            lblAtananSayi.Text = "0";
            //
            // pnlKartTeklif
            //
            pnlKartTeklif.Controls.Add(lblTeklifSayi);
            pnlKartTeklif.Controls.Add(lblTeklifBaslik);
            pnlKartTeklif.Controls.Add(pnlKartTeklifSerit);
            pnlKartTeklif.Location = new Point(260, 64);
            pnlKartTeklif.Name = "pnlKartTeklif";
            pnlKartTeklif.Size = new Size(220, 84);
            pnlKartTeklif.Tag = "yuzey";
            //
            // pnlKartTeklifSerit
            //
            pnlKartTeklifSerit.Dock = DockStyle.Left;
            pnlKartTeklifSerit.Name = "pnlKartTeklifSerit";
            pnlKartTeklifSerit.Size = new Size(4, 84);
            pnlKartTeklifSerit.Tag = "serit";
            //
            // lblTeklifBaslik
            //
            lblTeklifBaslik.AutoSize = true;
            lblTeklifBaslik.Location = new Point(18, 12);
            lblTeklifBaslik.Name = "lblTeklifBaslik";
            lblTeklifBaslik.Tag = "soluk";
            lblTeklifBaslik.Text = "Teklif bekliyor";
            //
            // lblTeklifSayi
            //
            lblTeklifSayi.AutoSize = true;
            lblTeklifSayi.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblTeklifSayi.Location = new Point(14, 34);
            lblTeklifSayi.Name = "lblTeklifSayi";
            lblTeklifSayi.Text = "0";
            //
            // pnlKartTamir
            //
            pnlKartTamir.Controls.Add(lblTamirSayi);
            pnlKartTamir.Controls.Add(lblTamirBaslik);
            pnlKartTamir.Controls.Add(pnlKartTamirSerit);
            pnlKartTamir.Location = new Point(496, 64);
            pnlKartTamir.Name = "pnlKartTamir";
            pnlKartTamir.Size = new Size(220, 84);
            pnlKartTamir.Tag = "yuzey";
            //
            // pnlKartTamirSerit
            //
            pnlKartTamirSerit.Dock = DockStyle.Left;
            pnlKartTamirSerit.Name = "pnlKartTamirSerit";
            pnlKartTamirSerit.Size = new Size(4, 84);
            pnlKartTamirSerit.Tag = "serit";
            //
            // lblTamirBaslik
            //
            lblTamirBaslik.AutoSize = true;
            lblTamirBaslik.Location = new Point(18, 12);
            lblTamirBaslik.Name = "lblTamirBaslik";
            lblTamirBaslik.Tag = "soluk";
            lblTamirBaslik.Text = "Tamirde";
            //
            // lblTamirSayi
            //
            lblTamirSayi.AutoSize = true;
            lblTamirSayi.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblTamirSayi.Location = new Point(14, 34);
            lblTamirSayi.Name = "lblTamirSayi";
            lblTamirSayi.Text = "0";
            //
            // txtAra
            //
            txtAra.Location = new Point(24, 168);
            txtAra.Name = "txtAra";
            txtAra.PlaceholderText = "Ara: fiş no, cihaz, arıza…";
            txtAra.Size = new Size(300, 25);
            txtAra.TabIndex = 0;
            txtAra.TextChanged += txtAra_TextChanged;
            //
            // lblDurum
            //
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(342, 171);
            lblDurum.Name = "lblDurum";
            lblDurum.Tag = "soluk";
            lblDurum.Text = "Durum:";
            //
            // cmbDurum
            //
            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurum.Location = new Point(400, 168);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(180, 25);
            cmbDurum.TabIndex = 1;
            cmbDurum.SelectedIndexChanged += cmbDurum_SelectedIndexChanged;
            //
            // btnDetay
            //
            btnDetay.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDetay.Location = new Point(836, 164);
            btnDetay.Name = "btnDetay";
            btnDetay.Size = new Size(140, 34);
            btnDetay.TabIndex = 2;
            btnDetay.Tag = "vurgu";
            btnDetay.Text = "Detayı aç";
            btnDetay.Click += btnDetay_Click;
            //
            // dgvIsler
            //
            dgvIsler.AllowUserToAddRows = false;
            dgvIsler.AllowUserToDeleteRows = false;
            dgvIsler.AllowUserToResizeRows = false;
            dgvIsler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvIsler.Location = new Point(24, 212);
            dgvIsler.Name = "dgvIsler";
            dgvIsler.ReadOnly = true;
            dgvIsler.RowHeadersVisible = false;
            dgvIsler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIsler.Size = new Size(952, 422);
            dgvIsler.TabIndex = 3;
            dgvIsler.CellDoubleClick += dgvIsler_CellDoubleClick;
            //
            // lblAlt
            //
            lblAlt.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblAlt.AutoSize = true;
            lblAlt.Location = new Point(24, 646);
            lblAlt.Name = "lblAlt";
            lblAlt.Tag = "soluk";
            lblAlt.Text = "0 iş · çift tık: Servis Detayı";
            //
            // Islerim
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblAlt);
            Controls.Add(dgvIsler);
            Controls.Add(btnDetay);
            Controls.Add(cmbDurum);
            Controls.Add(lblDurum);
            Controls.Add(txtAra);
            Controls.Add(pnlKartTamir);
            Controls.Add(pnlKartTeklif);
            Controls.Add(pnlKartAtanan);
            Controls.Add(lblBaslik);
            Font = new Font("Segoe UI", 10F);
            Name = "Islerim";
            Size = new Size(1000, 680);
            Load += Islerim_Load;
            pnlKartAtanan.ResumeLayout(false);
            pnlKartAtanan.PerformLayout();
            pnlKartTeklif.ResumeLayout(false);
            pnlKartTeklif.PerformLayout();
            pnlKartTamir.ResumeLayout(false);
            pnlKartTamir.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIsler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Panel pnlKartAtanan;
        private Panel pnlKartAtananSerit;
        private Label lblAtananBaslik;
        private Label lblAtananSayi;
        private Panel pnlKartTeklif;
        private Panel pnlKartTeklifSerit;
        private Label lblTeklifBaslik;
        private Label lblTeklifSayi;
        private Panel pnlKartTamir;
        private Panel pnlKartTamirSerit;
        private Label lblTamirBaslik;
        private Label lblTamirSayi;
        private TextBox txtAra;
        private Label lblDurum;
        private ComboBox cmbDurum;
        private Button btnDetay;
        private DataGridView dgvIsler;
        private Label lblAlt;
    }
}
