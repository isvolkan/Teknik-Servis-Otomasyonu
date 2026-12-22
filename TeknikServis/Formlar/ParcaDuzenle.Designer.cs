namespace TeknikServis.Formlar
{
    partial class ParcaDuzenle
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                picFoto?.Image?.Dispose();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlSerit = new Panel();
            lblBaslik = new Label();
            lblAd = new Label();
            txtAd = new TextBox();
            lblTur = new Label();
            cmbTur = new ComboBox();
            lblModel = new Label();
            cmbModel = new ComboBox();
            lblStok = new Label();
            nudStok = new TeknikServis.Siniflar.SayiKutusu();
            lblKritik = new Label();
            nudKritik = new TeknikServis.Siniflar.SayiKutusu();
            lblAlis = new Label();
            nudAlis = new TeknikServis.Siniflar.SayiKutusu();
            lblSatis = new Label();
            nudSatis = new TeknikServis.Siniflar.SayiKutusu();
            lblFoto = new Label();
            picFoto = new PictureBox();
            btnFotoSec = new Button();
            btnFotoKaldir = new Button();
            lblHata = new Label();
            btnIptal = new Button();
            btnKaydet = new Button();
            ((System.ComponentModel.ISupportInitialize)nudStok).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudKritik).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAlis).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSatis).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picFoto).BeginInit();
            SuspendLayout();
            //
            // pnlSerit
            //
            pnlSerit.Dock = DockStyle.Top;
            pnlSerit.Location = new Point(0, 0);
            pnlSerit.Name = "pnlSerit";
            pnlSerit.Size = new Size(580, 4);
            pnlSerit.Tag = "serit";
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblBaslik.Location = new Point(24, 18);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "Parça ekle";
            //
            // lblAd
            //
            lblAd.AutoSize = true;
            lblAd.Location = new Point(24, 58);
            lblAd.Name = "lblAd";
            lblAd.Text = "Parça adı";
            //
            // txtAd
            //
            txtAd.Location = new Point(26, 80);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(320, 25);
            txtAd.TabIndex = 0;
            //
            // lblTur
            //
            lblTur.AutoSize = true;
            lblTur.Location = new Point(24, 114);
            lblTur.Name = "lblTur";
            lblTur.Text = "Cihaz türü";
            //
            // cmbTur
            //
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.Location = new Point(26, 136);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(320, 25);
            cmbTur.TabIndex = 1;
            cmbTur.SelectedIndexChanged += cmbTur_SelectedIndexChanged;
            //
            // lblModel
            //
            lblModel.AutoSize = true;
            lblModel.Location = new Point(24, 170);
            lblModel.Name = "lblModel";
            lblModel.Text = "Uyumlu model (isteğe bağlı)";
            //
            // cmbModel
            //
            cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModel.Location = new Point(26, 192);
            cmbModel.Name = "cmbModel";
            cmbModel.Size = new Size(320, 25);
            cmbModel.TabIndex = 2;
            //
            // lblStok
            //
            lblStok.AutoSize = true;
            lblStok.Location = new Point(24, 228);
            lblStok.Name = "lblStok";
            lblStok.Text = "Stok miktarı";
            //
            // nudStok
            //
            nudStok.Location = new Point(26, 250);
            nudStok.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudStok.Name = "nudStok";
            nudStok.Size = new Size(150, 25);
            nudStok.TabIndex = 3;
            nudStok.TamSayi = true;
            //
            // lblKritik
            //
            lblKritik.AutoSize = true;
            lblKritik.Location = new Point(194, 228);
            lblKritik.Name = "lblKritik";
            lblKritik.Text = "Kritik stok";
            //
            // nudKritik
            //
            nudKritik.Location = new Point(196, 250);
            nudKritik.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudKritik.Name = "nudKritik";
            nudKritik.Size = new Size(150, 25);
            nudKritik.TabIndex = 4;
            nudKritik.TamSayi = true;
            //
            // lblAlis
            //
            lblAlis.AutoSize = true;
            lblAlis.Location = new Point(24, 286);
            lblAlis.Name = "lblAlis";
            lblAlis.Text = "Alış fiyatı (₺)";
            //
            // nudAlis
            //
            nudAlis.DecimalPlaces = 2;
            nudAlis.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            nudAlis.Location = new Point(26, 308);
            nudAlis.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudAlis.Name = "nudAlis";
            nudAlis.Size = new Size(150, 25);
            nudAlis.TabIndex = 5;
            //
            // lblSatis
            //
            lblSatis.AutoSize = true;
            lblSatis.Location = new Point(194, 286);
            lblSatis.Name = "lblSatis";
            lblSatis.Text = "Satış fiyatı (₺)";
            //
            // nudSatis
            //
            nudSatis.DecimalPlaces = 2;
            nudSatis.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            nudSatis.Location = new Point(196, 308);
            nudSatis.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudSatis.Name = "nudSatis";
            nudSatis.Size = new Size(150, 25);
            nudSatis.TabIndex = 6;
            //
            // lblFoto
            //
            lblFoto.AutoSize = true;
            lblFoto.Location = new Point(372, 58);
            lblFoto.Name = "lblFoto";
            lblFoto.Text = "Parça fotoğrafı";
            //
            // picFoto
            //
            picFoto.BorderStyle = BorderStyle.FixedSingle;
            picFoto.Location = new Point(374, 80);
            picFoto.Name = "picFoto";
            picFoto.Size = new Size(180, 150);
            picFoto.SizeMode = PictureBoxSizeMode.Zoom;
            picFoto.TabStop = false;
            //
            // btnFotoSec
            //
            btnFotoSec.Cursor = Cursors.Hand;
            btnFotoSec.Location = new Point(374, 254);
            btnFotoSec.Name = "btnFotoSec";
            btnFotoSec.Size = new Size(180, 32);
            btnFotoSec.TabIndex = 7;
            btnFotoSec.Text = "Fotoğraf seç...";
            btnFotoSec.Click += btnFotoSec_Click;
            //
            // btnFotoKaldir
            //
            btnFotoKaldir.Cursor = Cursors.Hand;
            btnFotoKaldir.Location = new Point(374, 294);
            btnFotoKaldir.Name = "btnFotoKaldir";
            btnFotoKaldir.Size = new Size(180, 30);
            btnFotoKaldir.TabIndex = 8;
            btnFotoKaldir.Text = "Fotoğrafı kaldır";
            btnFotoKaldir.Click += btnFotoKaldir_Click;
            //
            // lblHata
            //
            lblHata.AutoSize = true;
            lblHata.Location = new Point(24, 348);
            lblHata.Name = "lblHata";
            lblHata.Tag = "hata";
            lblHata.Text = "";
            //
            // btnIptal
            //
            btnIptal.Cursor = Cursors.Hand;
            btnIptal.DialogResult = DialogResult.Cancel;
            btnIptal.Location = new Point(26, 380);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(110, 36);
            btnIptal.TabIndex = 10;
            btnIptal.Text = "Vazgeç";
            //
            // btnKaydet
            //
            btnKaydet.Cursor = Cursors.Hand;
            btnKaydet.Location = new Point(404, 380);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(150, 36);
            btnKaydet.TabIndex = 9;
            btnKaydet.Tag = "vurgu";
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // ParcaDuzenle
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new Size(580, 438);
            Controls.Add(btnKaydet);
            Controls.Add(btnIptal);
            Controls.Add(lblHata);
            Controls.Add(btnFotoKaldir);
            Controls.Add(btnFotoSec);
            Controls.Add(picFoto);
            Controls.Add(lblFoto);
            Controls.Add(nudSatis);
            Controls.Add(lblSatis);
            Controls.Add(nudAlis);
            Controls.Add(lblAlis);
            Controls.Add(nudKritik);
            Controls.Add(lblKritik);
            Controls.Add(nudStok);
            Controls.Add(lblStok);
            Controls.Add(cmbModel);
            Controls.Add(lblModel);
            Controls.Add(cmbTur);
            Controls.Add(lblTur);
            Controls.Add(txtAd);
            Controls.Add(lblAd);
            Controls.Add(lblBaslik);
            Controls.Add(pnlSerit);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ParcaDuzenle";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Parça";
            Load += ParcaDuzenle_Load;
            ((System.ComponentModel.ISupportInitialize)nudStok).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudKritik).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAlis).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSatis).EndInit();
            ((System.ComponentModel.ISupportInitialize)picFoto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSerit;
        private Label lblBaslik;
        private Label lblAd;
        private TextBox txtAd;
        private Label lblTur;
        private ComboBox cmbTur;
        private Label lblModel;
        private ComboBox cmbModel;
        private Label lblStok;
        private TeknikServis.Siniflar.SayiKutusu nudStok;
        private Label lblKritik;
        private TeknikServis.Siniflar.SayiKutusu nudKritik;
        private Label lblAlis;
        private TeknikServis.Siniflar.SayiKutusu nudAlis;
        private Label lblSatis;
        private TeknikServis.Siniflar.SayiKutusu nudSatis;
        private Label lblFoto;
        private PictureBox picFoto;
        private Button btnFotoSec;
        private Button btnFotoKaldir;
        private Label lblHata;
        private Button btnIptal;
        private Button btnKaydet;
    }
}
