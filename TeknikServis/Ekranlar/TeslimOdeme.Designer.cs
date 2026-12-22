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
            chkKargoyaVerilen = new CheckBox();
            rdoHavale = new RadioButton();
            lblTeslimSekli = new Label();
            pnlTeslimSekli = new Panel();
            rdoTeslimElden = new RadioButton();
            rdoTeslimKargo = new RadioButton();
            pnlKargo = new Panel();
            lblKargoFirma = new Label();
            cmbKargoFirma = new ComboBox();
            lblKargoUcret = new Label();
            nudKargoUcret = new TeknikServis.Siniflar.SayiKutusu();
            lblTarife = new Label();
            lblAdres = new Label();
            txtAdres = new TextBox();
            chkAdresKaydet = new CheckBox();
            lblAsama = new Label();
            btnKargoHazirla = new Button();
            btnOdemeAlindi = new Button();
            txtTakipNo = new TextBox();
            btnKargoyaVer = new Button();
            btnTakipDuzelt = new Button();
            btnGeriDondu = new Button();
            pnlDetay.SuspendLayout();
            pnlTeslimSekli.SuspendLayout();
            pnlKargo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudKargoUcret).BeginInit();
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
            pnlDetay.Controls.Add(rdoHavale);
            pnlDetay.Controls.Add(lblTeslimSekli);
            pnlDetay.Controls.Add(pnlTeslimSekli);
            pnlDetay.Controls.Add(pnlKargo);
            pnlDetay.Controls.Add(lblAsama);
            pnlDetay.Controls.Add(btnKargoHazirla);
            pnlDetay.Controls.Add(btnOdemeAlindi);
            pnlDetay.Controls.Add(txtTakipNo);
            pnlDetay.Controls.Add(btnKargoyaVer);
            pnlDetay.Controls.Add(btnTakipDuzelt);
            pnlDetay.Controls.Add(btnGeriDondu);
            pnlDetay.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            pnlDetay.Location = new Point(466, 42);
            pnlDetay.Name = "pnlDetay";
            pnlDetay.Size = new Size(554, 638);
            pnlDetay.AutoScroll = true;
            pnlDetay.Tag = "yuzey";
            pnlDetay.Resize += pnlDetay_Resize;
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
            dgvKalemler.RowTemplate.MinimumHeight = 30;
            dgvKalemler.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvKalemler.ReadOnly = true;
            dgvKalemler.RowHeadersVisible = false;
            dgvKalemler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKalemler.MultiSelect = false;
            dgvKalemler.Location = new Point(16, 168);
            dgvKalemler.Name = "dgvKalemler";
            dgvKalemler.Size = new Size(522, 94);
            dgvKalemler.TabIndex = 1;
            //
            // colKalem
            //
            colKalem.HeaderText = "Kalem";
            colKalem.Name = "colKalem";
            colKalem.FillWeight = 220F;
            colKalem.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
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
            lblTutarBaslik.Location = new Point(16, 264);
            lblTutarBaslik.Name = "lblTutarBaslik";
            lblTutarBaslik.AutoSize = true;
            lblTutarBaslik.Tag = "soluk";
            lblTutarBaslik.Text = "Alınacak tutar";
            //
            // lblTutar
            //
            lblTutar.Location = new Point(12, 284);
            lblTutar.Name = "lblTutar";
            lblTutar.AutoSize = true;
            lblTutar.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
            lblTutar.Tag = "ikon";
            lblTutar.Text = "0 ₺";
            //
            // lblNot
            //
            lblNot.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblNot.Location = new Point(200, 266);
            lblNot.Name = "lblNot";
            lblNot.Size = new Size(338, 60);
            lblNot.TextAlign = ContentAlignment.MiddleRight;
            lblNot.Tag = "soluk";
            lblNot.Text = "";
            //
            // lblOdeme
            //
            lblOdeme.Location = new Point(16, 520);
            lblOdeme.Name = "lblOdeme";
            lblOdeme.AutoSize = true;
            lblOdeme.Tag = "soluk";
            lblOdeme.Text = "Ödeme türü";
            //
            // rdoNakit
            //
            rdoNakit.Location = new Point(110, 518);
            rdoNakit.Name = "rdoNakit";
            rdoNakit.AutoSize = true;
            rdoNakit.Checked = true;
            rdoNakit.TabStop = true;
            rdoNakit.TabIndex = 2;
            rdoNakit.Text = "Nakit";
            //
            // rdoKart
            //
            rdoKart.Location = new Point(186, 518);
            rdoKart.Name = "rdoKart";
            rdoKart.AutoSize = true;
            rdoKart.TabIndex = 3;
            rdoKart.Text = "Kart";
            //
            // btnFis
            //
            btnFis.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnFis.Location = new Point(434, 330);
            btnFis.Name = "btnFis";
            btnFis.Size = new Size(104, 30);
            btnFis.TabIndex = 4;
            btnFis.Text = "Teslim fişi";
            btnFis.Click += btnFis_Click;
            //
            // btnTeslim
            //
            btnTeslim.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTeslim.Location = new Point(310, 588);
            btnTeslim.Name = "btnTeslim";
            btnTeslim.Size = new Size(228, 32);
            btnTeslim.TabIndex = 5;
            btnTeslim.Tag = "vurgu";
            btnTeslim.Text = "Teslim et ve ödemeyi al";
            btnTeslim.Click += btnTeslim_Click;
            //
            // chkKargoyaVerilen
            //
            chkKargoyaVerilen.AutoSize = true;
            chkKargoyaVerilen.Location = new Point(270, 16);
            chkKargoyaVerilen.Name = "chkKargoyaVerilen";
            chkKargoyaVerilen.TabIndex = 6;
            chkKargoyaVerilen.Text = "Kargoya verilenler";
            chkKargoyaVerilen.CheckedChanged += chkKargoyaVerilen_CheckedChanged;
            //
            // rdoHavale
            //
            rdoHavale.AutoSize = true;
            rdoHavale.Location = new Point(258, 518);
            rdoHavale.Name = "rdoHavale";
            rdoHavale.TabIndex = 14;
            rdoHavale.Text = "Havale / EFT";
            //
            // lblTeslimSekli
            //
            lblTeslimSekli.AutoSize = true;
            lblTeslimSekli.Location = new Point(16, 338);
            lblTeslimSekli.Name = "lblTeslimSekli";
            lblTeslimSekli.Tag = "soluk";
            lblTeslimSekli.Text = "Teslim şekli";
            //
            // pnlTeslimSekli
            //
            pnlTeslimSekli.Controls.Add(rdoTeslimElden);
            pnlTeslimSekli.Controls.Add(rdoTeslimKargo);
            pnlTeslimSekli.Location = new Point(120, 333);
            pnlTeslimSekli.Name = "pnlTeslimSekli";
            pnlTeslimSekli.Size = new Size(156, 28);
            pnlTeslimSekli.TabIndex = 7;
            pnlTeslimSekli.Tag = "yuzey";
            //
            // rdoTeslimElden
            //
            rdoTeslimElden.AutoSize = true;
            rdoTeslimElden.Checked = true;
            rdoTeslimElden.Location = new Point(0, 2);
            rdoTeslimElden.Name = "rdoTeslimElden";
            rdoTeslimElden.TabIndex = 0;
            rdoTeslimElden.TabStop = true;
            rdoTeslimElden.Text = "Elden";
            rdoTeslimElden.CheckedChanged += rdoTeslimSekli_CheckedChanged;
            //
            // rdoTeslimKargo
            //
            rdoTeslimKargo.AutoSize = true;
            rdoTeslimKargo.Location = new Point(84, 2);
            rdoTeslimKargo.Name = "rdoTeslimKargo";
            rdoTeslimKargo.TabIndex = 1;
            rdoTeslimKargo.Text = "Kargo";
            rdoTeslimKargo.CheckedChanged += rdoTeslimSekli_CheckedChanged;
            //
            // pnlKargo
            //
            pnlKargo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlKargo.Controls.Add(lblKargoFirma);
            pnlKargo.Controls.Add(cmbKargoFirma);
            pnlKargo.Controls.Add(lblKargoUcret);
            pnlKargo.Controls.Add(nudKargoUcret);
            pnlKargo.Controls.Add(lblTarife);
            pnlKargo.Controls.Add(lblAdres);
            pnlKargo.Controls.Add(txtAdres);
            pnlKargo.Controls.Add(chkAdresKaydet);
            pnlKargo.Location = new Point(16, 366);
            pnlKargo.Name = "pnlKargo";
            pnlKargo.Size = new Size(522, 146);
            pnlKargo.TabIndex = 8;
            pnlKargo.Tag = "yuzey";
            //
            // lblKargoFirma
            //
            lblKargoFirma.AutoSize = true;
            lblKargoFirma.Location = new Point(0, 0);
            lblKargoFirma.Name = "lblKargoFirma";
            lblKargoFirma.Tag = "soluk";
            lblKargoFirma.Text = "Kargo firması";
            //
            // cmbKargoFirma
            //
            cmbKargoFirma.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKargoFirma.Location = new Point(0, 20);
            cmbKargoFirma.Name = "cmbKargoFirma";
            cmbKargoFirma.Size = new Size(200, 25);
            cmbKargoFirma.TabIndex = 0;
            cmbKargoFirma.SelectedIndexChanged += cmbKargoFirma_SelectedIndexChanged;
            //
            // lblKargoUcret
            //
            lblKargoUcret.AutoSize = true;
            lblKargoUcret.Location = new Point(214, 0);
            lblKargoUcret.Name = "lblKargoUcret";
            lblKargoUcret.Tag = "soluk";
            lblKargoUcret.Text = "Kargo ücreti (₺)";
            //
            // nudKargoUcret
            //
            nudKargoUcret.Location = new Point(214, 20);
            nudKargoUcret.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudKargoUcret.Name = "nudKargoUcret";
            nudKargoUcret.Size = new Size(110, 25);
            nudKargoUcret.TabIndex = 1;
            nudKargoUcret.ThousandsSeparator = true;
            nudKargoUcret.ValueChanged += nudKargoUcret_ValueChanged;
            //
            // lblTarife
            //
            lblTarife.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTarife.Location = new Point(176, 50);
            lblTarife.Name = "lblTarife";
            lblTarife.Size = new Size(346, 20);
            lblTarife.Tag = "soluk";
            lblTarife.Text = "";
            lblTarife.TextAlign = ContentAlignment.TopRight;
            //
            // lblAdres
            //
            lblAdres.AutoSize = true;
            lblAdres.Location = new Point(0, 50);
            lblAdres.Name = "lblAdres";
            lblAdres.Tag = "soluk";
            lblAdres.Text = "Gönderim adresi (zorunlu)";
            //
            // txtAdres
            //
            txtAdres.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAdres.Location = new Point(0, 70);
            txtAdres.MaxLength = 300;
            txtAdres.Multiline = true;
            txtAdres.Name = "txtAdres";
            txtAdres.ScrollBars = ScrollBars.Vertical;
            txtAdres.Size = new Size(522, 44);
            txtAdres.TabIndex = 2;
            txtAdres.TextChanged += txtAdres_TextChanged;
            //
            // chkAdresKaydet
            //
            chkAdresKaydet.AutoSize = true;
            chkAdresKaydet.Checked = true;
            chkAdresKaydet.CheckState = CheckState.Checked;
            chkAdresKaydet.Location = new Point(0, 120);
            chkAdresKaydet.Name = "chkAdresKaydet";
            chkAdresKaydet.TabIndex = 3;
            chkAdresKaydet.Text = "Müşteride adres yok: bu adres ona da kaydedilsin";
            //
            // lblAsama
            //
            lblAsama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblAsama.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblAsama.Location = new Point(16, 546);
            lblAsama.Name = "lblAsama";
            lblAsama.Size = new Size(522, 40);
            lblAsama.Text = "";
            //
            // btnKargoHazirla
            //
            btnKargoHazirla.Location = new Point(16, 588);
            btnKargoHazirla.Name = "btnKargoHazirla";
            btnKargoHazirla.Size = new Size(230, 32);
            btnKargoHazirla.TabIndex = 15;
            btnKargoHazirla.Text = "1 · Müşteriye toplamı bildir";
            btnKargoHazirla.Click += btnKargoHazirla_Click;
            //
            // btnOdemeAlindi
            //
            btnOdemeAlindi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnOdemeAlindi.Location = new Point(254, 588);
            btnOdemeAlindi.Name = "btnOdemeAlindi";
            btnOdemeAlindi.Size = new Size(284, 32);
            btnOdemeAlindi.TabIndex = 16;
            btnOdemeAlindi.Tag = "vurgu";
            btnOdemeAlindi.Text = "2 · Ödeme alındı";
            btnOdemeAlindi.Click += btnOdemeAlindi_Click;
            //
            // txtTakipNo
            //
            txtTakipNo.CharacterCasing = CharacterCasing.Upper;
            txtTakipNo.Location = new Point(16, 592);
            txtTakipNo.MaxLength = 20;
            txtTakipNo.Name = "txtTakipNo";
            txtTakipNo.PlaceholderText = "Kargo takip no";
            txtTakipNo.Size = new Size(120, 25);
            txtTakipNo.TabIndex = 17;
            //
            // btnKargoyaVer
            //
            btnKargoyaVer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnKargoyaVer.Location = new Point(144, 588);
            btnKargoyaVer.Name = "btnKargoyaVer";
            btnKargoyaVer.Size = new Size(394, 32);
            btnKargoyaVer.TabIndex = 18;
            btnKargoyaVer.Tag = "vurgu";
            btnKargoyaVer.Text = "3 · Kargoya verildi, teslim et";
            btnKargoyaVer.Click += btnKargoyaVer_Click;
            //
            // btnTakipDuzelt
            //
            btnTakipDuzelt.Location = new Point(144, 588);
            btnTakipDuzelt.Name = "btnTakipDuzelt";
            btnTakipDuzelt.Size = new Size(112, 32);
            btnTakipDuzelt.TabIndex = 19;
            btnTakipDuzelt.Text = "Takip no düzelt";
            btnTakipDuzelt.Click += btnTakipDuzelt_Click;
            //
            // btnGeriDondu
            //
            btnGeriDondu.Location = new Point(264, 588);
            btnGeriDondu.Name = "btnGeriDondu";
            btnGeriDondu.Size = new Size(138, 32);
            btnGeriDondu.TabIndex = 20;
            btnGeriDondu.Text = "Kargo geri döndü…";
            btnGeriDondu.Click += btnGeriDondu_Click;
            //
            // TeslimOdeme
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Size = new Size(1040, 700);
            Controls.Add(lblListe);
            Controls.Add(dgvHazir);
            Controls.Add(pnlDetay);
            Controls.Add(chkKargoyaVerilen);
            Font = new Font("Segoe UI", 10F);
            Name = "TeslimOdeme";
            Load += TeslimOdeme_Load;
            Resize += TeslimOdeme_Resize;
            ((System.ComponentModel.ISupportInitialize)dgvHazir).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKalemler).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudKargoUcret).EndInit();
            pnlTeslimSekli.ResumeLayout(false);
            pnlTeslimSekli.PerformLayout();
            pnlKargo.ResumeLayout(false);
            pnlKargo.PerformLayout();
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
        private CheckBox chkKargoyaVerilen;
        private RadioButton rdoHavale;
        private Label lblTeslimSekli;
        private Panel pnlTeslimSekli;
        private RadioButton rdoTeslimElden;
        private RadioButton rdoTeslimKargo;
        private Panel pnlKargo;
        private Label lblKargoFirma;
        private ComboBox cmbKargoFirma;
        private Label lblKargoUcret;
        private TeknikServis.Siniflar.SayiKutusu nudKargoUcret;
        private Label lblTarife;
        private Label lblAdres;
        private TextBox txtAdres;
        private CheckBox chkAdresKaydet;
        private Label lblAsama;
        private Button btnKargoHazirla;
        private Button btnOdemeAlindi;
        private TextBox txtTakipNo;
        private Button btnKargoyaVer;
        private Button btnTakipDuzelt;
        private Button btnGeriDondu;
    }
}
