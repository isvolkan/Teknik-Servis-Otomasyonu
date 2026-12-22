namespace TeknikServis.Formlar
{
    partial class TeklifHazirla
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
            pnlKarar = new Panel();
            lblOnceki = new Label();
            rdoKapsamda = new RadioButton();
            rdoHata = new RadioButton();
            rdoFarkli = new RadioButton();
            lblSebep = new Label();
            cmbSebep = new ComboBox();
            lblKararNot = new Label();
            txtKararNot = new TextBox();
            lblKanit = new Label();
            btnKanitEkle = new Button();
            picKanit1 = new PictureBox();
            picKanit2 = new PictureBox();
            picKanit3 = new PictureBox();
            picKanit4 = new PictureBox();
            lblBaslik = new Label();
            lblCihaz = new Label();
            lblSutunSecenek = new Label();
            lblSutunAciklama = new Label();
            lblSutunHizmet = new Label();
            lblSutunParca = new Label();
            lblSutunTutar = new Label();
            chkA = new CheckBox();
            txtAciklamaA = new TextBox();
            cmbHizmetA = new ComboBox();
            cmbParcaA = new ComboBox();
            nudTutarA = new TeknikServis.Siniflar.SayiKutusu();
            chkB = new CheckBox();
            txtAciklamaB = new TextBox();
            cmbHizmetB = new ComboBox();
            cmbParcaB = new ComboBox();
            nudTutarB = new TeknikServis.Siniflar.SayiKutusu();
            chkC = new CheckBox();
            txtAciklamaC = new TextBox();
            cmbHizmetC = new ComboBox();
            cmbParcaC = new ComboBox();
            nudTutarC = new TeknikServis.Siniflar.SayiKutusu();
            lblGaranti = new Label();
            btnKaydet = new Button();
            btnIptal = new Button();
            ((System.ComponentModel.ISupportInitialize)nudTutarA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTutarB).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTutarC).BeginInit();
            pnlKarar.SuspendLayout();
            SuspendLayout();
            //
            // pnlSerit
            //
            pnlSerit.Dock = DockStyle.Top;
            pnlSerit.Name = "pnlSerit";
            pnlSerit.Size = new Size(940, 4);
            pnlSerit.Tag = "serit";
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblBaslik.Location = new Point(28, 20);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "Teklif hazırla (tamir seçenekleri)";
            //
            // lblCihaz
            //
            lblCihaz.AutoSize = true;
            lblCihaz.Location = new Point(30, 54);
            lblCihaz.Name = "lblCihaz";
            lblCihaz.Tag = "soluk";
            lblCihaz.Text = "SRV-2026-0000 · Cihaz";
            //
            // lblSutunSecenek
            //
            lblSutunSecenek.AutoSize = true;
            lblSutunSecenek.Location = new Point(28, 296);
            lblSutunSecenek.Name = "lblSutunSecenek";
            lblSutunSecenek.Tag = "soluk";
            lblSutunSecenek.Text = "Seçenek";
            //
            // lblSutunAciklama
            //
            lblSutunAciklama.AutoSize = true;
            lblSutunAciklama.Location = new Point(110, 296);
            lblSutunAciklama.Name = "lblSutunAciklama";
            lblSutunAciklama.Tag = "soluk";
            lblSutunAciklama.Text = "Açıklama";
            //
            // lblSutunHizmet
            //
            lblSutunHizmet.AutoSize = true;
            lblSutunHizmet.Location = new Point(380, 296);
            lblSutunHizmet.Name = "lblSutunHizmet";
            lblSutunHizmet.Tag = "soluk";
            lblSutunHizmet.Text = "İşçilik (Hizmetler)";
            //
            // lblSutunParca
            //
            lblSutunParca.AutoSize = true;
            lblSutunParca.Location = new Point(590, 296);
            lblSutunParca.Name = "lblSutunParca";
            lblSutunParca.Tag = "soluk";
            lblSutunParca.Text = "Parça";
            //
            // lblSutunTutar
            //
            lblSutunTutar.AutoSize = true;
            lblSutunTutar.Location = new Point(800, 296);
            lblSutunTutar.Name = "lblSutunTutar";
            lblSutunTutar.Tag = "soluk";
            lblSutunTutar.Text = "Tutar (₺)";
            //
            // chkA
            //
            chkA.AutoSize = true;
            chkA.Checked = true;
            chkA.CheckState = CheckState.Checked;
            chkA.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            chkA.Location = new Point(30, 322);
            chkA.Name = "chkA";
            chkA.TabIndex = 0;
            chkA.Text = "A";
            //
            // txtAciklamaA
            //
            txtAciklamaA.Location = new Point(110, 320);
            txtAciklamaA.Name = "txtAciklamaA";
            txtAciklamaA.Size = new Size(260, 25);
            txtAciklamaA.TabIndex = 1;
            //
            // cmbHizmetA
            //
            cmbHizmetA.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHizmetA.DropDownWidth = 300;
            cmbHizmetA.Location = new Point(380, 320);
            cmbHizmetA.Name = "cmbHizmetA";
            cmbHizmetA.Size = new Size(200, 25);
            cmbHizmetA.TabIndex = 2;
            //
            // cmbParcaA
            //
            cmbParcaA.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbParcaA.DropDownWidth = 300;
            cmbParcaA.Location = new Point(590, 320);
            cmbParcaA.Name = "cmbParcaA";
            cmbParcaA.Size = new Size(200, 25);
            cmbParcaA.TabIndex = 3;
            //
            // nudTutarA
            //
            nudTutarA.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            nudTutarA.Location = new Point(800, 320);
            nudTutarA.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudTutarA.Name = "nudTutarA";
            nudTutarA.Size = new Size(110, 25);
            nudTutarA.TabIndex = 4;
            nudTutarA.ThousandsSeparator = true;
            //
            // chkB
            //
            chkB.AutoSize = true;
            chkB.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            chkB.Location = new Point(30, 364);
            chkB.Name = "chkB";
            chkB.TabIndex = 5;
            chkB.Text = "B";
            //
            // txtAciklamaB
            //
            txtAciklamaB.Location = new Point(110, 362);
            txtAciklamaB.Name = "txtAciklamaB";
            txtAciklamaB.Size = new Size(260, 25);
            txtAciklamaB.TabIndex = 6;
            //
            // cmbHizmetB
            //
            cmbHizmetB.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHizmetB.DropDownWidth = 300;
            cmbHizmetB.Location = new Point(380, 362);
            cmbHizmetB.Name = "cmbHizmetB";
            cmbHizmetB.Size = new Size(200, 25);
            cmbHizmetB.TabIndex = 7;
            //
            // cmbParcaB
            //
            cmbParcaB.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbParcaB.DropDownWidth = 300;
            cmbParcaB.Location = new Point(590, 362);
            cmbParcaB.Name = "cmbParcaB";
            cmbParcaB.Size = new Size(200, 25);
            cmbParcaB.TabIndex = 8;
            //
            // nudTutarB
            //
            nudTutarB.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            nudTutarB.Location = new Point(800, 362);
            nudTutarB.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudTutarB.Name = "nudTutarB";
            nudTutarB.Size = new Size(110, 25);
            nudTutarB.TabIndex = 9;
            nudTutarB.ThousandsSeparator = true;
            //
            // chkC
            //
            chkC.AutoSize = true;
            chkC.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            chkC.Location = new Point(30, 406);
            chkC.Name = "chkC";
            chkC.TabIndex = 10;
            chkC.Text = "C";
            //
            // txtAciklamaC
            //
            txtAciklamaC.Location = new Point(110, 404);
            txtAciklamaC.Name = "txtAciklamaC";
            txtAciklamaC.Size = new Size(260, 25);
            txtAciklamaC.TabIndex = 11;
            //
            // cmbHizmetC
            //
            cmbHizmetC.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHizmetC.DropDownWidth = 300;
            cmbHizmetC.Location = new Point(380, 404);
            cmbHizmetC.Name = "cmbHizmetC";
            cmbHizmetC.Size = new Size(200, 25);
            cmbHizmetC.TabIndex = 12;
            //
            // cmbParcaC
            //
            cmbParcaC.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbParcaC.DropDownWidth = 300;
            cmbParcaC.Location = new Point(590, 404);
            cmbParcaC.Name = "cmbParcaC";
            cmbParcaC.Size = new Size(200, 25);
            cmbParcaC.TabIndex = 13;
            //
            // nudTutarC
            //
            nudTutarC.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            nudTutarC.Location = new Point(800, 404);
            nudTutarC.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudTutarC.Name = "nudTutarC";
            nudTutarC.Size = new Size(110, 25);
            nudTutarC.TabIndex = 14;
            nudTutarC.ThousandsSeparator = true;
            //
            // lblGaranti
            //
            lblGaranti.AutoSize = true;
            lblGaranti.Location = new Point(30, 448);
            lblGaranti.Name = "lblGaranti";
            lblGaranti.Tag = "soluk";
            lblGaranti.Text = "Tutar, seçilen işçilik ve parçanın fiyatından önerilir.";
            //
            // btnKaydet
            //
            btnKaydet.Location = new Point(650, 490);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(150, 36);
            btnKaydet.TabIndex = 15;
            btnKaydet.Tag = "vurgu";
            btnKaydet.Text = "Teklifi gönder";
            btnKaydet.Click += btnKaydet_Click;
            //
            // btnIptal
            //
            btnIptal.DialogResult = DialogResult.Cancel;
            btnIptal.Location = new Point(810, 490);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(100, 36);
            btnIptal.TabIndex = 16;
            btnIptal.Text = "Vazgeç";
            //
            // pnlKarar
            //
            pnlKarar.Controls.Add(lblOnceki);
            pnlKarar.Controls.Add(rdoKapsamda);
            pnlKarar.Controls.Add(rdoHata);
            pnlKarar.Controls.Add(rdoFarkli);
            pnlKarar.Controls.Add(lblSebep);
            pnlKarar.Controls.Add(cmbSebep);
            pnlKarar.Controls.Add(lblKararNot);
            pnlKarar.Controls.Add(txtKararNot);
            pnlKarar.Controls.Add(lblKanit);
            pnlKarar.Controls.Add(picKanit1);
            pnlKarar.Controls.Add(picKanit2);
            pnlKarar.Controls.Add(picKanit3);
            pnlKarar.Controls.Add(picKanit4);
            pnlKarar.Controls.Add(btnKanitEkle);
            pnlKarar.Location = new Point(0, 84);
            pnlKarar.Name = "pnlKarar";
            pnlKarar.Size = new Size(940, 196);
            pnlKarar.TabIndex = 0;
            //
            // lblOnceki
            //
            lblOnceki.AutoEllipsis = true;
            lblOnceki.Location = new Point(28, 0);
            lblOnceki.Name = "lblOnceki";
            lblOnceki.Size = new Size(884, 42);
            lblOnceki.Text = "Önceki işlem: …";
            //
            // rdoKapsamda
            //
            rdoKapsamda.AutoSize = true;
            rdoKapsamda.Location = new Point(30, 48);
            rdoKapsamda.Name = "rdoKapsamda";
            rdoKapsamda.TabIndex = 0;
            rdoKapsamda.Text = "Kapsamında (ücretsiz)";
            rdoKapsamda.CheckedChanged += rdoKarar_CheckedChanged;
            //
            // rdoHata
            //
            rdoHata.AutoSize = true;
            rdoHata.Location = new Point(250, 48);
            rdoHata.Name = "rdoHata";
            rdoHata.TabIndex = 1;
            rdoHata.Text = "Garanti dışı: kullanıcı hatası";
            rdoHata.CheckedChanged += rdoKarar_CheckedChanged;
            //
            // rdoFarkli
            //
            rdoFarkli.AutoSize = true;
            rdoFarkli.Location = new Point(520, 48);
            rdoFarkli.Name = "rdoFarkli";
            rdoFarkli.TabIndex = 2;
            rdoFarkli.Text = "Garanti dışı: farklı arıza";
            rdoFarkli.CheckedChanged += rdoKarar_CheckedChanged;
            //
            // lblSebep
            //
            lblSebep.AutoSize = true;
            lblSebep.Location = new Point(28, 80);
            lblSebep.Name = "lblSebep";
            lblSebep.Tag = "soluk";
            lblSebep.Text = "Sebep";
            //
            // cmbSebep
            //
            cmbSebep.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSebep.Location = new Point(30, 102);
            cmbSebep.Name = "cmbSebep";
            cmbSebep.Size = new Size(220, 25);
            cmbSebep.TabIndex = 3;
            //
            // lblKararNot
            //
            lblKararNot.AutoSize = true;
            lblKararNot.Location = new Point(268, 80);
            lblKararNot.Name = "lblKararNot";
            lblKararNot.Tag = "soluk";
            lblKararNot.Text = "Açıklama / gerekçe (müşteri görmez)";
            //
            // txtKararNot
            //
            txtKararNot.Location = new Point(270, 102);
            txtKararNot.MaxLength = 300;
            txtKararNot.Name = "txtKararNot";
            txtKararNot.Size = new Size(640, 25);
            txtKararNot.TabIndex = 4;
            //
            // lblKanit
            //
            lblKanit.AutoSize = true;
            lblKanit.Location = new Point(28, 151);
            lblKanit.Name = "lblKanit";
            lblKanit.Tag = "soluk";
            lblKanit.Text = "Teknisyen fotoğrafı";
            //
            // picKanit1
            //
            picKanit1.BorderStyle = BorderStyle.FixedSingle;
            picKanit1.Location = new Point(180, 136);
            picKanit1.Name = "picKanit1";
            picKanit1.Size = new Size(64, 50);
            picKanit1.SizeMode = PictureBoxSizeMode.Zoom;
            picKanit1.TabStop = false;
            picKanit1.Tag = "yuzey";
            //
            // picKanit2
            //
            picKanit2.BorderStyle = BorderStyle.FixedSingle;
            picKanit2.Location = new Point(252, 136);
            picKanit2.Name = "picKanit2";
            picKanit2.Size = new Size(64, 50);
            picKanit2.SizeMode = PictureBoxSizeMode.Zoom;
            picKanit2.TabStop = false;
            picKanit2.Tag = "yuzey";
            //
            // picKanit3
            //
            picKanit3.BorderStyle = BorderStyle.FixedSingle;
            picKanit3.Location = new Point(324, 136);
            picKanit3.Name = "picKanit3";
            picKanit3.Size = new Size(64, 50);
            picKanit3.SizeMode = PictureBoxSizeMode.Zoom;
            picKanit3.TabStop = false;
            picKanit3.Tag = "yuzey";
            //
            // picKanit4
            //
            picKanit4.BorderStyle = BorderStyle.FixedSingle;
            picKanit4.Location = new Point(396, 136);
            picKanit4.Name = "picKanit4";
            picKanit4.Size = new Size(64, 50);
            picKanit4.SizeMode = PictureBoxSizeMode.Zoom;
            picKanit4.TabStop = false;
            picKanit4.Tag = "yuzey";
            //
            // btnKanitEkle
            //
            btnKanitEkle.Location = new Point(478, 144);
            btnKanitEkle.Name = "btnKanitEkle";
            btnKanitEkle.Size = new Size(140, 34);
            btnKanitEkle.TabIndex = 5;
            btnKanitEkle.Text = "Fotoğraf ekle…";
            btnKanitEkle.Click += btnKanitEkle_Click;
            //
            // TeklifHazirla
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new Size(940, 546);
            Controls.Add(pnlKarar);
            Controls.Add(btnIptal);
            Controls.Add(btnKaydet);
            Controls.Add(lblGaranti);
            Controls.Add(nudTutarC);
            Controls.Add(cmbParcaC);
            Controls.Add(cmbHizmetC);
            Controls.Add(txtAciklamaC);
            Controls.Add(chkC);
            Controls.Add(nudTutarB);
            Controls.Add(cmbParcaB);
            Controls.Add(cmbHizmetB);
            Controls.Add(txtAciklamaB);
            Controls.Add(chkB);
            Controls.Add(nudTutarA);
            Controls.Add(cmbParcaA);
            Controls.Add(cmbHizmetA);
            Controls.Add(txtAciklamaA);
            Controls.Add(chkA);
            Controls.Add(lblSutunTutar);
            Controls.Add(lblSutunParca);
            Controls.Add(lblSutunHizmet);
            Controls.Add(lblSutunAciklama);
            Controls.Add(lblSutunSecenek);
            Controls.Add(lblCihaz);
            Controls.Add(lblBaslik);
            Controls.Add(pnlSerit);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TeklifHazirla";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Teklif hazırla";
            ((System.ComponentModel.ISupportInitialize)nudTutarA).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTutarB).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTutarC).EndInit();
            pnlKarar.ResumeLayout(false);
            pnlKarar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSerit;
        private Panel pnlKarar;
        private Label lblOnceki;
        private RadioButton rdoKapsamda;
        private RadioButton rdoHata;
        private RadioButton rdoFarkli;
        private Label lblSebep;
        private ComboBox cmbSebep;
        private Label lblKararNot;
        private TextBox txtKararNot;
        private Label lblKanit;
        private Button btnKanitEkle;
        private PictureBox picKanit1;
        private PictureBox picKanit2;
        private PictureBox picKanit3;
        private PictureBox picKanit4;
        private Label lblBaslik;
        private Label lblCihaz;
        private Label lblSutunSecenek;
        private Label lblSutunAciklama;
        private Label lblSutunHizmet;
        private Label lblSutunParca;
        private Label lblSutunTutar;
        private CheckBox chkA;
        private TextBox txtAciklamaA;
        private ComboBox cmbHizmetA;
        private ComboBox cmbParcaA;
        private TeknikServis.Siniflar.SayiKutusu nudTutarA;
        private CheckBox chkB;
        private TextBox txtAciklamaB;
        private ComboBox cmbHizmetB;
        private ComboBox cmbParcaB;
        private TeknikServis.Siniflar.SayiKutusu nudTutarB;
        private CheckBox chkC;
        private TextBox txtAciklamaC;
        private ComboBox cmbHizmetC;
        private ComboBox cmbParcaC;
        private TeknikServis.Siniflar.SayiKutusu nudTutarC;
        private Label lblGaranti;
        private Button btnKaydet;
        private Button btnIptal;
    }
}
