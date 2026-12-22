namespace TeknikServis.Formlar
{
    partial class ParcaIste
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
            lblParca = new Label();
            cmbParca = new ComboBox();
            lblStokBilgi = new Label();
            lblAdet = new Label();
            nudAdet = new TeknikServis.Siniflar.SayiKutusu();
            btnKaydet = new Button();
            btnIptal = new Button();
            ((System.ComponentModel.ISupportInitialize)nudAdet).BeginInit();
            SuspendLayout();
            //
            // pnlSerit
            //
            pnlSerit.Dock = DockStyle.Top;
            pnlSerit.Name = "pnlSerit";
            pnlSerit.Size = new Size(460, 4);
            pnlSerit.Tag = "serit";
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblBaslik.Location = new Point(28, 20);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "Parça iste";
            //
            // lblCihaz
            //
            lblCihaz.AutoSize = true;
            lblCihaz.Location = new Point(30, 54);
            lblCihaz.Name = "lblCihaz";
            lblCihaz.Tag = "soluk";
            lblCihaz.Text = "SRV-2026-0000 · Cihaz";
            //
            // lblParca
            //
            lblParca.AutoSize = true;
            lblParca.Location = new Point(28, 90);
            lblParca.Name = "lblParca";
            lblParca.Text = "Parça (★ bu modele uyumlu)";
            //
            // cmbParca
            //
            cmbParca.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbParca.Location = new Point(30, 112);
            cmbParca.Name = "cmbParca";
            cmbParca.Size = new Size(400, 25);
            cmbParca.TabIndex = 0;
            cmbParca.SelectedIndexChanged += cmbParca_SelectedIndexChanged;
            //
            // lblStokBilgi
            //
            lblStokBilgi.AutoSize = true;
            lblStokBilgi.Location = new Point(30, 142);
            lblStokBilgi.Name = "lblStokBilgi";
            lblStokBilgi.Tag = "soluk";
            lblStokBilgi.Text = "Depoda 0 adet var.";
            //
            // lblAdet
            //
            lblAdet.AutoSize = true;
            lblAdet.Location = new Point(28, 176);
            lblAdet.Name = "lblAdet";
            lblAdet.Text = "Adet";
            //
            // nudAdet
            //
            nudAdet.Location = new Point(30, 198);
            nudAdet.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAdet.Name = "nudAdet";
            nudAdet.Size = new Size(90, 25);
            nudAdet.TabIndex = 1;
            nudAdet.TamSayi = true;
            nudAdet.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // btnKaydet
            //
            btnKaydet.Location = new Point(196, 248);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(124, 36);
            btnKaydet.TabIndex = 2;
            btnKaydet.Tag = "vurgu";
            btnKaydet.Text = "Talep gönder";
            btnKaydet.Click += btnKaydet_Click;
            //
            // btnIptal
            //
            btnIptal.DialogResult = DialogResult.Cancel;
            btnIptal.Location = new Point(330, 248);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(100, 36);
            btnIptal.TabIndex = 3;
            btnIptal.Text = "Vazgeç";
            //
            // ParcaIste
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new Size(460, 306);
            Controls.Add(btnIptal);
            Controls.Add(btnKaydet);
            Controls.Add(nudAdet);
            Controls.Add(lblAdet);
            Controls.Add(lblStokBilgi);
            Controls.Add(cmbParca);
            Controls.Add(lblParca);
            Controls.Add(lblCihaz);
            Controls.Add(lblBaslik);
            Controls.Add(pnlSerit);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ParcaIste";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Parça iste";
            ((System.ComponentModel.ISupportInitialize)nudAdet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSerit;
        private Label lblBaslik;
        private Label lblCihaz;
        private Label lblParca;
        private ComboBox cmbParca;
        private Label lblStokBilgi;
        private Label lblAdet;
        private TeknikServis.Siniflar.SayiKutusu nudAdet;
        private Button btnKaydet;
        private Button btnIptal;
    }
}
