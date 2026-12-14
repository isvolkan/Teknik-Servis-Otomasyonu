namespace TeknikServis.Ekranlar
{
    partial class AyarlarEkrani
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
            pnlUstBosluk = new Panel();
            pnlGenel = new Panel();
            lblGenelBaslik = new Label();
            lblGaranti = new Label();
            nudGaranti = new NumericUpDown();
            lblUcretInceleme = new Label();
            nudInceleme = new NumericUpDown();
            btnAyarKaydet = new Button();
            lblDurum = new Label();
            chkKatalog = new CheckBox();
            pnlFiyat = new Panel();
            tabFiyat = new TabControl();
            tabHizmet = new TabPage();
            dgvHizmet = new DataGridView();
            pnlHizmetForm = new FlowLayoutPanel();
            lblTur = new Label();
            cmbTur = new ComboBox();
            lblHizmet = new Label();
            txtHizmet = new TextBox();
            lblUcret = new Label();
            nudUcret = new NumericUpDown();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            tabParca = new TabPage();
            dgvParca = new DataGridView();
            lblParcaNot = new Label();
            pnlSekme = new FlowLayoutPanel();
            lblFiyatBaslik = new Label();
            btnSekmeHizmet = new Button();
            btnSekmeParca = new Button();
            pnlUstBosluk.SuspendLayout();
            pnlGenel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudGaranti).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudInceleme).BeginInit();
            pnlFiyat.SuspendLayout();
            tabFiyat.SuspendLayout();
            tabHizmet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHizmet).BeginInit();
            pnlHizmetForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudUcret).BeginInit();
            tabParca.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvParca).BeginInit();
            pnlSekme.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUstBosluk
            // 
            pnlUstBosluk.Controls.Add(pnlGenel);
            pnlUstBosluk.Dock = DockStyle.Top;
            pnlUstBosluk.Location = new Point(0, 0);
            pnlUstBosluk.Name = "pnlUstBosluk";
            pnlUstBosluk.Padding = new Padding(16, 12, 16, 4);
            pnlUstBosluk.Size = new Size(1000, 128);
            pnlUstBosluk.TabIndex = 0;
            // 
            // pnlGenel
            // 
            pnlGenel.Controls.Add(lblGenelBaslik);
            pnlGenel.Controls.Add(lblGaranti);
            pnlGenel.Controls.Add(nudGaranti);
            pnlGenel.Controls.Add(lblUcretInceleme);
            pnlGenel.Controls.Add(nudInceleme);
            pnlGenel.Controls.Add(btnAyarKaydet);
            pnlGenel.Controls.Add(lblDurum);
            pnlGenel.Controls.Add(chkKatalog);
            pnlGenel.Dock = DockStyle.Fill;
            pnlGenel.Location = new Point(16, 12);
            pnlGenel.Name = "pnlGenel";
            pnlGenel.Size = new Size(968, 112);
            pnlGenel.TabIndex = 0;
            pnlGenel.Tag = "yuzey";
            // 
            // lblGenelBaslik
            // 
            lblGenelBaslik.AutoSize = true;
            lblGenelBaslik.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblGenelBaslik.Location = new Point(12, 10);
            lblGenelBaslik.Name = "lblGenelBaslik";
            lblGenelBaslik.Size = new Size(91, 19);
            lblGenelBaslik.TabIndex = 0;
            lblGenelBaslik.Text = "Genel ayarlar";
            // 
            // lblGaranti
            // 
            lblGaranti.AutoSize = true;
            lblGaranti.Location = new Point(12, 40);
            lblGaranti.Name = "lblGaranti";
            lblGaranti.Size = new Size(129, 19);
            lblGaranti.TabIndex = 1;
            lblGaranti.Tag = "soluk";
            lblGaranti.Text = "Garanti süresi (gün)";
            // 
            // nudGaranti
            // 
            nudGaranti.Location = new Point(14, 66);
            nudGaranti.Maximum = new decimal(new int[] { 3650, 0, 0, 0 });
            nudGaranti.Name = "nudGaranti";
            nudGaranti.Size = new Size(160, 25);
            nudGaranti.TabIndex = 0;
            // 
            // lblUcretInceleme
            // 
            lblUcretInceleme.AutoSize = true;
            lblUcretInceleme.Location = new Point(200, 40);
            lblUcretInceleme.Name = "lblUcretInceleme";
            lblUcretInceleme.Size = new Size(121, 19);
            lblUcretInceleme.TabIndex = 2;
            lblUcretInceleme.Tag = "soluk";
            lblUcretInceleme.Text = "İnceleme ücreti (₺)";
            // 
            // nudInceleme
            // 
            nudInceleme.Location = new Point(202, 66);
            nudInceleme.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudInceleme.Name = "nudInceleme";
            nudInceleme.Size = new Size(160, 25);
            nudInceleme.TabIndex = 1;
            nudInceleme.ThousandsSeparator = true;
            // 
            // btnAyarKaydet
            // 
            btnAyarKaydet.Location = new Point(388, 62);
            btnAyarKaydet.Name = "btnAyarKaydet";
            btnAyarKaydet.Size = new Size(110, 32);
            btnAyarKaydet.TabIndex = 2;
            btnAyarKaydet.Tag = "vurgu";
            btnAyarKaydet.Text = "Kaydet";
            btnAyarKaydet.Click += btnAyarKaydet_Click;
            // 
            // chkKatalog
            // 
            chkKatalog.AutoSize = true;
            chkKatalog.Location = new Point(390, 36);
            chkKatalog.Name = "chkKatalog";
            chkKatalog.Size = new Size(252, 23);
            chkKatalog.TabIndex = 4;
            chkKatalog.Text = "Katalog görsellerini otomatik kullan";
            chkKatalog.UseVisualStyleBackColor = true;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(512, 69);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(0, 19);
            lblDurum.TabIndex = 3;
            lblDurum.Tag = "soluk";
            // 
            // pnlFiyat
            // 
            pnlFiyat.Controls.Add(tabFiyat);
            pnlFiyat.Controls.Add(pnlSekme);
            pnlFiyat.Dock = DockStyle.Fill;
            pnlFiyat.Location = new Point(0, 128);
            pnlFiyat.Name = "pnlFiyat";
            pnlFiyat.Padding = new Padding(16, 8, 16, 12);
            pnlFiyat.Size = new Size(1000, 552);
            pnlFiyat.TabIndex = 1;
            // 
            // tabFiyat
            // 
            tabFiyat.Controls.Add(tabHizmet);
            tabFiyat.Controls.Add(tabParca);
            tabFiyat.Dock = DockStyle.Fill;
            tabFiyat.Location = new Point(16, 50);
            tabFiyat.Name = "tabFiyat";
            tabFiyat.SelectedIndex = 0;
            tabFiyat.Size = new Size(968, 490);
            tabFiyat.TabIndex = 1;
            // 
            // tabHizmet
            // 
            tabHizmet.Controls.Add(dgvHizmet);
            tabHizmet.Controls.Add(pnlHizmetForm);
            tabHizmet.Location = new Point(4, 26);
            tabHizmet.Name = "tabHizmet";
            tabHizmet.Size = new Size(960, 460);
            tabHizmet.TabIndex = 0;
            tabHizmet.Text = "İşçilik tarifesi";
            // 
            // dgvHizmet
            // 
            dgvHizmet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHizmet.ColumnHeadersHeight = 34;
            dgvHizmet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvHizmet.Dock = DockStyle.Fill;
            dgvHizmet.Location = new Point(0, 0);
            dgvHizmet.Name = "dgvHizmet";
            dgvHizmet.RowTemplate.Height = 30;
            dgvHizmet.Size = new Size(960, 376);
            dgvHizmet.TabIndex = 0;
            dgvHizmet.CellClick += dgvHizmet_CellClick;
            dgvHizmet.CellFormatting += dgvPara_CellFormatting;
            // 
            // pnlHizmetForm
            // 
            pnlHizmetForm.AutoSize = true;
            pnlHizmetForm.Controls.Add(lblTur);
            pnlHizmetForm.Controls.Add(cmbTur);
            pnlHizmetForm.Controls.Add(lblHizmet);
            pnlHizmetForm.Controls.Add(txtHizmet);
            pnlHizmetForm.Controls.Add(lblUcret);
            pnlHizmetForm.Controls.Add(nudUcret);
            pnlHizmetForm.Controls.Add(btnEkle);
            pnlHizmetForm.Controls.Add(btnGuncelle);
            pnlHizmetForm.Controls.Add(btnSil);
            pnlHizmetForm.Controls.Add(btnTemizle);
            pnlHizmetForm.Dock = DockStyle.Bottom;
            pnlHizmetForm.Location = new Point(0, 376);
            pnlHizmetForm.Name = "pnlHizmetForm";
            pnlHizmetForm.Padding = new Padding(0, 8, 0, 0);
            pnlHizmetForm.Size = new Size(960, 84);
            pnlHizmetForm.TabIndex = 1;
            // 
            // lblTur
            // 
            lblTur.AutoSize = true;
            lblTur.Location = new Point(0, 16);
            lblTur.Margin = new Padding(0, 8, 4, 0);
            lblTur.Name = "lblTur";
            lblTur.Size = new Size(29, 19);
            lblTur.TabIndex = 0;
            lblTur.Text = "Tür";
            // 
            // cmbTur
            // 
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.Location = new Point(36, 13);
            cmbTur.Margin = new Padding(3, 5, 12, 3);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(160, 25);
            cmbTur.TabIndex = 0;
            // 
            // lblHizmet
            // 
            lblHizmet.AutoSize = true;
            lblHizmet.Location = new Point(208, 16);
            lblHizmet.Margin = new Padding(0, 8, 4, 0);
            lblHizmet.Name = "lblHizmet";
            lblHizmet.Size = new Size(52, 19);
            lblHizmet.TabIndex = 1;
            lblHizmet.Text = "Hizmet";
            // 
            // txtHizmet
            // 
            txtHizmet.Location = new Point(267, 13);
            txtHizmet.Margin = new Padding(3, 5, 12, 3);
            txtHizmet.MaxLength = 100;
            txtHizmet.Name = "txtHizmet";
            txtHizmet.Size = new Size(260, 25);
            txtHizmet.TabIndex = 1;
            // 
            // lblUcret
            // 
            lblUcret.AutoSize = true;
            lblUcret.Location = new Point(539, 16);
            lblUcret.Margin = new Padding(0, 8, 4, 0);
            lblUcret.Name = "lblUcret";
            lblUcret.Size = new Size(62, 19);
            lblUcret.TabIndex = 2;
            lblUcret.Text = "Ücret (₺)";
            // 
            // nudUcret
            // 
            nudUcret.Location = new Point(608, 13);
            nudUcret.Margin = new Padding(3, 5, 12, 3);
            nudUcret.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudUcret.Name = "nudUcret";
            nudUcret.Size = new Size(100, 25);
            nudUcret.TabIndex = 2;
            nudUcret.ThousandsSeparator = true;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(723, 11);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(90, 32);
            btnEkle.TabIndex = 3;
            btnEkle.Tag = "vurgu";
            btnEkle.Text = "+ Ekle";
            btnEkle.Click += btnEkle_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(819, 11);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(90, 32);
            btnGuncelle.TabIndex = 4;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(3, 49);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(70, 32);
            btnSil.TabIndex = 5;
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(79, 49);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(80, 32);
            btnTemizle.TabIndex = 6;
            btnTemizle.Text = "Temizle";
            btnTemizle.Click += btnTemizle_Click;
            // 
            // tabParca
            // 
            tabParca.Controls.Add(dgvParca);
            tabParca.Controls.Add(lblParcaNot);
            tabParca.Location = new Point(4, 24);
            tabParca.Name = "tabParca";
            tabParca.Size = new Size(160, 0);
            tabParca.TabIndex = 1;
            tabParca.Text = "Parça satış fiyatları";
            // 
            // dgvParca
            // 
            dgvParca.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvParca.ColumnHeadersHeight = 34;
            dgvParca.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvParca.Dock = DockStyle.Fill;
            dgvParca.Location = new Point(0, 0);
            dgvParca.Name = "dgvParca";
            dgvParca.RowTemplate.Height = 30;
            dgvParca.Size = new Size(160, 0);
            dgvParca.TabIndex = 0;
            dgvParca.CellFormatting += dgvPara_CellFormatting;
            // 
            // lblParcaNot
            // 
            lblParcaNot.Dock = DockStyle.Bottom;
            lblParcaNot.Location = new Point(0, -30);
            lblParcaNot.Name = "lblParcaNot";
            lblParcaNot.Size = new Size(160, 30);
            lblParcaNot.TabIndex = 1;
            lblParcaNot.Tag = "soluk";
            lblParcaNot.Text = "Salt okunur liste: parça kayıtları depo tarafındadır.";
            lblParcaNot.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlSekme
            // 
            pnlSekme.AutoSize = true;
            pnlSekme.Controls.Add(lblFiyatBaslik);
            pnlSekme.Controls.Add(btnSekmeHizmet);
            pnlSekme.Controls.Add(btnSekmeParca);
            pnlSekme.Dock = DockStyle.Top;
            pnlSekme.Location = new Point(16, 8);
            pnlSekme.Name = "pnlSekme";
            pnlSekme.Padding = new Padding(0, 0, 0, 4);
            pnlSekme.Size = new Size(968, 42);
            pnlSekme.TabIndex = 0;
            // 
            // lblFiyatBaslik
            // 
            lblFiyatBaslik.AutoSize = true;
            lblFiyatBaslik.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblFiyatBaslik.Location = new Point(0, 7);
            lblFiyatBaslik.Margin = new Padding(0, 7, 20, 0);
            lblFiyatBaslik.Name = "lblFiyatBaslik";
            lblFiyatBaslik.Size = new Size(83, 20);
            lblFiyatBaslik.TabIndex = 0;
            lblFiyatBaslik.Text = "Fiyat listesi";
            // 
            // btnSekmeHizmet
            // 
            btnSekmeHizmet.Location = new Point(106, 3);
            btnSekmeHizmet.Name = "btnSekmeHizmet";
            btnSekmeHizmet.Size = new Size(150, 32);
            btnSekmeHizmet.TabIndex = 0;
            btnSekmeHizmet.Tag = "vurgu";
            btnSekmeHizmet.Text = "İşçilik tarifesi";
            btnSekmeHizmet.Click += btnSekmeHizmet_Click;
            // 
            // btnSekmeParca
            // 
            btnSekmeParca.Location = new Point(262, 3);
            btnSekmeParca.Name = "btnSekmeParca";
            btnSekmeParca.Size = new Size(170, 32);
            btnSekmeParca.TabIndex = 1;
            btnSekmeParca.Text = "Parça satış fiyatları";
            btnSekmeParca.Click += btnSekmeParca_Click;
            // 
            // AyarlarEkrani
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlFiyat);
            Controls.Add(pnlUstBosluk);
            Font = new Font("Segoe UI", 10F);
            Name = "AyarlarEkrani";
            Size = new Size(1000, 680);
            Load += AyarlarEkrani_Load;
            pnlUstBosluk.ResumeLayout(false);
            pnlGenel.ResumeLayout(false);
            pnlGenel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudGaranti).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudInceleme).EndInit();
            pnlFiyat.ResumeLayout(false);
            pnlFiyat.PerformLayout();
            tabFiyat.ResumeLayout(false);
            tabHizmet.ResumeLayout(false);
            tabHizmet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHizmet).EndInit();
            pnlHizmetForm.ResumeLayout(false);
            pnlHizmetForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudUcret).EndInit();
            tabParca.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvParca).EndInit();
            pnlSekme.ResumeLayout(false);
            pnlSekme.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUstBosluk;
        private Panel pnlGenel;
        private Label lblGenelBaslik;
        private Label lblGaranti;
        private NumericUpDown nudGaranti;
        private Label lblUcretInceleme;
        private NumericUpDown nudInceleme;
        private Button btnAyarKaydet;
        private Label lblDurum;
        private CheckBox chkKatalog;
        private Panel pnlFiyat;
        private FlowLayoutPanel pnlSekme;
        private Label lblFiyatBaslik;
        private Button btnSekmeHizmet;
        private Button btnSekmeParca;
        private TabControl tabFiyat;
        private TabPage tabHizmet;
        private DataGridView dgvHizmet;
        private FlowLayoutPanel pnlHizmetForm;
        private Label lblTur;
        private ComboBox cmbTur;
        private Label lblHizmet;
        private TextBox txtHizmet;
        private Label lblUcret;
        private NumericUpDown nudUcret;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private TabPage tabParca;
        private DataGridView dgvParca;
        private Label lblParcaNot;
    }
}
