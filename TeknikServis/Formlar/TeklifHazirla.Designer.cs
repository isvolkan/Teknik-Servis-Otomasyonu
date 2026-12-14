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
            nudTutarA = new NumericUpDown();
            chkB = new CheckBox();
            txtAciklamaB = new TextBox();
            cmbHizmetB = new ComboBox();
            cmbParcaB = new ComboBox();
            nudTutarB = new NumericUpDown();
            chkC = new CheckBox();
            txtAciklamaC = new TextBox();
            cmbHizmetC = new ComboBox();
            cmbParcaC = new ComboBox();
            nudTutarC = new NumericUpDown();
            lblGaranti = new Label();
            btnKaydet = new Button();
            btnIptal = new Button();
            ((System.ComponentModel.ISupportInitialize)nudTutarA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTutarB).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTutarC).BeginInit();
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
            lblSutunSecenek.Location = new Point(28, 96);
            lblSutunSecenek.Name = "lblSutunSecenek";
            lblSutunSecenek.Tag = "soluk";
            lblSutunSecenek.Text = "Seçenek";
            //
            // lblSutunAciklama
            //
            lblSutunAciklama.AutoSize = true;
            lblSutunAciklama.Location = new Point(110, 96);
            lblSutunAciklama.Name = "lblSutunAciklama";
            lblSutunAciklama.Tag = "soluk";
            lblSutunAciklama.Text = "Açıklama";
            //
            // lblSutunHizmet
            //
            lblSutunHizmet.AutoSize = true;
            lblSutunHizmet.Location = new Point(380, 96);
            lblSutunHizmet.Name = "lblSutunHizmet";
            lblSutunHizmet.Tag = "soluk";
            lblSutunHizmet.Text = "İşçilik (Hizmetler)";
            //
            // lblSutunParca
            //
            lblSutunParca.AutoSize = true;
            lblSutunParca.Location = new Point(590, 96);
            lblSutunParca.Name = "lblSutunParca";
            lblSutunParca.Tag = "soluk";
            lblSutunParca.Text = "Parça";
            //
            // lblSutunTutar
            //
            lblSutunTutar.AutoSize = true;
            lblSutunTutar.Location = new Point(800, 96);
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
            chkA.Location = new Point(30, 122);
            chkA.Name = "chkA";
            chkA.TabIndex = 0;
            chkA.Text = "A";
            //
            // txtAciklamaA
            //
            txtAciklamaA.Location = new Point(110, 120);
            txtAciklamaA.Name = "txtAciklamaA";
            txtAciklamaA.Size = new Size(260, 25);
            txtAciklamaA.TabIndex = 1;
            //
            // cmbHizmetA
            //
            cmbHizmetA.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHizmetA.DropDownWidth = 300;
            cmbHizmetA.Location = new Point(380, 120);
            cmbHizmetA.Name = "cmbHizmetA";
            cmbHizmetA.Size = new Size(200, 25);
            cmbHizmetA.TabIndex = 2;
            //
            // cmbParcaA
            //
            cmbParcaA.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbParcaA.DropDownWidth = 300;
            cmbParcaA.Location = new Point(590, 120);
            cmbParcaA.Name = "cmbParcaA";
            cmbParcaA.Size = new Size(200, 25);
            cmbParcaA.TabIndex = 3;
            //
            // nudTutarA
            //
            nudTutarA.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            nudTutarA.Location = new Point(800, 120);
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
            chkB.Location = new Point(30, 164);
            chkB.Name = "chkB";
            chkB.TabIndex = 5;
            chkB.Text = "B";
            //
            // txtAciklamaB
            //
            txtAciklamaB.Location = new Point(110, 162);
            txtAciklamaB.Name = "txtAciklamaB";
            txtAciklamaB.Size = new Size(260, 25);
            txtAciklamaB.TabIndex = 6;
            //
            // cmbHizmetB
            //
            cmbHizmetB.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHizmetB.DropDownWidth = 300;
            cmbHizmetB.Location = new Point(380, 162);
            cmbHizmetB.Name = "cmbHizmetB";
            cmbHizmetB.Size = new Size(200, 25);
            cmbHizmetB.TabIndex = 7;
            //
            // cmbParcaB
            //
            cmbParcaB.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbParcaB.DropDownWidth = 300;
            cmbParcaB.Location = new Point(590, 162);
            cmbParcaB.Name = "cmbParcaB";
            cmbParcaB.Size = new Size(200, 25);
            cmbParcaB.TabIndex = 8;
            //
            // nudTutarB
            //
            nudTutarB.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            nudTutarB.Location = new Point(800, 162);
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
            chkC.Location = new Point(30, 206);
            chkC.Name = "chkC";
            chkC.TabIndex = 10;
            chkC.Text = "C";
            //
            // txtAciklamaC
            //
            txtAciklamaC.Location = new Point(110, 204);
            txtAciklamaC.Name = "txtAciklamaC";
            txtAciklamaC.Size = new Size(260, 25);
            txtAciklamaC.TabIndex = 11;
            //
            // cmbHizmetC
            //
            cmbHizmetC.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHizmetC.DropDownWidth = 300;
            cmbHizmetC.Location = new Point(380, 204);
            cmbHizmetC.Name = "cmbHizmetC";
            cmbHizmetC.Size = new Size(200, 25);
            cmbHizmetC.TabIndex = 12;
            //
            // cmbParcaC
            //
            cmbParcaC.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbParcaC.DropDownWidth = 300;
            cmbParcaC.Location = new Point(590, 204);
            cmbParcaC.Name = "cmbParcaC";
            cmbParcaC.Size = new Size(200, 25);
            cmbParcaC.TabIndex = 13;
            //
            // nudTutarC
            //
            nudTutarC.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            nudTutarC.Location = new Point(800, 204);
            nudTutarC.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudTutarC.Name = "nudTutarC";
            nudTutarC.Size = new Size(110, 25);
            nudTutarC.TabIndex = 14;
            nudTutarC.ThousandsSeparator = true;
            //
            // lblGaranti
            //
            lblGaranti.AutoSize = true;
            lblGaranti.Location = new Point(30, 248);
            lblGaranti.Name = "lblGaranti";
            lblGaranti.Tag = "soluk";
            lblGaranti.Text = "Tutar, seçilen işçilik ve parçanın fiyatından önerilir.";
            //
            // btnKaydet
            //
            btnKaydet.Location = new Point(650, 290);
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
            btnIptal.Location = new Point(810, 290);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(100, 36);
            btnIptal.TabIndex = 16;
            btnIptal.Text = "Vazgeç";
            //
            // TeklifHazirla
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new Size(940, 346);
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
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSerit;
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
        private NumericUpDown nudTutarA;
        private CheckBox chkB;
        private TextBox txtAciklamaB;
        private ComboBox cmbHizmetB;
        private ComboBox cmbParcaB;
        private NumericUpDown nudTutarB;
        private CheckBox chkC;
        private TextBox txtAciklamaC;
        private ComboBox cmbHizmetC;
        private ComboBox cmbParcaC;
        private NumericUpDown nudTutarC;
        private Label lblGaranti;
        private Button btnKaydet;
        private Button btnIptal;
    }
}
