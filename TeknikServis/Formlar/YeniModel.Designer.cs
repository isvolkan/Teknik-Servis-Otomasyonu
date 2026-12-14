namespace TeknikServis.Formlar
{
    partial class YeniModel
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
            lblTur = new Label();
            cmbTur = new ComboBox();
            lblMarka = new Label();
            cmbMarka = new ComboBox();
            lblModelAdi = new Label();
            txtModelAdi = new TextBox();
            lblFoto = new Label();
            picFoto = new PictureBox();
            btnFoto = new Button();
            lblHata = new Label();
            btnIptal = new Button();
            btnKaydet = new Button();
            SuspendLayout();
            //
            // pnlSerit
            //
            pnlSerit.Location = new Point(0, 0);
            pnlSerit.Name = "pnlSerit";
            pnlSerit.Size = new Size(560, 4);
            pnlSerit.Dock = DockStyle.Top;
            pnlSerit.Tag = "serit";
            //
            // lblTur
            //
            lblTur.Location = new Point(30, 17);
            lblTur.Name = "lblTur";
            lblTur.AutoSize = true;
            lblTur.Tag = "soluk";
            lblTur.Text = "Tür";
            //
            // cmbTur
            //
            cmbTur.Location = new Point(30, 42);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(280, 25);
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.TabIndex = 0;
            cmbTur.SelectedIndexChanged += cmbTur_SelectedIndexChanged;
            //
            // lblMarka
            //
            lblMarka.Location = new Point(30, 77);
            lblMarka.Name = "lblMarka";
            lblMarka.AutoSize = true;
            lblMarka.Tag = "soluk";
            lblMarka.Text = "Marka";
            //
            // cmbMarka
            //
            cmbMarka.Location = new Point(30, 102);
            cmbMarka.Name = "cmbMarka";
            cmbMarka.Size = new Size(280, 25);
            cmbMarka.DropDownStyle = ComboBoxStyle.DropDown;
            cmbMarka.TabIndex = 1;
            //
            // lblModelAdi
            //
            lblModelAdi.Location = new Point(30, 137);
            lblModelAdi.Name = "lblModelAdi";
            lblModelAdi.AutoSize = true;
            lblModelAdi.Tag = "soluk";
            lblModelAdi.Text = "Model adı";
            //
            // txtModelAdi
            //
            txtModelAdi.Location = new Point(30, 162);
            txtModelAdi.Name = "txtModelAdi";
            txtModelAdi.Size = new Size(280, 25);
            txtModelAdi.TabIndex = 2;
            //
            // lblFoto
            //
            lblFoto.Location = new Point(340, 17);
            lblFoto.Name = "lblFoto";
            lblFoto.AutoSize = true;
            lblFoto.Tag = "soluk";
            lblFoto.Text = "Fotoğraf (isteğe bağlı)";
            //
            // picFoto
            //
            picFoto.Location = new Point(340, 42);
            picFoto.Name = "picFoto";
            picFoto.Size = new Size(190, 145);
            picFoto.BorderStyle = BorderStyle.FixedSingle;
            picFoto.TabStop = false;
            picFoto.Tag = "yuzey";
            //
            // btnFoto
            //
            btnFoto.Location = new Point(340, 214);
            btnFoto.Name = "btnFoto";
            btnFoto.Size = new Size(190, 32);
            btnFoto.TabIndex = 3;
            btnFoto.Text = "Fotoğraf seç";
            btnFoto.Click += btnFoto_Click;
            //
            // lblHata
            //
            lblHata.Location = new Point(30, 252);
            lblHata.Name = "lblHata";
            lblHata.AutoSize = true;
            lblHata.Tag = "hata";
            lblHata.Text = "";
            //
            // btnIptal
            //
            btnIptal.Location = new Point(310, 276);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(100, 32);
            btnIptal.DialogResult = DialogResult.Cancel;
            btnIptal.TabIndex = 4;
            btnIptal.Text = "İptal";
            //
            // btnKaydet
            //
            btnKaydet.Location = new Point(420, 276);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(110, 32);
            btnKaydet.TabIndex = 5;
            btnKaydet.Tag = "vurgu";
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // YeniModel
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 330);
            Controls.Add(pnlSerit);
            Controls.Add(lblTur);
            Controls.Add(cmbTur);
            Controls.Add(lblMarka);
            Controls.Add(cmbMarka);
            Controls.Add(lblModelAdi);
            Controls.Add(txtModelAdi);
            Controls.Add(lblFoto);
            Controls.Add(picFoto);
            Controls.Add(btnFoto);
            Controls.Add(lblHata);
            Controls.Add(btnIptal);
            Controls.Add(btnKaydet);
            Font = new Font("Segoe UI", 10F);
            Name = "YeniModel";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Yeni model";
            AcceptButton = btnKaydet;
            CancelButton = btnIptal;
            Load += YeniModel_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSerit;
        private Label lblTur;
        private ComboBox cmbTur;
        private Label lblMarka;
        private ComboBox cmbMarka;
        private Label lblModelAdi;
        private TextBox txtModelAdi;
        private Label lblFoto;
        private PictureBox picFoto;
        private Button btnFoto;
        private Label lblHata;
        private Button btnIptal;
        private Button btnKaydet;
    }
}
