namespace TeknikServis.Formlar
{
    partial class FisimiEkle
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
            lblFisNo = new Label();
            txtFisNo = new TextBox();
            lblTelefon = new Label();
            txtTelefon = new TextBox();
            lblHata = new Label();
            btnIptal = new Button();
            btnEkle = new Button();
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
            lblBaslik.Text = "Fişimi ekle";
            //
            // lblAciklama
            //
            lblAciklama.Location = new Point(26, 54);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new Size(368, 38);
            lblAciklama.Tag = "soluk";
            lblAciklama.Text = "Üye olmadan önce bıraktığınız cihazı hesabınıza bağlamak için fiş no ve telefon numaranızı girin.";
            //
            // lblFisNo
            //
            lblFisNo.AutoSize = true;
            lblFisNo.Location = new Point(26, 102);
            lblFisNo.Name = "lblFisNo";
            lblFisNo.Text = "Fiş no";
            //
            // txtFisNo
            //
            txtFisNo.Location = new Point(28, 124);
            txtFisNo.Name = "txtFisNo";
            txtFisNo.PlaceholderText = "Örn. SRV-2026-0003";
            txtFisNo.Size = new Size(364, 25);
            txtFisNo.TabIndex = 0;
            //
            // lblTelefon
            //
            lblTelefon.AutoSize = true;
            lblTelefon.Location = new Point(26, 162);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Text = "Telefon";
            //
            // txtTelefon
            //
            txtTelefon.Location = new Point(28, 184);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.PlaceholderText = "Örn. 0533 222 33 44";
            txtTelefon.Size = new Size(364, 25);
            txtTelefon.TabIndex = 1;
            //
            // lblHata
            //
            lblHata.AutoSize = true;
            lblHata.Location = new Point(26, 222);
            lblHata.Name = "lblHata";
            lblHata.Tag = "hata";
            lblHata.Text = "";
            //
            // btnIptal
            //
            btnIptal.Cursor = Cursors.Hand;
            btnIptal.DialogResult = DialogResult.Cancel;
            btnIptal.Location = new Point(28, 254);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(110, 36);
            btnIptal.TabIndex = 3;
            btnIptal.Text = "Vazgeç";
            //
            // btnEkle
            //
            btnEkle.Cursor = Cursors.Hand;
            btnEkle.Location = new Point(252, 254);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(140, 36);
            btnEkle.TabIndex = 2;
            btnEkle.Tag = "vurgu";
            btnEkle.Text = "Hesabıma ekle";
            btnEkle.Click += btnEkle_Click;
            //
            // FisimiEkle
            //
            AcceptButton = btnEkle;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new Size(420, 314);
            Controls.Add(btnEkle);
            Controls.Add(btnIptal);
            Controls.Add(lblHata);
            Controls.Add(txtTelefon);
            Controls.Add(lblTelefon);
            Controls.Add(txtFisNo);
            Controls.Add(lblFisNo);
            Controls.Add(lblAciklama);
            Controls.Add(lblBaslik);
            Controls.Add(pnlSerit);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FisimiEkle";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Fişimi ekle";
            Load += FisimiEkle_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSerit;
        private Label lblBaslik;
        private Label lblAciklama;
        private Label lblFisNo;
        private TextBox txtFisNo;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private Label lblHata;
        private Button btnIptal;
        private Button btnEkle;
    }
}
