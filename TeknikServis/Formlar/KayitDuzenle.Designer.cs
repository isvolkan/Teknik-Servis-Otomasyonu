namespace TeknikServis.Formlar
{
    partial class KayitDuzenle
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
            lblMusteri = new Label();
            cmbMusteri = new ComboBox();
            lblTur = new Label();
            cmbTur = new ComboBox();
            lblMarka = new Label();
            cmbMarka = new ComboBox();
            lblModel = new Label();
            cmbModel = new ComboBox();
            lblSeri = new Label();
            txtSeri = new TextBox();
            lblKilit = new Label();
            lblGelis = new Label();
            rdoElden = new RadioButton();
            rdoKargo = new RadioButton();
            lblFirma = new Label();
            cmbFirma = new ComboBox();
            lblTakip = new Label();
            txtTakip = new TextBox();
            lblAriza = new Label();
            txtAriza = new TextBox();
            lblAksesuar = new Label();
            txtAksesuar = new TextBox();
            lblHasar = new Label();
            txtHasar = new TextBox();
            lblNot = new Label();
            txtNot = new TextBox();
            chkAciliyor = new CheckBox();
            lblHata = new Label();
            btnVazgec = new Button();
            btnKaydet = new Button();
            SuspendLayout();
            //
            // pnlSerit
            //
            pnlSerit.Name = "pnlSerit";
            pnlSerit.Dock = DockStyle.Top;
            pnlSerit.Size = new Size(780, 4);
            pnlSerit.Tag = "serit";
            //
            // lblBilgi
            //
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Location = new Point(24, 16);
            lblBilgi.Size = new Size(732, 22);
            lblBilgi.Text = "";
            //
            // lblMusteri
            //
            lblMusteri.Name = "lblMusteri";
            lblMusteri.AutoSize = true;
            lblMusteri.Location = new Point(24, 48);
            lblMusteri.Tag = "soluk";
            lblMusteri.Text = "Müşteri";
            //
            // cmbMusteri
            //
            cmbMusteri.Name = "cmbMusteri";
            cmbMusteri.Location = new Point(24, 70);
            cmbMusteri.Size = new Size(340, 25);
            cmbMusteri.TabIndex = 0;
            cmbMusteri.DropDownStyle = ComboBoxStyle.DropDownList;
            //
            // lblTur
            //
            lblTur.Name = "lblTur";
            lblTur.AutoSize = true;
            lblTur.Location = new Point(24, 104);
            lblTur.Tag = "soluk";
            lblTur.Text = "Cihaz türü";
            //
            // cmbTur
            //
            cmbTur.Name = "cmbTur";
            cmbTur.Location = new Point(24, 126);
            cmbTur.Size = new Size(165, 25);
            cmbTur.TabIndex = 1;
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.SelectedIndexChanged += cmbTur_SelectedIndexChanged;
            //
            // lblMarka
            //
            lblMarka.Name = "lblMarka";
            lblMarka.AutoSize = true;
            lblMarka.Location = new Point(199, 104);
            lblMarka.Tag = "soluk";
            lblMarka.Text = "Marka";
            //
            // cmbMarka
            //
            cmbMarka.Name = "cmbMarka";
            cmbMarka.Location = new Point(199, 126);
            cmbMarka.Size = new Size(165, 25);
            cmbMarka.TabIndex = 2;
            cmbMarka.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMarka.SelectedIndexChanged += cmbMarka_SelectedIndexChanged;
            //
            // lblModel
            //
            lblModel.Name = "lblModel";
            lblModel.AutoSize = true;
            lblModel.Location = new Point(24, 160);
            lblModel.Tag = "soluk";
            lblModel.Text = "Model";
            //
            // cmbModel
            //
            cmbModel.Name = "cmbModel";
            cmbModel.Location = new Point(24, 182);
            cmbModel.Size = new Size(340, 25);
            cmbModel.TabIndex = 3;
            cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
            //
            // lblSeri
            //
            lblSeri.Name = "lblSeri";
            lblSeri.AutoSize = true;
            lblSeri.Location = new Point(24, 216);
            lblSeri.Tag = "soluk";
            lblSeri.Text = "Seri no";
            //
            // txtSeri
            //
            txtSeri.Name = "txtSeri";
            txtSeri.Location = new Point(24, 238);
            txtSeri.Size = new Size(340, 25);
            txtSeri.TabIndex = 4;
            txtSeri.MaxLength = 60;
            //
            // lblKilit
            //
            lblKilit.Name = "lblKilit";
            lblKilit.Location = new Point(24, 268);
            lblKilit.Size = new Size(340, 40);
            lblKilit.Tag = "soluk";
            lblKilit.Text = "";
            //
            // lblGelis
            //
            lblGelis.Name = "lblGelis";
            lblGelis.AutoSize = true;
            lblGelis.Location = new Point(24, 312);
            lblGelis.Tag = "soluk";
            lblGelis.Text = "Geliş şekli";
            //
            // rdoElden
            //
            rdoElden.Name = "rdoElden";
            rdoElden.Location = new Point(24, 334);
            rdoElden.Size = new Size(90, 24);
            rdoElden.TabIndex = 9;
            rdoElden.Text = "Elden";
            rdoElden.CheckedChanged += rdoGelis_CheckedChanged;
            //
            // rdoKargo
            //
            rdoKargo.Name = "rdoKargo";
            rdoKargo.Location = new Point(124, 334);
            rdoKargo.Size = new Size(90, 24);
            rdoKargo.TabIndex = 10;
            rdoKargo.Text = "Kargo";
            rdoKargo.CheckedChanged += rdoGelis_CheckedChanged;
            //
            // lblFirma
            //
            lblFirma.Name = "lblFirma";
            lblFirma.AutoSize = true;
            lblFirma.Location = new Point(24, 364);
            lblFirma.Tag = "soluk";
            lblFirma.Text = "Kargo firması";
            //
            // cmbFirma
            //
            cmbFirma.Name = "cmbFirma";
            cmbFirma.Location = new Point(24, 386);
            cmbFirma.Size = new Size(165, 25);
            cmbFirma.TabIndex = 11;
            cmbFirma.DropDownStyle = ComboBoxStyle.DropDownList;
            //
            // lblTakip
            //
            lblTakip.Name = "lblTakip";
            lblTakip.AutoSize = true;
            lblTakip.Location = new Point(199, 364);
            lblTakip.Tag = "soluk";
            lblTakip.Text = "Takip no (isteğe bağlı)";
            //
            // txtTakip
            //
            txtTakip.Name = "txtTakip";
            txtTakip.Location = new Point(199, 386);
            txtTakip.Size = new Size(165, 25);
            txtTakip.TabIndex = 12;
            txtTakip.MaxLength = 20;
            //
            // lblAriza
            //
            lblAriza.Name = "lblAriza";
            lblAriza.AutoSize = true;
            lblAriza.Location = new Point(392, 48);
            lblAriza.Tag = "soluk";
            lblAriza.Text = "Arıza";
            //
            // txtAriza
            //
            txtAriza.Name = "txtAriza";
            txtAriza.Location = new Point(392, 70);
            txtAriza.Size = new Size(364, 80);
            txtAriza.TabIndex = 5;
            txtAriza.Multiline = true;
            txtAriza.MaxLength = 500;
            txtAriza.ScrollBars = ScrollBars.Vertical;
            //
            // lblAksesuar
            //
            lblAksesuar.Name = "lblAksesuar";
            lblAksesuar.AutoSize = true;
            lblAksesuar.Location = new Point(392, 160);
            lblAksesuar.Tag = "soluk";
            lblAksesuar.Text = "Aksesuarlar";
            //
            // txtAksesuar
            //
            txtAksesuar.Name = "txtAksesuar";
            txtAksesuar.Location = new Point(392, 182);
            txtAksesuar.Size = new Size(364, 25);
            txtAksesuar.TabIndex = 6;
            txtAksesuar.MaxLength = 200;
            //
            // lblHasar
            //
            lblHasar.Name = "lblHasar";
            lblHasar.AutoSize = true;
            lblHasar.Location = new Point(392, 216);
            lblHasar.Tag = "soluk";
            lblHasar.Text = "Görünür hasar";
            //
            // txtHasar
            //
            txtHasar.Name = "txtHasar";
            txtHasar.Location = new Point(392, 238);
            txtHasar.Size = new Size(364, 25);
            txtHasar.TabIndex = 7;
            txtHasar.MaxLength = 200;
            //
            // lblNot
            //
            lblNot.Name = "lblNot";
            lblNot.AutoSize = true;
            lblNot.Location = new Point(392, 272);
            lblNot.Tag = "soluk";
            lblNot.Text = "Ön kontrol notu";
            //
            // txtNot
            //
            txtNot.Name = "txtNot";
            txtNot.Location = new Point(392, 294);
            txtNot.Size = new Size(364, 90);
            txtNot.TabIndex = 8;
            txtNot.Multiline = true;
            txtNot.MaxLength = 500;
            txtNot.ScrollBars = ScrollBars.Vertical;
            //
            // chkAciliyor
            //
            chkAciliyor.Name = "chkAciliyor";
            chkAciliyor.Location = new Point(392, 392);
            chkAciliyor.Size = new Size(200, 24);
            chkAciliyor.TabIndex = 13;
            chkAciliyor.Text = "Cihaz açılıyor";
            //
            // lblHata
            //
            lblHata.Name = "lblHata";
            lblHata.Location = new Point(24, 424);
            lblHata.Size = new Size(732, 22);
            lblHata.Tag = "hata";
            lblHata.Text = "";
            //
            // btnVazgec
            //
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Location = new Point(526, 454);
            btnVazgec.Size = new Size(110, 32);
            btnVazgec.TabIndex = 15;
            btnVazgec.Text = "Vazgeç";
            btnVazgec.DialogResult = DialogResult.Cancel;
            //
            // btnKaydet
            //
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Location = new Point(646, 454);
            btnKaydet.Size = new Size(110, 32);
            btnKaydet.TabIndex = 14;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            btnKaydet.Tag = "vurgu";
            //
            // KayitDuzenle
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnVazgec;
            ClientSize = new Size(780, 500);
            Controls.Add(pnlSerit);
            Controls.Add(lblBilgi);
            Controls.Add(lblMusteri);
            Controls.Add(cmbMusteri);
            Controls.Add(lblTur);
            Controls.Add(cmbTur);
            Controls.Add(lblMarka);
            Controls.Add(cmbMarka);
            Controls.Add(lblModel);
            Controls.Add(cmbModel);
            Controls.Add(lblSeri);
            Controls.Add(txtSeri);
            Controls.Add(lblKilit);
            Controls.Add(lblGelis);
            Controls.Add(rdoElden);
            Controls.Add(rdoKargo);
            Controls.Add(lblFirma);
            Controls.Add(cmbFirma);
            Controls.Add(lblTakip);
            Controls.Add(txtTakip);
            Controls.Add(lblAriza);
            Controls.Add(txtAriza);
            Controls.Add(lblAksesuar);
            Controls.Add(txtAksesuar);
            Controls.Add(lblHasar);
            Controls.Add(txtHasar);
            Controls.Add(lblNot);
            Controls.Add(txtNot);
            Controls.Add(chkAciliyor);
            Controls.Add(lblHata);
            Controls.Add(btnVazgec);
            Controls.Add(btnKaydet);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "KayitDuzenle";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kaydı düzenle";
            Load += KayitDuzenle_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSerit;
        private Label lblBilgi;
        private Label lblMusteri;
        private ComboBox cmbMusteri;
        private Label lblTur;
        private ComboBox cmbTur;
        private Label lblMarka;
        private ComboBox cmbMarka;
        private Label lblModel;
        private ComboBox cmbModel;
        private Label lblSeri;
        private TextBox txtSeri;
        private Label lblKilit;
        private Label lblGelis;
        private RadioButton rdoElden;
        private RadioButton rdoKargo;
        private Label lblFirma;
        private ComboBox cmbFirma;
        private Label lblTakip;
        private TextBox txtTakip;
        private Label lblAriza;
        private TextBox txtAriza;
        private Label lblAksesuar;
        private TextBox txtAksesuar;
        private Label lblHasar;
        private TextBox txtHasar;
        private Label lblNot;
        private TextBox txtNot;
        private CheckBox chkAciliyor;
        private Label lblHata;
        private Button btnVazgec;
        private Button btnKaydet;
    }
}
