namespace TeknikServis.Ekranlar
{
    partial class PersonelYonetimi
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                FotolariBirak();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            pnlArac = new FlowLayoutPanel();
            txtAra = new TextBox();
            cmbRol = new ComboBox();
            btnYeni = new Button();
            btnDuzenle = new Button();
            btnAktif = new Button();
            pnlTablo = new Panel();
            dgvPersonel = new DataGridView();
            colFoto = new DataGridViewTextBoxColumn();
            colAd = new DataGridViewTextBoxColumn();
            colKullanici = new DataGridViewTextBoxColumn();
            colRol = new DataGridViewTextBoxColumn();
            colTelefon = new DataGridViewTextBoxColumn();
            colAktif = new DataGridViewTextBoxColumn();
            lblOzet = new Label();
            pnlArac.SuspendLayout();
            pnlTablo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPersonel).BeginInit();
            SuspendLayout();
            // 
            // pnlArac
            // 
            pnlArac.AutoSize = true;
            pnlArac.Controls.Add(txtAra);
            pnlArac.Controls.Add(cmbRol);
            pnlArac.Controls.Add(btnYeni);
            pnlArac.Controls.Add(btnDuzenle);
            pnlArac.Controls.Add(btnAktif);
            pnlArac.Dock = DockStyle.Top;
            pnlArac.Location = new Point(0, 0);
            pnlArac.Name = "pnlArac";
            pnlArac.Padding = new Padding(12, 12, 12, 8);
            pnlArac.Size = new Size(1000, 58);
            pnlArac.TabIndex = 0;
            // 
            // txtAra
            // 
            txtAra.Location = new Point(16, 17);
            txtAra.Margin = new Padding(4, 5, 8, 3);
            txtAra.Name = "txtAra";
            txtAra.PlaceholderText = "Ad, kullanıcı adı ya da telefon ara";
            txtAra.Size = new Size(260, 25);
            txtAra.TabIndex = 0;
            // 
            // cmbRol
            // 
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.Items.AddRange(new object[] { "Tüm roller", "Kabul", "Teknisyen", "Depo", "Müdür" });
            cmbRol.Location = new Point(287, 17);
            cmbRol.Margin = new Padding(3, 5, 24, 3);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(140, 25);
            cmbRol.TabIndex = 1;
            // 
            // btnYeni
            // 
            btnYeni.Location = new Point(454, 15);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(140, 32);
            btnYeni.TabIndex = 2;
            btnYeni.Tag = "vurgu";
            btnYeni.Text = "+ Yeni personel";
            btnYeni.Click += btnYeni_Click;
            // 
            // btnDuzenle
            // 
            btnDuzenle.Location = new Point(600, 15);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(100, 32);
            btnDuzenle.TabIndex = 3;
            btnDuzenle.Text = "Düzenle";
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnAktif
            // 
            btnAktif.Location = new Point(706, 15);
            btnAktif.Name = "btnAktif";
            btnAktif.Size = new Size(110, 32);
            btnAktif.TabIndex = 4;
            btnAktif.Text = "Pasif yap";
            btnAktif.Click += btnAktif_Click;
            // 
            // pnlTablo
            // 
            pnlTablo.Controls.Add(dgvPersonel);
            pnlTablo.Dock = DockStyle.Fill;
            pnlTablo.Location = new Point(0, 58);
            pnlTablo.Name = "pnlTablo";
            pnlTablo.Padding = new Padding(16, 4, 16, 4);
            pnlTablo.Size = new Size(1000, 592);
            pnlTablo.TabIndex = 1;
            // 
            // dgvPersonel
            // 
            dgvPersonel.ColumnHeadersHeight = 34;
            dgvPersonel.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPersonel.Columns.AddRange(new DataGridViewColumn[] { colFoto, colAd, colKullanici, colRol, colTelefon, colAktif });
            dgvPersonel.Dock = DockStyle.Fill;
            dgvPersonel.Location = new Point(16, 4);
            dgvPersonel.Name = "dgvPersonel";
            dgvPersonel.RowTemplate.Height = 52;
            dgvPersonel.RowTemplate.MinimumHeight = 52;
            dgvPersonel.Size = new Size(968, 584);
            dgvPersonel.TabIndex = 0;
            dgvPersonel.CellDoubleClick += dgvPersonel_CellDoubleClick;
            dgvPersonel.CellPainting += dgvPersonel_CellPainting;
            dgvPersonel.SelectionChanged += dgvPersonel_SelectionChanged;
            // 
            // colFoto
            // 
            colFoto.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colFoto.FillWeight = 1F;
            colFoto.MinimumWidth = 64;
            colFoto.HeaderText = "";
            colFoto.Name = "colFoto";
            colFoto.Width = 64;
            // 
            // colAd
            // 
            colAd.FillWeight = 160F;
            colAd.Tag = "serbest";
            colAd.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colAd.HeaderText = "Ad soyad";
            colAd.Name = "colAd";
            // 
            // colKullanici
            // 
            colKullanici.HeaderText = "Kullanıcı adı";
            colKullanici.Name = "colKullanici";
            // 
            // colRol
            // 
            colRol.HeaderText = "Rol";
            colRol.Name = "colRol";
            // 
            // colTelefon
            // 
            colTelefon.HeaderText = "Telefon";
            colTelefon.Name = "colTelefon";
            // 
            // colAktif
            // 
            colAktif.FillWeight = 60F;
            colAktif.HeaderText = "Aktif";
            colAktif.Name = "colAktif";
            // 
            // lblOzet
            // 
            lblOzet.Dock = DockStyle.Bottom;
            lblOzet.Location = new Point(0, 650);
            lblOzet.Name = "lblOzet";
            lblOzet.Padding = new Padding(16, 0, 0, 0);
            lblOzet.Size = new Size(1000, 30);
            lblOzet.TabIndex = 2;
            lblOzet.Tag = "soluk";
            lblOzet.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // PersonelYonetimi
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlTablo);
            Controls.Add(lblOzet);
            Controls.Add(pnlArac);
            Font = new Font("Segoe UI", 10F);
            Name = "PersonelYonetimi";
            Size = new Size(1000, 680);
            Load += PersonelYonetimi_Load;
            pnlArac.ResumeLayout(false);
            pnlArac.PerformLayout();
            pnlTablo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPersonel).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel pnlArac;
        private TextBox txtAra;
        private ComboBox cmbRol;
        private Button btnYeni;
        private Button btnDuzenle;
        private Button btnAktif;
        private Panel pnlTablo;
        private DataGridView dgvPersonel;
        private DataGridViewTextBoxColumn colFoto;
        private DataGridViewTextBoxColumn colAd;
        private DataGridViewTextBoxColumn colKullanici;
        private DataGridViewTextBoxColumn colRol;
        private DataGridViewTextBoxColumn colTelefon;
        private DataGridViewTextBoxColumn colAktif;
        private Label lblOzet;
    }
}
