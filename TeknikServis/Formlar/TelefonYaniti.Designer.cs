namespace TeknikServis.Formlar
{
    partial class TelefonYaniti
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
            lblSoru = new Label();
            lblMusteri = new Label();
            lblSecenek = new Label();
            cmbSecenek = new ComboBox();
            lblAciklama = new Label();
            lblNot = new Label();
            txtNot = new TextBox();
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
            // lblSoru
            //
            lblSoru.Location = new Point(30, 17);
            lblSoru.Name = "lblSoru";
            lblSoru.Size = new Size(400, 24);
            lblSoru.Text = "Müşteriyle telefonda görüştünüz mü?";
            //
            // lblMusteri
            //
            lblMusteri.Location = new Point(30, 44);
            lblMusteri.Name = "lblMusteri";
            lblMusteri.Size = new Size(400, 40);
            lblMusteri.Text = "";
            //
            // lblSecenek
            //
            lblSecenek.AutoSize = true;
            lblSecenek.Location = new Point(30, 90);
            lblSecenek.Name = "lblSecenek";
            lblSecenek.Tag = "soluk";
            lblSecenek.Text = "Müşterinin seçtiği";
            //
            // cmbSecenek
            //
            cmbSecenek.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSecenek.Location = new Point(30, 114);
            cmbSecenek.Name = "cmbSecenek";
            cmbSecenek.Size = new Size(400, 25);
            cmbSecenek.TabIndex = 0;
            cmbSecenek.SelectedIndexChanged += cmbSecenek_SelectedIndexChanged;
            //
            // lblAciklama
            //
            lblAciklama.Location = new Point(30, 146);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new Size(400, 78);
            lblAciklama.Text = "";
            //
            // lblNot
            //
            lblNot.AutoSize = true;
            lblNot.Location = new Point(30, 232);
            lblNot.Name = "lblNot";
            lblNot.Tag = "soluk";
            lblNot.Text = "Görüşme notu: kiminle, hangi numaradan (yalnız personel görür)";
            //
            // txtNot
            //
            txtNot.Location = new Point(30, 256);
            txtNot.MaxLength = 500;
            txtNot.Multiline = true;
            txtNot.Name = "txtNot";
            txtNot.ScrollBars = ScrollBars.Vertical;
            txtNot.Size = new Size(400, 70);
            txtNot.TabIndex = 1;
            //
            // lblHata
            //
            lblHata.Location = new Point(30, 332);
            lblHata.Name = "lblHata";
            lblHata.Size = new Size(400, 40);
            lblHata.Tag = "hata";
            lblHata.Text = "";
            //
            // btnIptal
            //
            btnIptal.DialogResult = DialogResult.Cancel;
            btnIptal.Location = new Point(150, 384);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(100, 32);
            btnIptal.TabIndex = 3;
            btnIptal.Text = "Vazgeç";
            //
            // btnKaydet
            //
            btnKaydet.Location = new Point(260, 384);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(170, 32);
            btnKaydet.TabIndex = 2;
            btnKaydet.Tag = "vurgu";
            btnKaydet.Text = "Onayla";
            btnKaydet.Click += btnKaydet_Click;
            //
            // TelefonYaniti
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new Size(460, 432);
            Controls.Add(pnlSerit);
            Controls.Add(lblSoru);
            Controls.Add(lblMusteri);
            Controls.Add(lblSecenek);
            Controls.Add(cmbSecenek);
            Controls.Add(lblAciklama);
            Controls.Add(lblNot);
            Controls.Add(txtNot);
            Controls.Add(lblHata);
            Controls.Add(btnIptal);
            Controls.Add(btnKaydet);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TelefonYaniti";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Müşteri adına onayla";
            Load += TelefonYaniti_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSerit;
        private Label lblSoru;
        private Label lblMusteri;
        private Label lblSecenek;
        private ComboBox cmbSecenek;
        private Label lblAciklama;
        private Label lblNot;
        private TextBox txtNot;
        private Label lblHata;
        private Button btnIptal;
        private Button btnKaydet;
    }
}
