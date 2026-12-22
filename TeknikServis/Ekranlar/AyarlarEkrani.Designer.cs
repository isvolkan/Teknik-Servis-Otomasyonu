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
            nudGaranti = new TeknikServis.Siniflar.SayiKutusu();
            lblUcretInceleme = new Label();
            nudInceleme = new TeknikServis.Siniflar.SayiKutusu();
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
            nudUcret = new TeknikServis.Siniflar.SayiKutusu();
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
            btnSekmeKargo = new Button();
            tabKargo = new TabPage();
            dgvKargo = new DataGridView();
            pnlKargoForm = new FlowLayoutPanel();
            lblKargoAd = new Label();
            txtKargoAd = new TextBox();
            lblKargoKucuk = new Label();
            nudKargoKucuk = new TeknikServis.Siniflar.SayiKutusu();
            lblKargoBuyuk = new Label();
            nudKargoBuyuk = new TeknikServis.Siniflar.SayiKutusu();
            btnKargoEkle = new Button();
            btnKargoGuncelle = new Button();
            btnKargoSil = new Button();
            btnKargoPasif = new Button();
            btnKargoTemizle = new Button();
            lblIban = new Label();
            txtIban = new TextBox();
            btnIbanKaydet = new Button();
            pnlVeri = new Panel();
            pnlVeriIc = new Panel();
            lblVeriBaslik = new Label();
            btnDemoSifirla = new Button();
            lblYedek = new Label();
            cmbYedek = new ComboBox();
            btnGeriYukle = new Button();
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
            tabKargo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKargo).BeginInit();
            pnlKargoForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudKargoKucuk).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudKargoBuyuk).BeginInit();
            pnlVeri.SuspendLayout();
            pnlVeriIc.SuspendLayout();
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
            nudGaranti.TamSayi = true;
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
            nudInceleme.TamSayi = true;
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
            pnlFiyat.Size = new Size(1000, 484);
            pnlFiyat.TabIndex = 1;
            // 
            // tabFiyat
            // 
            tabFiyat.Controls.Add(tabHizmet);
            tabFiyat.Controls.Add(tabParca);
            tabFiyat.Controls.Add(tabKargo);
            tabFiyat.Dock = DockStyle.Fill;
            tabFiyat.Location = new Point(16, 50);
            tabFiyat.Name = "tabFiyat";
            tabFiyat.SelectedIndex = 0;
            tabFiyat.Size = new Size(968, 422);
            tabFiyat.TabIndex = 1;
            // 
            // tabHizmet
            // 
            tabHizmet.Controls.Add(dgvHizmet);
            tabHizmet.Controls.Add(pnlHizmetForm);
            tabHizmet.Location = new Point(4, 26);
            tabHizmet.Name = "tabHizmet";
            tabHizmet.Size = new Size(960, 392);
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
            dgvHizmet.Size = new Size(960, 308);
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
            pnlHizmetForm.Location = new Point(0, 308);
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
            pnlSekme.Controls.Add(btnSekmeKargo);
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
            // btnSekmeKargo
            // 
            btnSekmeKargo.Location = new Point(438, 3);
            btnSekmeKargo.Name = "btnSekmeKargo";
            btnSekmeKargo.Size = new Size(140, 32);
            btnSekmeKargo.TabIndex = 2;
            btnSekmeKargo.Text = "Kargo tarifesi";
            btnSekmeKargo.Click += btnSekmeKargo_Click;
            // 
            // tabKargo
            // 
            tabKargo.Controls.Add(dgvKargo);
            tabKargo.Controls.Add(pnlKargoForm);
            tabKargo.Location = new Point(4, 24);
            tabKargo.Name = "tabKargo";
            tabKargo.Size = new Size(960, 394);
            tabKargo.TabIndex = 2;
            tabKargo.Text = "Kargo tarifesi";
            // 
            // dgvKargo
            // 
            dgvKargo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKargo.ColumnHeadersHeight = 34;
            dgvKargo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvKargo.Dock = DockStyle.Fill;
            dgvKargo.Location = new Point(0, 0);
            dgvKargo.Name = "dgvKargo";
            dgvKargo.RowTemplate.Height = 30;
            dgvKargo.Size = new Size(960, 270);
            dgvKargo.TabIndex = 0;
            dgvKargo.CellClick += dgvKargo_CellClick;
            dgvKargo.CellFormatting += dgvKargo_CellFormatting;
            // 
            // pnlKargoForm
            // 
            pnlKargoForm.AutoSize = true;
            pnlKargoForm.Controls.Add(lblKargoAd);
            pnlKargoForm.Controls.Add(txtKargoAd);
            pnlKargoForm.Controls.Add(lblKargoKucuk);
            pnlKargoForm.Controls.Add(nudKargoKucuk);
            pnlKargoForm.Controls.Add(lblKargoBuyuk);
            pnlKargoForm.Controls.Add(nudKargoBuyuk);
            pnlKargoForm.Controls.Add(btnKargoEkle);
            pnlKargoForm.Controls.Add(btnKargoGuncelle);
            pnlKargoForm.Controls.Add(btnKargoSil);
            pnlKargoForm.Controls.Add(btnKargoPasif);
            pnlKargoForm.Controls.Add(btnKargoTemizle);
            pnlKargoForm.Controls.Add(lblIban);
            pnlKargoForm.Controls.Add(txtIban);
            pnlKargoForm.Controls.Add(btnIbanKaydet);
            pnlKargoForm.Dock = DockStyle.Bottom;
            pnlKargoForm.Location = new Point(0, 270);
            pnlKargoForm.Name = "pnlKargoForm";
            pnlKargoForm.Padding = new Padding(0, 8, 0, 0);
            pnlKargoForm.Size = new Size(960, 124);
            pnlKargoForm.TabIndex = 1;
            pnlKargoForm.SetFlowBreak(btnKargoTemizle, true);
            // 
            // lblKargoAd
            // 
            lblKargoAd.AutoSize = true;
            lblKargoAd.Location = new Point(0, 16);
            lblKargoAd.Margin = new Padding(0, 8, 4, 0);
            lblKargoAd.Name = "lblKargoAd";
            lblKargoAd.Size = new Size(43, 19);
            lblKargoAd.TabIndex = 0;
            lblKargoAd.Text = "Firma";
            // 
            // txtKargoAd
            // 
            txtKargoAd.Location = new Point(50, 13);
            txtKargoAd.Margin = new Padding(3, 5, 12, 3);
            txtKargoAd.MaxLength = 60;
            txtKargoAd.Name = "txtKargoAd";
            txtKargoAd.Size = new Size(200, 25);
            txtKargoAd.TabIndex = 0;
            // 
            // lblKargoKucuk
            // 
            lblKargoKucuk.AutoSize = true;
            lblKargoKucuk.Location = new Point(262, 16);
            lblKargoKucuk.Margin = new Padding(0, 8, 4, 0);
            lblKargoKucuk.Name = "lblKargoKucuk";
            lblKargoKucuk.Size = new Size(110, 19);
            lblKargoKucuk.TabIndex = 1;
            lblKargoKucuk.Text = "Küçük paket (₺)";
            // 
            // nudKargoKucuk
            // 
            nudKargoKucuk.Location = new Point(379, 13);
            nudKargoKucuk.Margin = new Padding(3, 5, 12, 3);
            nudKargoKucuk.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudKargoKucuk.Name = "nudKargoKucuk";
            nudKargoKucuk.Size = new Size(90, 25);
            nudKargoKucuk.TabIndex = 1;
            nudKargoKucuk.ThousandsSeparator = true;
            // 
            // lblKargoBuyuk
            // 
            lblKargoBuyuk.AutoSize = true;
            lblKargoBuyuk.Location = new Point(481, 16);
            lblKargoBuyuk.Margin = new Padding(0, 8, 4, 0);
            lblKargoBuyuk.Name = "lblKargoBuyuk";
            lblKargoBuyuk.Size = new Size(108, 19);
            lblKargoBuyuk.TabIndex = 2;
            lblKargoBuyuk.Text = "Büyük paket (₺)";
            // 
            // nudKargoBuyuk
            // 
            nudKargoBuyuk.Location = new Point(596, 13);
            nudKargoBuyuk.Margin = new Padding(3, 5, 12, 3);
            nudKargoBuyuk.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudKargoBuyuk.Name = "nudKargoBuyuk";
            nudKargoBuyuk.Size = new Size(90, 25);
            nudKargoBuyuk.TabIndex = 2;
            nudKargoBuyuk.ThousandsSeparator = true;
            // 
            // btnKargoEkle
            // 
            btnKargoEkle.Location = new Point(701, 11);
            btnKargoEkle.Name = "btnKargoEkle";
            btnKargoEkle.Size = new Size(90, 32);
            btnKargoEkle.TabIndex = 3;
            btnKargoEkle.Tag = "vurgu";
            btnKargoEkle.Text = "+ Ekle";
            btnKargoEkle.Click += btnKargoEkle_Click;
            // 
            // btnKargoGuncelle
            // 
            btnKargoGuncelle.Location = new Point(797, 11);
            btnKargoGuncelle.Name = "btnKargoGuncelle";
            btnKargoGuncelle.Size = new Size(90, 32);
            btnKargoGuncelle.TabIndex = 4;
            btnKargoGuncelle.Text = "Güncelle";
            btnKargoGuncelle.Click += btnKargoGuncelle_Click;
            // 
            // btnKargoSil
            // 
            btnKargoSil.Location = new Point(3, 49);
            btnKargoSil.Name = "btnKargoSil";
            btnKargoSil.Size = new Size(70, 32);
            btnKargoSil.TabIndex = 5;
            btnKargoSil.Text = "Sil";
            btnKargoSil.Click += btnKargoSil_Click;
            // 
            // btnKargoPasif
            // 
            btnKargoPasif.Location = new Point(79, 49);
            btnKargoPasif.Name = "btnKargoPasif";
            btnKargoPasif.Size = new Size(100, 32);
            btnKargoPasif.TabIndex = 6;
            btnKargoPasif.Text = "Pasif yap";
            btnKargoPasif.Click += btnKargoPasif_Click;
            // 
            // btnKargoTemizle
            // 
            btnKargoTemizle.Location = new Point(185, 49);
            btnKargoTemizle.Name = "btnKargoTemizle";
            btnKargoTemizle.Size = new Size(80, 32);
            btnKargoTemizle.TabIndex = 7;
            btnKargoTemizle.Text = "Temizle";
            btnKargoTemizle.Click += btnKargoTemizle_Click;
            // 
            // lblIban
            // 
            lblIban.AutoSize = true;
            lblIban.Location = new Point(0, 92);
            lblIban.Margin = new Padding(0, 8, 4, 0);
            lblIban.Name = "lblIban";
            lblIban.Size = new Size(180, 19);
            lblIban.TabIndex = 8;
            lblIban.Text = "Havale/EFT için IBAN";
            // 
            // txtIban
            // 
            txtIban.Location = new Point(187, 89);
            txtIban.Margin = new Padding(3, 5, 12, 3);
            txtIban.MaxLength = 40;
            txtIban.Name = "txtIban";
            txtIban.Size = new Size(290, 25);
            txtIban.TabIndex = 8;
            // 
            // btnIbanKaydet
            // 
            btnIbanKaydet.Location = new Point(492, 87);
            btnIbanKaydet.Name = "btnIbanKaydet";
            btnIbanKaydet.Size = new Size(120, 32);
            btnIbanKaydet.TabIndex = 9;
            btnIbanKaydet.Text = "IBAN'ı kaydet";
            btnIbanKaydet.Click += btnIbanKaydet_Click;
            // 
            // pnlVeri
            // 
            pnlVeri.Controls.Add(pnlVeriIc);
            pnlVeri.Dock = DockStyle.Bottom;
            pnlVeri.Location = new Point(0, 612);
            pnlVeri.Name = "pnlVeri";
            pnlVeri.Padding = new Padding(16, 0, 16, 12);
            pnlVeri.Size = new Size(1000, 68);
            pnlVeri.TabIndex = 2;
            // 
            // pnlVeriIc
            // 
            pnlVeriIc.Controls.Add(lblVeriBaslik);
            pnlVeriIc.Controls.Add(btnDemoSifirla);
            pnlVeriIc.Controls.Add(lblYedek);
            pnlVeriIc.Controls.Add(cmbYedek);
            pnlVeriIc.Controls.Add(btnGeriYukle);
            pnlVeriIc.Dock = DockStyle.Fill;
            pnlVeriIc.Location = new Point(16, 0);
            pnlVeriIc.Name = "pnlVeriIc";
            pnlVeriIc.Size = new Size(968, 56);
            pnlVeriIc.TabIndex = 0;
            pnlVeriIc.Tag = "yuzey";
            // 
            // lblVeriBaslik
            // 
            lblVeriBaslik.AutoSize = true;
            lblVeriBaslik.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblVeriBaslik.Location = new Point(12, 18);
            lblVeriBaslik.Name = "lblVeriBaslik";
            lblVeriBaslik.Size = new Size(95, 19);
            lblVeriBaslik.TabIndex = 0;
            lblVeriBaslik.Text = "Veri ve yedek";
            // 
            // btnDemoSifirla
            // 
            btnDemoSifirla.Location = new Point(124, 12);
            btnDemoSifirla.Name = "btnDemoSifirla";
            btnDemoSifirla.Size = new Size(180, 32);
            btnDemoSifirla.TabIndex = 0;
            btnDemoSifirla.Text = "Demo verisine sıfırla";
            btnDemoSifirla.Click += btnDemoSifirla_Click;
            // 
            // lblYedek
            // 
            lblYedek.AutoSize = true;
            lblYedek.Location = new Point(314, 18);
            lblYedek.Name = "lblYedek";
            lblYedek.Size = new Size(45, 19);
            lblYedek.TabIndex = 1;
            lblYedek.Tag = "soluk";
            lblYedek.Text = "Yedek";
            // 
            // cmbYedek
            // 
            cmbYedek.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbYedek.FormattingEnabled = true;
            cmbYedek.Location = new Point(362, 15);
            cmbYedek.Name = "cmbYedek";
            cmbYedek.Size = new Size(244, 25);
            cmbYedek.TabIndex = 1;
            // 
            // btnGeriYukle
            // 
            btnGeriYukle.Location = new Point(612, 12);
            btnGeriYukle.Name = "btnGeriYukle";
            btnGeriYukle.Size = new Size(120, 32);
            btnGeriYukle.TabIndex = 2;
            btnGeriYukle.Text = "Geri yükle";
            btnGeriYukle.Click += btnGeriYukle_Click;
            // 
            // AyarlarEkrani
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlFiyat);
            Controls.Add(pnlVeri);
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
            ((System.ComponentModel.ISupportInitialize)nudKargoBuyuk).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudKargoKucuk).EndInit();
            pnlKargoForm.ResumeLayout(false);
            pnlKargoForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKargo).EndInit();
            tabKargo.ResumeLayout(false);
            tabKargo.PerformLayout();
            pnlVeri.ResumeLayout(false);
            pnlVeriIc.ResumeLayout(false);
            pnlVeriIc.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUstBosluk;
        private Panel pnlGenel;
        private Label lblGenelBaslik;
        private Label lblGaranti;
        private TeknikServis.Siniflar.SayiKutusu nudGaranti;
        private Label lblUcretInceleme;
        private TeknikServis.Siniflar.SayiKutusu nudInceleme;
        private Button btnAyarKaydet;
        private Label lblDurum;
        private CheckBox chkKatalog;
        private Panel pnlFiyat;
        private FlowLayoutPanel pnlSekme;
        private Label lblFiyatBaslik;
        private Button btnSekmeHizmet;
        private Button btnSekmeParca;
        private Button btnSekmeKargo;
        private TabPage tabKargo;
        private DataGridView dgvKargo;
        private FlowLayoutPanel pnlKargoForm;
        private Label lblKargoAd;
        private TextBox txtKargoAd;
        private Label lblKargoKucuk;
        private TeknikServis.Siniflar.SayiKutusu nudKargoKucuk;
        private Label lblKargoBuyuk;
        private TeknikServis.Siniflar.SayiKutusu nudKargoBuyuk;
        private Button btnKargoEkle;
        private Button btnKargoGuncelle;
        private Button btnKargoSil;
        private Button btnKargoPasif;
        private Button btnKargoTemizle;
        private Label lblIban;
        private TextBox txtIban;
        private Button btnIbanKaydet;
        private TabControl tabFiyat;
        private TabPage tabHizmet;
        private DataGridView dgvHizmet;
        private FlowLayoutPanel pnlHizmetForm;
        private Label lblTur;
        private ComboBox cmbTur;
        private Label lblHizmet;
        private TextBox txtHizmet;
        private Label lblUcret;
        private TeknikServis.Siniflar.SayiKutusu nudUcret;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private TabPage tabParca;
        private DataGridView dgvParca;
        private Label lblParcaNot;
        private Panel pnlVeri;
        private Panel pnlVeriIc;
        private Label lblVeriBaslik;
        private Button btnDemoSifirla;
        private Label lblYedek;
        private ComboBox cmbYedek;
        private Button btnGeriYukle;
    }
}
