namespace TeknikServis.Ekranlar
{
    partial class MusteriListesi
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
            lblAra = new Label();
            txtAra = new TextBox();
            btnYeni = new Button();
            dgvMusteriler = new DataGridView();
            colAd = new DataGridViewTextBoxColumn();
            colTelefon = new DataGridViewTextBoxColumn();
            colEposta = new DataGridViewTextBoxColumn();
            colUye = new DataGridViewTextBoxColumn();
            colCihazSayisi = new DataGridViewTextBoxColumn();
            pnlForm = new Panel();
            lblFormBaslik = new Label();
            lblUye = new Label();
            lblAd = new Label();
            txtAd = new TextBox();
            lblTelefon = new Label();
            txtTelefon = new TextBox();
            lblEposta = new Label();
            txtEposta = new TextBox();
            lblAdres = new Label();
            txtAdres = new TextBox();
            btnKaydet = new Button();
            lblGecmis = new Label();
            dgvGecmis = new DataGridView();
            colFis = new DataGridViewTextBoxColumn();
            colCihaz = new DataGridViewTextBoxColumn();
            colSeri = new DataGridViewTextBoxColumn();
            colGelis = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            colUcret = new DataGridViewTextBoxColumn();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).BeginInit();
            SuspendLayout();
            //
            // lblAra
            //
            lblAra.Location = new Point(20, 9);
            lblAra.Name = "lblAra";
            lblAra.AutoSize = true;
            lblAra.Tag = "soluk";
            lblAra.Text = "Ara (ad, telefon, e-posta)";
            //
            // txtAra
            //
            txtAra.Location = new Point(20, 34);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(480, 25);
            txtAra.TabIndex = 0;
            txtAra.TextChanged += txtAra_TextChanged;
            //
            // btnYeni
            //
            btnYeni.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYeni.Location = new Point(540, 30);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(140, 32);
            btnYeni.TabIndex = 1;
            btnYeni.Text = "+ Yeni müşteri";
            btnYeni.Click += btnYeni_Click;
            //
            // dgvMusteriler
            //
            dgvMusteriler.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            dgvMusteriler.AllowUserToAddRows = false;
            dgvMusteriler.AllowUserToResizeRows = false;
            dgvMusteriler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMusteriler.ColumnHeadersHeight = 32;
            dgvMusteriler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMusteriler.Columns.AddRange(new DataGridViewColumn[] { colAd, colTelefon, colEposta, colUye, colCihazSayisi });
            dgvMusteriler.RowTemplate.Height = 30;
            dgvMusteriler.RowTemplate.MinimumHeight = 30;
            dgvMusteriler.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvMusteriler.ReadOnly = true;
            dgvMusteriler.RowHeadersVisible = false;
            dgvMusteriler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMusteriler.MultiSelect = false;
            dgvMusteriler.Location = new Point(20, 70);
            dgvMusteriler.Name = "dgvMusteriler";
            dgvMusteriler.Size = new Size(660, 350);
            dgvMusteriler.TabIndex = 2;
            dgvMusteriler.SelectionChanged += dgvMusteriler_SelectionChanged;
            //
            // colAd
            //
            colAd.HeaderText = "Ad soyad";
            colAd.Name = "colAd";
            colAd.FillWeight = 120F;
            colAd.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colAd.ReadOnly = true;
            //
            // colTelefon
            //
            colTelefon.HeaderText = "Telefon";
            colTelefon.Name = "colTelefon";
            colTelefon.FillWeight = 100F;
            colTelefon.ReadOnly = true;
            //
            // colEposta
            //
            colEposta.HeaderText = "E-posta";
            colEposta.Name = "colEposta";
            colEposta.FillWeight = 130F;
            colEposta.ReadOnly = true;
            //
            // colUye
            //
            colUye.HeaderText = "Üyelik";
            colUye.Name = "colUye";
            colUye.FillWeight = 55F;
            colUye.ReadOnly = true;
            //
            // colCihazSayisi
            //
            colCihazSayisi.HeaderText = "Cihaz";
            colCihazSayisi.Name = "colCihazSayisi";
            colCihazSayisi.FillWeight = 45F;
            colCihazSayisi.ReadOnly = true;
            //
            // pnlForm
            //
            pnlForm.Controls.Add(lblFormBaslik);
            pnlForm.Controls.Add(lblUye);
            pnlForm.Controls.Add(lblAd);
            pnlForm.Controls.Add(txtAd);
            pnlForm.Controls.Add(lblTelefon);
            pnlForm.Controls.Add(txtTelefon);
            pnlForm.Controls.Add(lblEposta);
            pnlForm.Controls.Add(txtEposta);
            pnlForm.Controls.Add(lblAdres);
            pnlForm.Controls.Add(txtAdres);
            pnlForm.Controls.Add(btnKaydet);
            pnlForm.Anchor = AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
            pnlForm.Location = new Point(696, 30);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(324, 390);
            pnlForm.AutoScroll = true;
            pnlForm.Tag = "yuzey";
            //
            // lblFormBaslik
            //
            lblFormBaslik.Location = new Point(12, 12);
            lblFormBaslik.Name = "lblFormBaslik";
            lblFormBaslik.AutoSize = true;
            lblFormBaslik.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblFormBaslik.Text = "Müşteri bilgileri";
            //
            // lblUye
            //
            lblUye.Location = new Point(250, 12);
            lblUye.Name = "lblUye";
            lblUye.Size = new Size(60, 22);
            lblUye.TextAlign = ContentAlignment.MiddleCenter;
            lblUye.Visible = false;
            lblUye.Tag = "sabit";
            lblUye.Text = "Üye";
            //
            // lblAd
            //
            lblAd.Location = new Point(12, 43);
            lblAd.Name = "lblAd";
            lblAd.AutoSize = true;
            lblAd.Tag = "soluk";
            lblAd.Text = "Ad soyad";
            //
            // txtAd
            //
            txtAd.Location = new Point(12, 67);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(298, 25);
            txtAd.TabIndex = 3;
            //
            // lblTelefon
            //
            lblTelefon.Location = new Point(12, 99);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.AutoSize = true;
            lblTelefon.Tag = "soluk";
            lblTelefon.Text = "Telefon";
            //
            // txtTelefon
            //
            txtTelefon.Location = new Point(12, 123);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(298, 25);
            txtTelefon.TabIndex = 4;
            //
            // lblEposta
            //
            lblEposta.Location = new Point(12, 155);
            lblEposta.Name = "lblEposta";
            lblEposta.AutoSize = true;
            lblEposta.Tag = "soluk";
            lblEposta.Text = "E-posta (isteğe bağlı)";
            //
            // txtEposta
            //
            txtEposta.Location = new Point(12, 179);
            txtEposta.Name = "txtEposta";
            txtEposta.Size = new Size(298, 25);
            txtEposta.TabIndex = 5;
            //
            // lblAdres
            //
            lblAdres.Location = new Point(12, 211);
            lblAdres.Name = "lblAdres";
            lblAdres.AutoSize = true;
            lblAdres.Tag = "soluk";
            lblAdres.Text = "Adres (isteğe bağlı)";
            //
            // txtAdres
            //
            txtAdres.Location = new Point(12, 235);
            txtAdres.Name = "txtAdres";
            txtAdres.Size = new Size(298, 70);
            txtAdres.Multiline = true;
            txtAdres.ScrollBars = ScrollBars.Vertical;
            txtAdres.TabIndex = 6;
            //
            // btnKaydet
            //
            btnKaydet.Location = new Point(190, 320);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(120, 32);
            btnKaydet.TabIndex = 7;
            btnKaydet.Tag = "vurgu";
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // lblGecmis
            //
            lblGecmis.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblGecmis.Location = new Point(20, 432);
            lblGecmis.Name = "lblGecmis";
            lblGecmis.AutoSize = true;
            lblGecmis.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblGecmis.Text = "Cihazları ve servis geçmişi";
            //
            // dgvGecmis
            //
            dgvGecmis.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            dgvGecmis.AllowUserToAddRows = false;
            dgvGecmis.AllowUserToResizeRows = false;
            dgvGecmis.ColumnHeadersHeight = 32;
            dgvGecmis.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvGecmis.Columns.AddRange(new DataGridViewColumn[] { colFis, colCihaz, colSeri, colGelis, colDurum, colUcret });
            dgvGecmis.RowTemplate.Height = 30;
            dgvGecmis.RowTemplate.MinimumHeight = 30;
            dgvGecmis.ReadOnly = true;
            dgvGecmis.RowHeadersVisible = false;
            dgvGecmis.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGecmis.MultiSelect = false;
            dgvGecmis.Location = new Point(20, 458);
            dgvGecmis.Name = "dgvGecmis";
            dgvGecmis.Size = new Size(1000, 222);
            dgvGecmis.TabIndex = 8;
            dgvGecmis.CellDoubleClick += dgvGecmis_CellDoubleClick;
            //
            // colFis
            //
            colFis.HeaderText = "Fiş no";
            colFis.Name = "colFis";
            colFis.FillWeight = 90F;
            colFis.ReadOnly = true;
            //
            // colCihaz
            //
            colCihaz.HeaderText = "Cihaz";
            colCihaz.Name = "colCihaz";
            colCihaz.FillWeight = 160F;
            colCihaz.Tag = "serbest";
            colCihaz.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colCihaz.ReadOnly = true;
            //
            // colSeri
            //
            colSeri.HeaderText = "Seri no";
            colSeri.Name = "colSeri";
            colSeri.FillWeight = 100F;
            colSeri.ReadOnly = true;
            //
            // colGelis
            //
            colGelis.HeaderText = "Geliş";
            colGelis.Name = "colGelis";
            colGelis.FillWeight = 75F;
            colGelis.ReadOnly = true;
            //
            // colDurum
            //
            colDurum.HeaderText = "Durum";
            colDurum.Name = "colDurum";
            colDurum.FillWeight = 95F;
            colDurum.ReadOnly = true;
            colDurum.DataPropertyName = "Durum";
            //
            // colUcret
            //
            colUcret.HeaderText = "Ücret";
            colUcret.Name = "colUcret";
            colUcret.FillWeight = 65F;
            colUcret.ReadOnly = true;
            colUcret.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            //
            // MusteriListesi
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Size = new Size(1040, 700);
            Controls.Add(lblAra);
            Controls.Add(txtAra);
            Controls.Add(btnYeni);
            Controls.Add(dgvMusteriler);
            Controls.Add(pnlForm);
            Controls.Add(lblGecmis);
            Controls.Add(dgvGecmis);
            Font = new Font("Segoe UI", 10F);
            Name = "MusteriListesi";
            Load += MusteriListesi_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).EndInit();
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAra;
        private TextBox txtAra;
        private Button btnYeni;
        private DataGridView dgvMusteriler;
        private DataGridViewTextBoxColumn colAd;
        private DataGridViewTextBoxColumn colTelefon;
        private DataGridViewTextBoxColumn colEposta;
        private DataGridViewTextBoxColumn colUye;
        private DataGridViewTextBoxColumn colCihazSayisi;
        private Panel pnlForm;
        private Label lblFormBaslik;
        private Label lblUye;
        private Label lblAd;
        private TextBox txtAd;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private Label lblEposta;
        private TextBox txtEposta;
        private Label lblAdres;
        private TextBox txtAdres;
        private Button btnKaydet;
        private Label lblGecmis;
        private DataGridView dgvGecmis;
        private DataGridViewTextBoxColumn colFis;
        private DataGridViewTextBoxColumn colCihaz;
        private DataGridViewTextBoxColumn colSeri;
        private DataGridViewTextBoxColumn colGelis;
        private DataGridViewTextBoxColumn colDurum;
        private DataGridViewTextBoxColumn colUcret;
    }
}
