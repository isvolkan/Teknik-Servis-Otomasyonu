namespace TeknikServis.Formlar
{
    partial class TeknisyenDegistir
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
            lblSec = new Label();
            lstTeknisyen = new ListBox();
            lblGerekce = new Label();
            txtGerekce = new TextBox();
            lblHata = new Label();
            btnVazgec = new Button();
            btnKaydet = new Button();
            SuspendLayout();
            //
            // pnlSerit
            //
            pnlSerit.Name = "pnlSerit";
            pnlSerit.Dock = DockStyle.Top;
            pnlSerit.Size = new Size(460, 4);
            pnlSerit.Tag = "serit";
            //
            // lblBilgi
            //
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Location = new Point(30, 16);
            lblBilgi.Size = new Size(400, 40);
            lblBilgi.Text = "";
            //
            // lblSec
            //
            lblSec.Name = "lblSec";
            lblSec.AutoSize = true;
            lblSec.Location = new Point(30, 60);
            lblSec.Tag = "soluk";
            lblSec.Text = "Yeni teknisyen";
            //
            // lstTeknisyen
            //
            lstTeknisyen.Name = "lstTeknisyen";
            lstTeknisyen.Location = new Point(30, 84);
            lstTeknisyen.Size = new Size(400, 120);
            lstTeknisyen.TabIndex = 0;
            //
            // lblGerekce
            //
            lblGerekce.Name = "lblGerekce";
            lblGerekce.AutoSize = true;
            lblGerekce.Location = new Point(30, 214);
            lblGerekce.Tag = "soluk";
            lblGerekce.Text = "Gerekçe (isteğe bağlı, yalnız personel görür)";
            //
            // txtGerekce
            //
            txtGerekce.Name = "txtGerekce";
            txtGerekce.Location = new Point(30, 238);
            txtGerekce.Size = new Size(400, 60);
            txtGerekce.TabIndex = 1;
            txtGerekce.Multiline = true;
            txtGerekce.MaxLength = 500;
            txtGerekce.ScrollBars = ScrollBars.Vertical;
            //
            // lblHata
            //
            lblHata.Name = "lblHata";
            lblHata.Location = new Point(30, 306);
            lblHata.Size = new Size(400, 40);
            lblHata.Tag = "hata";
            lblHata.Text = "";
            //
            // btnVazgec
            //
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Location = new Point(210, 358);
            btnVazgec.Size = new Size(100, 32);
            btnVazgec.TabIndex = 3;
            btnVazgec.Text = "Vazgeç";
            btnVazgec.DialogResult = DialogResult.Cancel;
            //
            // btnKaydet
            //
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Location = new Point(320, 358);
            btnKaydet.Size = new Size(110, 32);
            btnKaydet.TabIndex = 2;
            btnKaydet.Text = "Değiştir";
            btnKaydet.Click += btnKaydet_Click;
            btnKaydet.Tag = "vurgu";
            //
            // TeknisyenDegistir
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnVazgec;
            ClientSize = new Size(460, 410);
            Controls.Add(pnlSerit);
            Controls.Add(lblBilgi);
            Controls.Add(lblSec);
            Controls.Add(lstTeknisyen);
            Controls.Add(lblGerekce);
            Controls.Add(txtGerekce);
            Controls.Add(lblHata);
            Controls.Add(btnVazgec);
            Controls.Add(btnKaydet);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TeknisyenDegistir";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Teknisyen değiştir";
            Load += TeknisyenDegistir_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSerit;
        private Label lblBilgi;
        private Label lblSec;
        private ListBox lstTeknisyen;
        private Label lblGerekce;
        private TextBox txtGerekce;
        private Label lblHata;
        private Button btnVazgec;
        private Button btnKaydet;
    }
}
