namespace TeknikServis.Formlar
{
    partial class GarantiItirazi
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
            lblAciklama = new Label();
            txtGerekce = new TextBox();
            lblHata = new Label();
            btnIptal = new Button();
            btnTamam = new Button();
            SuspendLayout();
            //
            // pnlSerit
            //
            pnlSerit.Dock = DockStyle.Top;
            pnlSerit.Location = new Point(0, 0);
            pnlSerit.Name = "pnlSerit";
            pnlSerit.Size = new Size(420, 4);
            pnlSerit.Tag = "serit";
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblBaslik.Location = new Point(26, 20);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "Garanti kararını değiştir";
            //
            // lblAciklama
            //
            lblAciklama.AutoSize = true;
            lblAciklama.Location = new Point(26, 58);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Tag = "soluk";
            lblAciklama.Text = "Kapsama alma gerekçesi (yalnız personel görür):";
            //
            // txtGerekce
            //
            txtGerekce.Location = new Point(28, 84);
            txtGerekce.MaxLength = 300;
            txtGerekce.Multiline = true;
            txtGerekce.Name = "txtGerekce";
            txtGerekce.Size = new Size(364, 70);
            txtGerekce.TabIndex = 0;
            //
            // lblHata
            //
            lblHata.AutoSize = true;
            lblHata.Location = new Point(26, 160);
            lblHata.Name = "lblHata";
            lblHata.Tag = "hata";
            lblHata.Text = "";
            //
            // btnIptal
            //
            btnIptal.Cursor = Cursors.Hand;
            btnIptal.DialogResult = DialogResult.Cancel;
            btnIptal.Location = new Point(28, 190);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(110, 36);
            btnIptal.TabIndex = 2;
            btnIptal.Text = "Vazgeç";
            //
            // btnTamam
            //
            btnTamam.Cursor = Cursors.Hand;
            btnTamam.Location = new Point(232, 190);
            btnTamam.Name = "btnTamam";
            btnTamam.Size = new Size(160, 36);
            btnTamam.TabIndex = 1;
            btnTamam.Tag = "vurgu";
            btnTamam.Text = "Kapsama al";
            btnTamam.Click += btnTamam_Click;
            //
            // GarantiItirazi
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new Size(420, 248);
            Controls.Add(btnTamam);
            Controls.Add(btnIptal);
            Controls.Add(lblHata);
            Controls.Add(txtGerekce);
            Controls.Add(lblAciklama);
            Controls.Add(lblBaslik);
            Controls.Add(pnlSerit);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "GarantiItirazi";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Garanti kararını değiştir";
            Load += GarantiItirazi_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSerit;
        private Label lblBaslik;
        private Label lblAciklama;
        private TextBox txtGerekce;
        private Label lblHata;
        private Button btnIptal;
        private Button btnTamam;
    }
}
