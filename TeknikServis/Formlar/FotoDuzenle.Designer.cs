namespace TeknikServis.Formlar
{
    partial class FotoDuzenle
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
            lvFoto = new ListView();
            btnEkle = new Button();
            btnDegistir = new Button();
            btnSil = new Button();
            lblAciklama = new Label();
            txtAciklama = new TextBox();
            btnAciklama = new Button();
            btnVazgec = new Button();
            SuspendLayout();
            //
            // pnlSerit
            //
            pnlSerit.Name = "pnlSerit";
            pnlSerit.Dock = DockStyle.Top;
            pnlSerit.Size = new Size(640, 4);
            pnlSerit.Tag = "serit";
            //
            // lblBilgi
            //
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Location = new Point(24, 16);
            lblBilgi.Size = new Size(592, 22);
            lblBilgi.Tag = "soluk";
            lblBilgi.Text = "";
            //
            // lvFoto
            //
            lvFoto.Name = "lvFoto";
            lvFoto.Location = new Point(24, 44);
            lvFoto.Size = new Size(460, 250);
            lvFoto.TabIndex = 0;
            lvFoto.MultiSelect = false;
            lvFoto.HideSelection = false;
            lvFoto.SelectedIndexChanged += lvFoto_SelectedIndexChanged;
            //
            // btnEkle
            //
            btnEkle.Name = "btnEkle";
            btnEkle.Location = new Point(500, 44);
            btnEkle.Size = new Size(116, 32);
            btnEkle.TabIndex = 1;
            btnEkle.Text = "Fotoğraf ekle";
            btnEkle.Click += btnEkle_Click;
            btnEkle.Tag = "vurgu";
            //
            // btnDegistir
            //
            btnDegistir.Name = "btnDegistir";
            btnDegistir.Location = new Point(500, 84);
            btnDegistir.Size = new Size(116, 32);
            btnDegistir.TabIndex = 2;
            btnDegistir.Text = "Değiştir";
            btnDegistir.Click += btnDegistir_Click;
            //
            // btnSil
            //
            btnSil.Name = "btnSil";
            btnSil.Location = new Point(500, 124);
            btnSil.Size = new Size(116, 32);
            btnSil.TabIndex = 3;
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;
            //
            // lblAciklama
            //
            lblAciklama.Name = "lblAciklama";
            lblAciklama.AutoSize = true;
            lblAciklama.Location = new Point(24, 304);
            lblAciklama.Tag = "soluk";
            lblAciklama.Text = "Açıklama";
            //
            // txtAciklama
            //
            txtAciklama.Name = "txtAciklama";
            txtAciklama.Location = new Point(24, 326);
            txtAciklama.Size = new Size(460, 25);
            txtAciklama.TabIndex = 4;
            txtAciklama.MaxLength = 100;
            //
            // btnAciklama
            //
            btnAciklama.Name = "btnAciklama";
            btnAciklama.Location = new Point(500, 323);
            btnAciklama.Size = new Size(116, 32);
            btnAciklama.TabIndex = 5;
            btnAciklama.Text = "Kaydet";
            btnAciklama.Click += btnAciklama_Click;
            //
            // btnVazgec
            //
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Location = new Point(500, 374);
            btnVazgec.Size = new Size(116, 32);
            btnVazgec.TabIndex = 6;
            btnVazgec.Text = "Kapat";
            btnVazgec.DialogResult = DialogResult.Cancel;
            //
            // FotoDuzenle
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnVazgec;
            ClientSize = new Size(640, 420);
            Controls.Add(pnlSerit);
            Controls.Add(lblBilgi);
            Controls.Add(lvFoto);
            Controls.Add(btnEkle);
            Controls.Add(btnDegistir);
            Controls.Add(btnSil);
            Controls.Add(lblAciklama);
            Controls.Add(txtAciklama);
            Controls.Add(btnAciklama);
            Controls.Add(btnVazgec);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FotoDuzenle";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kabul fotoğrafları";
            Load += FotoDuzenle_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSerit;
        private Label lblBilgi;
        private ListView lvFoto;
        private Button btnEkle;
        private Button btnDegistir;
        private Button btnSil;
        private Label lblAciklama;
        private TextBox txtAciklama;
        private Button btnAciklama;
        private Button btnVazgec;
    }
}
