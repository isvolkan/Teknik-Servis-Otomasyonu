namespace TeknikServis.Ekranlar
{
    partial class Stok
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ResimleriTemizle();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            pnlUst = new Panel();
            lblAltBaslik = new Label();
            btnBekleyenTalep = new Button();
            btnStokSiparisi = new Button();
            lblTur = new Label();
            cmbTur = new ComboBox();
            lblModel = new Label();
            cmbModel = new ComboBox();
            txtAra = new TextBox();
            btnDuzenle = new Button();
            btnEkle = new Button();
            pnlTablo = new Panel();
            dgvStok = new DataGridView();
            pnlAlt = new Panel();
            pnlKritikKutu = new Panel();
            lblKritikAciklama = new Label();
            lblOzet = new Label();
            pnlUst.SuspendLayout();
            pnlTablo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStok).BeginInit();
            pnlAlt.SuspendLayout();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.Controls.Add(btnEkle);
            pnlUst.Controls.Add(btnDuzenle);
            pnlUst.Controls.Add(txtAra);
            pnlUst.Controls.Add(cmbModel);
            pnlUst.Controls.Add(lblModel);
            pnlUst.Controls.Add(cmbTur);
            pnlUst.Controls.Add(lblTur);
            pnlUst.Controls.Add(btnStokSiparisi);
            pnlUst.Controls.Add(btnBekleyenTalep);
            pnlUst.Controls.Add(lblAltBaslik);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(1000, 96);
            //
            // lblAltBaslik
            //
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.Location = new Point(16, 16);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Tag = "soluk";
            lblAltBaslik.Text = "Yedek parçalar · kritik seviyedeki parçalar kırmızı satırla vurgulanır";
            //
            // btnBekleyenTalep
            //
            btnBekleyenTalep.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBekleyenTalep.Cursor = Cursors.Hand;
            btnBekleyenTalep.FlatStyle = FlatStyle.Flat;
            btnBekleyenTalep.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnBekleyenTalep.Location = new Point(794, 10);
            btnBekleyenTalep.Name = "btnBekleyenTalep";
            btnBekleyenTalep.Size = new Size(190, 30);
            btnBekleyenTalep.TabIndex = 0;
            btnBekleyenTalep.Tag = "sabit";
            btnBekleyenTalep.Text = "Bekleyen talep: 0";
            btnBekleyenTalep.Click += btnBekleyenTalep_Click;
            //
            // btnStokSiparisi
            //
            btnStokSiparisi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnStokSiparisi.Cursor = Cursors.Hand;
            btnStokSiparisi.Enabled = false;
            btnStokSiparisi.Location = new Point(624, 10);
            btnStokSiparisi.Name = "btnStokSiparisi";
            btnStokSiparisi.Size = new Size(160, 30);
            btnStokSiparisi.TabIndex = 6;
            btnStokSiparisi.Text = "Stok siparişi ver";
            btnStokSiparisi.Click += btnStokSiparisi_Click;
            //
            // lblTur
            //
            lblTur.AutoSize = true;
            lblTur.Location = new Point(16, 56);
            lblTur.Name = "lblTur";
            lblTur.Tag = "soluk";
            lblTur.Text = "Tür:";
            //
            // cmbTur
            //
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.Location = new Point(48, 52);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(140, 25);
            cmbTur.TabIndex = 1;
            cmbTur.SelectedIndexChanged += cmbTur_SelectedIndexChanged;
            //
            // lblModel
            //
            lblModel.AutoSize = true;
            lblModel.Location = new Point(200, 56);
            lblModel.Name = "lblModel";
            lblModel.Tag = "soluk";
            lblModel.Text = "Uyumlu model:";
            //
            // cmbModel
            //
            cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModel.Location = new Point(296, 52);
            cmbModel.Name = "cmbModel";
            cmbModel.Size = new Size(185, 25);
            cmbModel.TabIndex = 2;
            cmbModel.SelectedIndexChanged += FiltreDegisti;
            //
            // txtAra
            //
            txtAra.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAra.Location = new Point(494, 52);
            txtAra.Name = "txtAra";
            txtAra.PlaceholderText = "Ara: parça adı...";
            txtAra.Size = new Size(242, 25);
            txtAra.TabIndex = 3;
            txtAra.TextChanged += FiltreDegisti;
            //
            // btnDuzenle
            //
            btnDuzenle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDuzenle.Cursor = Cursors.Hand;
            btnDuzenle.Location = new Point(748, 50);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(96, 30);
            btnDuzenle.TabIndex = 4;
            btnDuzenle.Text = "Düzenle";
            btnDuzenle.Click += btnDuzenle_Click;
            //
            // btnEkle
            //
            btnEkle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEkle.Cursor = Cursors.Hand;
            btnEkle.Location = new Point(854, 50);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(130, 30);
            btnEkle.TabIndex = 5;
            btnEkle.Tag = "vurgu";
            btnEkle.Text = "+ Parça ekle";
            btnEkle.Click += btnEkle_Click;
            //
            // pnlTablo
            //
            pnlTablo.Controls.Add(dgvStok);
            pnlTablo.Dock = DockStyle.Fill;
            pnlTablo.Location = new Point(0, 96);
            pnlTablo.Name = "pnlTablo";
            pnlTablo.Padding = new Padding(16, 4, 16, 4);
            pnlTablo.Size = new Size(1000, 548);
            //
            // dgvStok
            //
            dgvStok.ColumnHeadersHeight = 34;
            dgvStok.Dock = DockStyle.Fill;
            dgvStok.Location = new Point(16, 4);
            dgvStok.Name = "dgvStok";
            dgvStok.RowTemplate.Height = 46;
            dgvStok.Size = new Size(968, 540);
            dgvStok.TabIndex = 7;
            dgvStok.CellDoubleClick += dgvStok_CellDoubleClick;
            dgvStok.CellFormatting += dgvStok_CellFormatting;
            dgvStok.SelectionChanged += dgvStok_SelectionChanged;
            //
            // pnlAlt
            //
            pnlAlt.Controls.Add(lblOzet);
            pnlAlt.Controls.Add(lblKritikAciklama);
            pnlAlt.Controls.Add(pnlKritikKutu);
            pnlAlt.Dock = DockStyle.Bottom;
            pnlAlt.Location = new Point(0, 644);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Size = new Size(1000, 36);
            //
            // pnlKritikKutu
            //
            pnlKritikKutu.BorderStyle = BorderStyle.FixedSingle;
            pnlKritikKutu.Location = new Point(16, 12);
            pnlKritikKutu.Name = "pnlKritikKutu";
            pnlKritikKutu.Size = new Size(13, 13);
            pnlKritikKutu.Tag = "sabit";
            //
            // lblKritikAciklama
            //
            lblKritikAciklama.AutoSize = true;
            lblKritikAciklama.Font = new Font("Segoe UI", 9F);
            lblKritikAciklama.Location = new Point(36, 10);
            lblKritikAciklama.Name = "lblKritikAciklama";
            lblKritikAciklama.Tag = "soluk";
            lblKritikAciklama.Text = "Stok ≤ kritik seviye olan parçalar";
            //
            // lblOzet
            //
            lblOzet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblOzet.Font = new Font("Segoe UI", 9F);
            lblOzet.Location = new Point(620, 10);
            lblOzet.Name = "lblOzet";
            lblOzet.Size = new Size(364, 18);
            lblOzet.Tag = "soluk";
            lblOzet.Text = "0 parça";
            lblOzet.TextAlign = ContentAlignment.MiddleRight;
            //
            // Stok
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlTablo);
            Controls.Add(pnlAlt);
            Controls.Add(pnlUst);
            Font = new Font("Segoe UI", 10F);
            Name = "Stok";
            Size = new Size(1000, 680);
            Load += Stok_Load;
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlTablo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvStok).EndInit();
            pnlAlt.ResumeLayout(false);
            pnlAlt.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private Label lblAltBaslik;
        private Button btnBekleyenTalep;
        private Button btnStokSiparisi;
        private Label lblTur;
        private ComboBox cmbTur;
        private Label lblModel;
        private ComboBox cmbModel;
        private TextBox txtAra;
        private Button btnDuzenle;
        private Button btnEkle;
        private Panel pnlTablo;
        private DataGridView dgvStok;
        private Panel pnlAlt;
        private Panel pnlKritikKutu;
        private Label lblKritikAciklama;
        private Label lblOzet;
    }
}
