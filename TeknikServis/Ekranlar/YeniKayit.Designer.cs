namespace TeknikServis.Ekranlar
{
    partial class YeniKayit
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
            lblMusteri = new Label();
            cmbMusteri = new ComboBox();
            btnYeniMusteri = new Button();
            lblTur = new Label();
            lblMarka = new Label();
            lblModel = new Label();
            cmbTur = new ComboBox();
            cmbMarka = new ComboBox();
            cmbModel = new ComboBox();
            btnYeniModel = new Button();
            lblSeriNo = new Label();
            txtSeriNo = new TextBox();
            pnlGaranti = new Panel();
            lblGaranti = new Label();
            lblAriza = new Label();
            txtAriza = new TextBox();
            lblAksesuar = new Label();
            chkSarj = new CheckBox();
            chkKilif = new CheckBox();
            chkKutu = new CheckBox();
            chkKablo = new CheckBox();
            txtAksesuar = new TextBox();
            lblHasar = new Label();
            txtHasar = new TextBox();
            chkAciliyor = new CheckBox();
            lblOnKontrol = new Label();
            txtOnKontrol = new TextBox();
            lblModelResmi = new Label();
            picModel = new PictureBox();
            lblFotolar = new Label();
            picFoto1 = new PictureBox();
            picFoto2 = new PictureBox();
            picFoto3 = new PictureBox();
            picFoto4 = new PictureBox();
            lblGelis = new Label();
            rdoElden = new RadioButton();
            rdoKargo = new RadioButton();
            lblKargo = new Label();
            txtKargo = new TextBox();
            lblTeknisyen = new Label();
            lstTeknisyen = new ListBox();
            lblDurum = new Label();
            btnVazgec = new Button();
            btnFis = new Button();
            btnKaydet = new Button();
            pnlGaranti.SuspendLayout();
            SuspendLayout();
            //
            // lblMusteri
            //
            lblMusteri.Location = new Point(20, 9);
            lblMusteri.Name = "lblMusteri";
            lblMusteri.AutoSize = true;
            lblMusteri.Tag = "soluk";
            lblMusteri.Text = "Müşteri";
            //
            // cmbMusteri
            //
            cmbMusteri.Location = new Point(20, 32);
            cmbMusteri.Name = "cmbMusteri";
            cmbMusteri.Size = new Size(490, 25);
            cmbMusteri.DropDownStyle = ComboBoxStyle.DropDown;
            cmbMusteri.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbMusteri.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbMusteri.TabIndex = 0;
            //
            // btnYeniMusteri
            //
            btnYeniMusteri.Location = new Point(520, 30);
            btnYeniMusteri.Name = "btnYeniMusteri";
            btnYeniMusteri.Size = new Size(140, 30);
            btnYeniMusteri.TabIndex = 1;
            btnYeniMusteri.Text = "+ Yeni müşteri";
            btnYeniMusteri.Click += btnYeniMusteri_Click;
            //
            // lblTur
            //
            lblTur.Location = new Point(20, 65);
            lblTur.Name = "lblTur";
            lblTur.AutoSize = true;
            lblTur.Tag = "soluk";
            lblTur.Text = "Tür";
            //
            // lblMarka
            //
            lblMarka.Location = new Point(190, 65);
            lblMarka.Name = "lblMarka";
            lblMarka.AutoSize = true;
            lblMarka.Tag = "soluk";
            lblMarka.Text = "Marka";
            //
            // lblModel
            //
            lblModel.Location = new Point(360, 65);
            lblModel.Name = "lblModel";
            lblModel.AutoSize = true;
            lblModel.Tag = "soluk";
            lblModel.Text = "Model";
            //
            // cmbTur
            //
            cmbTur.Location = new Point(20, 88);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(160, 25);
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.TabIndex = 2;
            cmbTur.SelectedIndexChanged += cmbTur_SelectedIndexChanged;
            //
            // cmbMarka
            //
            cmbMarka.Location = new Point(190, 88);
            cmbMarka.Name = "cmbMarka";
            cmbMarka.Size = new Size(160, 25);
            cmbMarka.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMarka.TabIndex = 3;
            cmbMarka.SelectedIndexChanged += cmbMarka_SelectedIndexChanged;
            //
            // cmbModel
            //
            cmbModel.Location = new Point(360, 88);
            cmbModel.Name = "cmbModel";
            cmbModel.Size = new Size(180, 25);
            cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModel.TabIndex = 4;
            cmbModel.SelectedIndexChanged += cmbModel_SelectedIndexChanged;
            //
            // btnYeniModel
            //
            btnYeniModel.Location = new Point(550, 86);
            btnYeniModel.Name = "btnYeniModel";
            btnYeniModel.Size = new Size(110, 30);
            btnYeniModel.TabIndex = 5;
            btnYeniModel.Text = "+ Yeni model";
            btnYeniModel.Click += btnYeniModel_Click;
            //
            // lblSeriNo
            //
            lblSeriNo.Location = new Point(20, 121);
            lblSeriNo.Name = "lblSeriNo";
            lblSeriNo.AutoSize = true;
            lblSeriNo.Tag = "soluk";
            lblSeriNo.Text = "Seri no";
            //
            // txtSeriNo
            //
            txtSeriNo.Location = new Point(20, 144);
            txtSeriNo.Name = "txtSeriNo";
            txtSeriNo.Size = new Size(320, 25);
            txtSeriNo.TabIndex = 6;
            txtSeriNo.Leave += txtSeriNo_Leave;
            //
            // pnlGaranti
            //
            pnlGaranti.Controls.Add(lblGaranti);
            pnlGaranti.Location = new Point(20, 178);
            pnlGaranti.Name = "pnlGaranti";
            pnlGaranti.Size = new Size(640, 36);
            pnlGaranti.Visible = false;
            pnlGaranti.Tag = "sabit";
            //
            // lblGaranti
            //
            lblGaranti.Location = new Point(0, 0);
            lblGaranti.Name = "lblGaranti";
            lblGaranti.Size = new Size(640, 36);
            lblGaranti.Dock = DockStyle.Fill;
            lblGaranti.Padding = new Padding(10, 0, 0, 0);
            lblGaranti.TextAlign = ContentAlignment.MiddleLeft;
            lblGaranti.Text = "Garantide";
            //
            // lblAriza
            //
            lblAriza.Location = new Point(20, 217);
            lblAriza.Name = "lblAriza";
            lblAriza.AutoSize = true;
            lblAriza.Tag = "soluk";
            lblAriza.Text = "Arıza";
            //
            // txtAriza
            //
            txtAriza.Location = new Point(20, 240);
            txtAriza.Name = "txtAriza";
            txtAriza.Size = new Size(640, 56);
            txtAriza.Multiline = true;
            txtAriza.ScrollBars = ScrollBars.Vertical;
            txtAriza.TabIndex = 7;
            //
            // lblAksesuar
            //
            lblAksesuar.Location = new Point(20, 301);
            lblAksesuar.Name = "lblAksesuar";
            lblAksesuar.AutoSize = true;
            lblAksesuar.Tag = "soluk";
            lblAksesuar.Text = "Aksesuarlar";
            //
            // chkSarj
            //
            chkSarj.Location = new Point(20, 326);
            chkSarj.Name = "chkSarj";
            chkSarj.AutoSize = true;
            chkSarj.TabIndex = 8;
            chkSarj.Text = "Şarj aleti";
            //
            // chkKilif
            //
            chkKilif.Location = new Point(130, 326);
            chkKilif.Name = "chkKilif";
            chkKilif.AutoSize = true;
            chkKilif.TabIndex = 9;
            chkKilif.Text = "Kılıf";
            //
            // chkKutu
            //
            chkKutu.Location = new Point(205, 326);
            chkKutu.Name = "chkKutu";
            chkKutu.AutoSize = true;
            chkKutu.TabIndex = 10;
            chkKutu.Text = "Kutu";
            //
            // chkKablo
            //
            chkKablo.Location = new Point(280, 326);
            chkKablo.Name = "chkKablo";
            chkKablo.AutoSize = true;
            chkKablo.TabIndex = 11;
            chkKablo.Text = "Kablo";
            //
            // txtAksesuar
            //
            txtAksesuar.Location = new Point(360, 324);
            txtAksesuar.Name = "txtAksesuar";
            txtAksesuar.Size = new Size(300, 25);
            txtAksesuar.PlaceholderText = "Diğer aksesuar (ör. kumanda, çanta)";
            txtAksesuar.TabIndex = 12;
            //
            // lblHasar
            //
            lblHasar.Location = new Point(20, 355);
            lblHasar.Name = "lblHasar";
            lblHasar.AutoSize = true;
            lblHasar.Tag = "soluk";
            lblHasar.Text = "Görünür hasar";
            //
            // txtHasar
            //
            txtHasar.Location = new Point(20, 378);
            txtHasar.Name = "txtHasar";
            txtHasar.Size = new Size(640, 25);
            txtHasar.TabIndex = 13;
            //
            // chkAciliyor
            //
            chkAciliyor.Location = new Point(20, 412);
            chkAciliyor.Name = "chkAciliyor";
            chkAciliyor.AutoSize = true;
            chkAciliyor.Checked = true;
            chkAciliyor.CheckState = CheckState.Checked;
            chkAciliyor.TabIndex = 14;
            chkAciliyor.Text = "Cihaz açılıyor";
            //
            // lblOnKontrol
            //
            lblOnKontrol.Location = new Point(20, 439);
            lblOnKontrol.Name = "lblOnKontrol";
            lblOnKontrol.AutoSize = true;
            lblOnKontrol.Tag = "soluk";
            lblOnKontrol.Text = "Ön kontrol notu (ilk tespit)";
            //
            // txtOnKontrol
            //
            txtOnKontrol.Location = new Point(20, 462);
            txtOnKontrol.Name = "txtOnKontrol";
            txtOnKontrol.Size = new Size(640, 60);
            txtOnKontrol.Multiline = true;
            txtOnKontrol.ScrollBars = ScrollBars.Vertical;
            txtOnKontrol.TabIndex = 15;
            //
            // lblModelResmi
            //
            lblModelResmi.Location = new Point(684, 9);
            lblModelResmi.Name = "lblModelResmi";
            lblModelResmi.AutoSize = true;
            lblModelResmi.Tag = "soluk";
            lblModelResmi.Text = "Model resmi";
            //
            // picModel
            //
            picModel.Location = new Point(684, 32);
            picModel.Name = "picModel";
            picModel.Size = new Size(336, 112);
            picModel.BorderStyle = BorderStyle.FixedSingle;
            picModel.TabStop = false;
            picModel.Tag = "yuzey";
            //
            // lblFotolar
            //
            lblFotolar.Location = new Point(684, 167);
            lblFotolar.Name = "lblFotolar";
            lblFotolar.AutoSize = true;
            lblFotolar.Tag = "soluk";
            lblFotolar.Text = "Fotoğraflar (tıkla: ekle, sağ tık: kaldır)";
            //
            // picFoto1
            //
            picFoto1.Location = new Point(684, 190);
            picFoto1.Name = "picFoto1";
            picFoto1.Size = new Size(78, 70);
            picFoto1.BorderStyle = BorderStyle.FixedSingle;
            picFoto1.TabStop = false;
            picFoto1.Cursor = Cursors.Hand;
            picFoto1.Tag = "yuzey";
            picFoto1.MouseClick += picFoto_MouseClick;
            //
            // picFoto2
            //
            picFoto2.Location = new Point(770, 190);
            picFoto2.Name = "picFoto2";
            picFoto2.Size = new Size(78, 70);
            picFoto2.BorderStyle = BorderStyle.FixedSingle;
            picFoto2.TabStop = false;
            picFoto2.Cursor = Cursors.Hand;
            picFoto2.Tag = "yuzey";
            picFoto2.MouseClick += picFoto_MouseClick;
            //
            // picFoto3
            //
            picFoto3.Location = new Point(856, 190);
            picFoto3.Name = "picFoto3";
            picFoto3.Size = new Size(78, 70);
            picFoto3.BorderStyle = BorderStyle.FixedSingle;
            picFoto3.TabStop = false;
            picFoto3.Cursor = Cursors.Hand;
            picFoto3.Tag = "yuzey";
            picFoto3.MouseClick += picFoto_MouseClick;
            //
            // picFoto4
            //
            picFoto4.Location = new Point(942, 190);
            picFoto4.Name = "picFoto4";
            picFoto4.Size = new Size(78, 70);
            picFoto4.BorderStyle = BorderStyle.FixedSingle;
            picFoto4.TabStop = false;
            picFoto4.Cursor = Cursors.Hand;
            picFoto4.Tag = "yuzey";
            picFoto4.MouseClick += picFoto_MouseClick;
            //
            // lblGelis
            //
            lblGelis.Location = new Point(684, 271);
            lblGelis.Name = "lblGelis";
            lblGelis.AutoSize = true;
            lblGelis.Tag = "soluk";
            lblGelis.Text = "Geliş şekli";
            //
            // rdoElden
            //
            rdoElden.Location = new Point(684, 296);
            rdoElden.Name = "rdoElden";
            rdoElden.AutoSize = true;
            rdoElden.Checked = true;
            rdoElden.TabStop = true;
            rdoElden.TabIndex = 16;
            rdoElden.Text = "Elden";
            //
            // rdoKargo
            //
            rdoKargo.Location = new Point(780, 296);
            rdoKargo.Name = "rdoKargo";
            rdoKargo.AutoSize = true;
            rdoKargo.TabIndex = 17;
            rdoKargo.Text = "Kargo";
            rdoKargo.CheckedChanged += rdoKargo_CheckedChanged;
            //
            // lblKargo
            //
            lblKargo.Location = new Point(684, 325);
            lblKargo.Name = "lblKargo";
            lblKargo.AutoSize = true;
            lblKargo.Tag = "soluk";
            lblKargo.Text = "Kargo takip no";
            //
            // txtKargo
            //
            txtKargo.Location = new Point(684, 348);
            txtKargo.Name = "txtKargo";
            txtKargo.Size = new Size(336, 25);
            txtKargo.Enabled = false;
            txtKargo.TabIndex = 18;
            //
            // lblTeknisyen
            //
            lblTeknisyen.Location = new Point(684, 383);
            lblTeknisyen.Name = "lblTeknisyen";
            lblTeknisyen.AutoSize = true;
            lblTeknisyen.Tag = "soluk";
            lblTeknisyen.Text = "Teknisyen";
            //
            // lstTeknisyen
            //
            lstTeknisyen.Location = new Point(684, 406);
            lstTeknisyen.Name = "lstTeknisyen";
            lstTeknisyen.Size = new Size(336, 116);
            lstTeknisyen.IntegralHeight = false;
            lstTeknisyen.ItemHeight = 17;
            lstTeknisyen.TabIndex = 19;
            //
            // lblDurum
            //
            lblDurum.Location = new Point(20, 549);
            lblDurum.Name = "lblDurum";
            lblDurum.AutoSize = true;
            lblDurum.Tag = "soluk";
            lblDurum.Text = "Yeni kayıt · kaydedilmedi";
            //
            // btnVazgec
            //
            btnVazgec.Location = new Point(604, 545);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 32);
            btnVazgec.TabIndex = 20;
            btnVazgec.Text = "Vazgeç";
            btnVazgec.Click += btnVazgec_Click;
            //
            // btnFis
            //
            btnFis.Location = new Point(714, 545);
            btnFis.Name = "btnFis";
            btnFis.Size = new Size(176, 32);
            btnFis.TabIndex = 21;
            btnFis.Text = "Kabul fişi yazdır";
            btnFis.Click += btnFis_Click;
            //
            // btnKaydet
            //
            btnKaydet.Location = new Point(900, 545);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(120, 32);
            btnKaydet.TabIndex = 22;
            btnKaydet.Tag = "vurgu";
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // YeniKayit
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Size = new Size(1040, 700);
            Controls.Add(lblMusteri);
            Controls.Add(cmbMusteri);
            Controls.Add(btnYeniMusteri);
            Controls.Add(lblTur);
            Controls.Add(lblMarka);
            Controls.Add(lblModel);
            Controls.Add(cmbTur);
            Controls.Add(cmbMarka);
            Controls.Add(cmbModel);
            Controls.Add(btnYeniModel);
            Controls.Add(lblSeriNo);
            Controls.Add(txtSeriNo);
            Controls.Add(pnlGaranti);
            Controls.Add(lblAriza);
            Controls.Add(txtAriza);
            Controls.Add(lblAksesuar);
            Controls.Add(chkSarj);
            Controls.Add(chkKilif);
            Controls.Add(chkKutu);
            Controls.Add(chkKablo);
            Controls.Add(txtAksesuar);
            Controls.Add(lblHasar);
            Controls.Add(txtHasar);
            Controls.Add(chkAciliyor);
            Controls.Add(lblOnKontrol);
            Controls.Add(txtOnKontrol);
            Controls.Add(lblModelResmi);
            Controls.Add(picModel);
            Controls.Add(lblFotolar);
            Controls.Add(picFoto1);
            Controls.Add(picFoto2);
            Controls.Add(picFoto3);
            Controls.Add(picFoto4);
            Controls.Add(lblGelis);
            Controls.Add(rdoElden);
            Controls.Add(rdoKargo);
            Controls.Add(lblKargo);
            Controls.Add(txtKargo);
            Controls.Add(lblTeknisyen);
            Controls.Add(lstTeknisyen);
            Controls.Add(lblDurum);
            Controls.Add(btnVazgec);
            Controls.Add(btnFis);
            Controls.Add(btnKaydet);
            Font = new Font("Segoe UI", 10F);
            Name = "YeniKayit";
            AutoScroll = true;
            Load += YeniKayit_Load;
            pnlGaranti.ResumeLayout(false);
            pnlGaranti.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMusteri;
        private ComboBox cmbMusteri;
        private Button btnYeniMusteri;
        private Label lblTur;
        private Label lblMarka;
        private Label lblModel;
        private ComboBox cmbTur;
        private ComboBox cmbMarka;
        private ComboBox cmbModel;
        private Button btnYeniModel;
        private Label lblSeriNo;
        private TextBox txtSeriNo;
        private Panel pnlGaranti;
        private Label lblGaranti;
        private Label lblAriza;
        private TextBox txtAriza;
        private Label lblAksesuar;
        private CheckBox chkSarj;
        private CheckBox chkKilif;
        private CheckBox chkKutu;
        private CheckBox chkKablo;
        private TextBox txtAksesuar;
        private Label lblHasar;
        private TextBox txtHasar;
        private CheckBox chkAciliyor;
        private Label lblOnKontrol;
        private TextBox txtOnKontrol;
        private Label lblModelResmi;
        private PictureBox picModel;
        private Label lblFotolar;
        private PictureBox picFoto1;
        private PictureBox picFoto2;
        private PictureBox picFoto3;
        private PictureBox picFoto4;
        private Label lblGelis;
        private RadioButton rdoElden;
        private RadioButton rdoKargo;
        private Label lblKargo;
        private TextBox txtKargo;
        private Label lblTeknisyen;
        private ListBox lstTeknisyen;
        private Label lblDurum;
        private Button btnVazgec;
        private Button btnFis;
        private Button btnKaydet;
    }
}
