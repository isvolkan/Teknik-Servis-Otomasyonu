namespace TeknikServis.Ekranlar
{
    partial class TeslimOdeme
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
            lblListe = new Label();
            dgvHazir = new DataGridView();
            colFis = new DataGridViewTextBoxColumn();
            colMusteri = new DataGridViewTextBoxColumn();
            colCihaz = new DataGridViewTextBoxColumn();
            colTur = new DataGridViewTextBoxColumn();
            pnlDetay = new Panel();
            lblBaslik = new Label();
            lblBilgi = new Label();
            lblKalemler = new Label();
            dgvKalemler = new DataGridView();
            colKalem = new DataGridViewTextBoxColumn();
            colAdet = new DataGridViewTextBoxColumn();
            colTutar = new DataGridViewTextBoxColumn();
            lblTutarBaslik = new Label();
            lblTutar = new Label();
            lblNot = new Label();
            lblOdeme = new Label();
            rdoNakit = new RadioButton();
            rdoKart = new RadioButton();
            btnFis = new Button();
            btnTeslim = new Button();
            pnlDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHazir).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKalemler).BeginInit();
            SuspendLayout();
            //
            // lblListe
            //
            lblListe.Location = new Point(20, 14);
            lblListe.Name = "lblListe";
            lblListe.AutoSize = true;
            lblListe.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblListe.Text = "Teslime hazır kayıtlar";
            //
            // dgvHazir
            //
            dgvHazir.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
            dgvHazir.AllowUserToAddRows = false;
            dgvHazir.AllowUserToResizeRows = false;
            dgvHazir.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHazir.ColumnHeadersHeight = 32;
            dgvHazir.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvHazir.Columns.AddRange(new DataGridViewColumn[] { colFis, colMusteri, colCihaz, colTur });
            dgvHazir.RowTemplate.Height = 30;
            dgvHazir.ReadOnly = true;
            dgvHazir.RowHeadersVisible = false;
            dgvHazir.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHazir.MultiSelect = false;
            dgvHazir.Location = new Point(20, 42);
            dgvHazir.Name = "dgvHazir";
            dgvHazir.Size = new Size(430, 638);
            dgvHazir.TabIndex = 0;
            dgvHazir.SelectionChanged += dgvHazir_SelectionChanged;
            //
            // colFis
            //
            colFis.HeaderText = "Fiş no";
            colFis.Name = "colFis";
            colFis.FillWeight = 105F;
            colFis.ReadOnly = true;
            //
            // colMusteri
            //
            colMusteri.HeaderText = "Müşteri";
            colMusteri.Name = "colMusteri";
            colMusteri.FillWeight = 95F;
            colMusteri.ReadOnly = true;
            //
            // colCihaz
            //
            colCihaz.HeaderText = "Cihaz";
            colCihaz.Name = "colCihaz";
            colCihaz.FillWeight = 125F;
            colCihaz.ReadOnly = true;
            //
            // colTur
            //
            colTur.HeaderText = "Tür";
            colTur.Name = "colTur";
            colTur.FillWeight = 55F;
            colTur.ReadOnly = true;
            //
            // pnlDetay
            //
            pnlDetay.Controls.Add(lblBaslik);
            pnlDetay.Controls.Add(lblBilgi);
            pnlDetay.Controls.Add(lblKalemler);
            pnlDetay.Controls.Add(dgvKalemler);
            pnlDetay.Controls.Add(lblTutarBaslik);
            pnlDetay.Controls.Add(lblTutar);
            pnlDetay.Controls.Add(lblNot);
            pnlDetay.Controls.Add(lblOdeme);
            pnlDetay.Controls.Add(rdoNakit);
            pnlDetay.Controls.Add(rdoKart);
            pnlDetay.Controls.Add(btnFis);
            pnlDetay.Controls.Add(btnTeslim);
            pnlDetay.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            pnlDetay.Location = new Point(466, 42);
            pnlDetay.Name = "pnlDetay";
            pnlDetay.Size = new Size(554, 638);
            pnlDetay.AutoScroll = true;
            pnlDetay.Tag = "yuzey";
            //
            // lblBaslik
            //
            lblBaslik.Location = new Point(16, 14);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblBaslik.Text = "Kayıt seçin";
            //
            // lblBilgi
            //
            lblBilgi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblBilgi.Location = new Point(16, 46);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(522, 92);
            lblBilgi.Text = "";
            //
            // lblKalemler
            //
            lblKalemler.Location = new Point(16, 143);
            lblKalemler.Name = "lblKalemler";
            lblKalemler.AutoSize = true;
            lblKalemler.Tag = "soluk";
            lblKalemler.Text = "Yapılan iş ve kullanılan parçalar";
            //
            // dgvKalemler
            //
            dgvKalemler.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvKalemler.AllowUserToAddRows = false;
            dgvKalemler.AllowUserToResizeRows = false;
            dgvKalemler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKalemler.ColumnHeadersHeight = 32;
            dgvKalemler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvKalemler.Columns.AddRange(new DataGridViewColumn[] { colKalem, colAdet, colTutar });
            dgvKalemler.RowTemplate.Height = 30;
            dgvKalemler.ReadOnly = true;
            dgvKalemler.RowHeadersVisible = false;
            dgvKalemler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKalemler.MultiSelect = false;
            dgvKalemler.Location = new Point(16, 168);
            dgvKalemler.Name = "dgvKalemler";
            dgvKalemler.Size = new Size(522, 190);
            dgvKalemler.TabIndex = 1;
            //
            // colKalem
            //
            colKalem.HeaderText = "Kalem";
            colKalem.Name = "colKalem";
            colKalem.FillWeight = 220F;
            colKalem.ReadOnly = true;
            //
            // colAdet
            //
            colAdet.HeaderText = "Adet";
            colAdet.Name = "colAdet";
            colAdet.FillWeight = 45F;
            colAdet.ReadOnly = true;
            //
            // colTutar
            //
            colTutar.HeaderText = "Tutar";
            colTutar.Name = "colTutar";
            colTutar.FillWeight = 90F;
            colTutar.ReadOnly = true;
            colTutar.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            //
            // lblTutarBaslik
            //
            lblTutarBaslik.Location = new Point(16, 369);
            lblTutarBaslik.Name = "lblTutarBaslik";
            lblTutarBaslik.AutoSize = true;
            lblTutarBaslik.Tag = "soluk";
            lblTutarBaslik.Text = "Alınacak tutar";
            //
            // lblTutar
            //
            lblTutar.Location = new Point(12, 392);
            lblTutar.Name = "lblTutar";
            lblTutar.AutoSize = true;
            lblTutar.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
            lblTutar.Tag = "ikon";
            lblTutar.Text = "0 ₺";
            //
            // lblNot
            //
            lblNot.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblNot.Location = new Point(200, 372);
            lblNot.Name = "lblNot";
            lblNot.Size = new Size(338, 70);
            lblNot.TextAlign = ContentAlignment.MiddleRight;
            lblNot.Tag = "soluk";
            lblNot.Text = "";
            //
            // lblOdeme
            //
            lblOdeme.Location = new Point(16, 451);
            lblOdeme.Name = "lblOdeme";
            lblOdeme.AutoSize = true;
            lblOdeme.Tag = "soluk";
            lblOdeme.Text = "Ödeme türü";
            //
            // rdoNakit
            //
            rdoNakit.Location = new Point(16, 476);
            rdoNakit.Name = "rdoNakit";
            rdoNakit.AutoSize = true;
            rdoNakit.Checked = true;
            rdoNakit.TabStop = true;
            rdoNakit.TabIndex = 2;
            rdoNakit.Text = "Nakit";
            //
            // rdoKart
            //
            rdoKart.Location = new Point(100, 476);
            rdoKart.Name = "rdoKart";
            rdoKart.AutoSize = true;
            rdoKart.TabIndex = 3;
            rdoKart.Text = "Kart";
            //
            // btnFis
            //
            btnFis.Location = new Point(140, 520);
            btnFis.Name = "btnFis";
            btnFis.Size = new Size(160, 32);
            btnFis.TabIndex = 4;
            btnFis.Text = "Teslim fişi";
            btnFis.Click += btnFis_Click;
            //
            // btnTeslim
            //
            btnTeslim.Location = new Point(310, 520);
            btnTeslim.Name = "btnTeslim";
            btnTeslim.Size = new Size(228, 32);
            btnTeslim.TabIndex = 5;
            btnTeslim.Tag = "vurgu";
            btnTeslim.Text = "Teslim et ve ödemeyi al";
            btnTeslim.Click += btnTeslim_Click;
            //
            // TeslimOdeme
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Size = new Size(1040, 700);
            Controls.Add(lblListe);
            Controls.Add(dgvHazir);
            Controls.Add(pnlDetay);
            Font = new Font("Segoe UI", 10F);
            Name = "TeslimOdeme";
            Load += TeslimOdeme_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHazir).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKalemler).EndInit();
            pnlDetay.ResumeLayout(false);
            pnlDetay.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblListe;
        private DataGridView dgvHazir;
        private DataGridViewTextBoxColumn colFis;
        private DataGridViewTextBoxColumn colMusteri;
        private DataGridViewTextBoxColumn colCihaz;
        private DataGridViewTextBoxColumn colTur;
        private Panel pnlDetay;
        private Label lblBaslik;
        private Label lblBilgi;
        private Label lblKalemler;
        private DataGridView dgvKalemler;
        private DataGridViewTextBoxColumn colKalem;
        private DataGridViewTextBoxColumn colAdet;
        private DataGridViewTextBoxColumn colTutar;
        private Label lblTutarBaslik;
        private Label lblTutar;
        private Label lblNot;
        private Label lblOdeme;
        private RadioButton rdoNakit;
        private RadioButton rdoKart;
        private Button btnFis;
        private Button btnTeslim;
    }
}
