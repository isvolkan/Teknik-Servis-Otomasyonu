namespace TeknikServis.Formlar
{
    partial class GerekceSor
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
            lblGerekce = new Label();
            txtGerekce = new TextBox();
            lblHata = new Label();
            btnIptal = new Button();
            btnKaydet = new Button();
            SuspendLayout();
            //
            // pnlSerit
            //
            pnlSerit.Dock = DockStyle.Top;
            pnlSerit.Location = new Point(0, 0);
            pnlSerit.Name = "pnlSerit";
            pnlSerit.Size = new Size(460, 4);
            pnlSerit.Tag = "serit";
            //
            // lblBilgi
            //
            lblBilgi.Location = new Point(30, 17);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(400, 60);
            lblBilgi.Text = "";
            //
            // lblGerekce
            //
            lblGerekce.AutoSize = true;
            lblGerekce.Location = new Point(30, 82);
            lblGerekce.Name = "lblGerekce";
            lblGerekce.Tag = "soluk";
            lblGerekce.Text = "Gerekçe (yalnız personel görür)";
            //
            // txtGerekce
            //
            txtGerekce.Location = new Point(30, 106);
            txtGerekce.MaxLength = 500;
            txtGerekce.Multiline = true;
            txtGerekce.Name = "txtGerekce";
            txtGerekce.ScrollBars = ScrollBars.Vertical;
            txtGerekce.Size = new Size(400, 56);
            txtGerekce.TabIndex = 0;
            //
            // lblHata
            //
            lblHata.Location = new Point(30, 166);
            lblHata.Name = "lblHata";
            lblHata.Size = new Size(400, 22);
            lblHata.Tag = "hata";
            lblHata.Text = "";
            //
            // btnIptal
            //
            btnIptal.DialogResult = DialogResult.Cancel;
            btnIptal.Location = new Point(150, 192);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(100, 32);
            btnIptal.TabIndex = 2;
            btnIptal.Text = "Vazgeç";
            //
            // btnKaydet
            //
            btnKaydet.Location = new Point(260, 192);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(170, 32);
            btnKaydet.TabIndex = 1;
            btnKaydet.Tag = "vurgu";
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // GerekceSor
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new Size(460, 238);
            Controls.Add(pnlSerit);
            Controls.Add(lblBilgi);
            Controls.Add(lblGerekce);
            Controls.Add(txtGerekce);
            Controls.Add(lblHata);
            Controls.Add(btnIptal);
            Controls.Add(btnKaydet);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "GerekceSor";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gerekçe";
            Load += GerekceSor_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSerit;
        private Label lblBilgi;
        private Label lblGerekce;
        private TextBox txtGerekce;
        private Label lblHata;
        private Button btnIptal;
        private Button btnKaydet;
    }
}
