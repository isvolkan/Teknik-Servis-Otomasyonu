namespace TeknikServis.Ekranlar
{
    partial class ModelKatalogu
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
            pnlSol = new Panel();
            lstTurler = new ListBox();
            lblTurBaslik = new Label();
            pnlTurIslem = new Panel();
            txtTur = new TextBox();
            cmbTasima = new ComboBox();
            btnTurEkle = new Button();
            btnTurAdlandir = new Button();
            pnlSag = new Panel();
            dgvModeller = new DataGridView();
            colFoto = new DataGridViewTextBoxColumn();
            colMarka = new DataGridViewTextBoxColumn();
            colModel = new DataGridViewTextBoxColumn();
            colCihaz = new DataGridViewTextBoxColumn();
            pnlArac = new FlowLayoutPanel();
            lblMarka = new Label();
            cmbMarka = new ComboBox();
            btnYeni = new Button();
            btnDuzenle = new Button();
            lblOzet = new Label();
            pnlSol.SuspendLayout();
            pnlTurIslem.SuspendLayout();
            pnlSag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvModeller).BeginInit();
            pnlArac.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSol
            // 
            pnlSol.Controls.Add(lstTurler);
            pnlSol.Controls.Add(lblTurBaslik);
            pnlSol.Controls.Add(pnlTurIslem);
            pnlSol.Dock = DockStyle.Left;
            pnlSol.Location = new Point(0, 0);
            pnlSol.Name = "pnlSol";
            pnlSol.Padding = new Padding(16, 12, 8, 12);
            pnlSol.Size = new Size(260, 680);
            pnlSol.TabIndex = 0;
            // 
            // lstTurler
            // 
            lstTurler.BorderStyle = BorderStyle.FixedSingle;
            lstTurler.Dock = DockStyle.Fill;
            lstTurler.DrawMode = DrawMode.OwnerDrawFixed;
            lstTurler.IntegralHeight = false;
            lstTurler.ItemHeight = 34;
            lstTurler.Location = new Point(16, 42);
            lstTurler.Name = "lstTurler";
            lstTurler.Size = new Size(236, 512);
            lstTurler.TabIndex = 0;
            lstTurler.DrawItem += lstTurler_DrawItem;
            lstTurler.SelectedIndexChanged += lstTurler_SelectedIndexChanged;
            // 
            // lblTurBaslik
            // 
            lblTurBaslik.Dock = DockStyle.Top;
            lblTurBaslik.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblTurBaslik.Location = new Point(16, 12);
            lblTurBaslik.Name = "lblTurBaslik";
            lblTurBaslik.Size = new Size(236, 30);
            lblTurBaslik.TabIndex = 1;
            lblTurBaslik.Text = "Cihaz türleri";
            // 
            // pnlTurIslem
            // 
            pnlTurIslem.Controls.Add(txtTur);
            pnlTurIslem.Controls.Add(cmbTasima);
            pnlTurIslem.Controls.Add(btnTurEkle);
            pnlTurIslem.Controls.Add(btnTurAdlandir);
            pnlTurIslem.Dock = DockStyle.Bottom;
            pnlTurIslem.Location = new Point(16, 554);
            pnlTurIslem.Name = "pnlTurIslem";
            pnlTurIslem.Size = new Size(236, 114);
            pnlTurIslem.TabIndex = 1;
            // 
            // txtTur
            // 
            txtTur.Location = new Point(0, 12);
            txtTur.MaxLength = 40;
            txtTur.Name = "txtTur";
            txtTur.PlaceholderText = "Tür adı";
            txtTur.Size = new Size(236, 25);
            txtTur.TabIndex = 0;
            // 
            // cmbTasima
            // 
            cmbTasima.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTasima.FormattingEnabled = true;
            cmbTasima.Location = new Point(0, 44);
            cmbTasima.Name = "cmbTasima";
            cmbTasima.Size = new Size(236, 25);
            cmbTasima.TabIndex = 1;
            // 
            // btnTurEkle
            // 
            btnTurEkle.Location = new Point(0, 78);
            btnTurEkle.Name = "btnTurEkle";
            btnTurEkle.Size = new Size(96, 32);
            btnTurEkle.TabIndex = 2;
            btnTurEkle.Tag = "vurgu";
            btnTurEkle.Text = "+ Ekle";
            btnTurEkle.Click += btnTurEkle_Click;
            // 
            // btnTurAdlandir
            // 
            btnTurAdlandir.Location = new Point(102, 78);
            btnTurAdlandir.Name = "btnTurAdlandir";
            btnTurAdlandir.Size = new Size(134, 32);
            btnTurAdlandir.TabIndex = 3;
            btnTurAdlandir.Text = "Güncelle";
            btnTurAdlandir.Click += btnTurAdlandir_Click;
            // 
            // pnlSag
            // 
            pnlSag.Controls.Add(dgvModeller);
            pnlSag.Controls.Add(pnlArac);
            pnlSag.Controls.Add(lblOzet);
            pnlSag.Dock = DockStyle.Fill;
            pnlSag.Location = new Point(260, 0);
            pnlSag.Name = "pnlSag";
            pnlSag.Padding = new Padding(8, 12, 16, 4);
            pnlSag.Size = new Size(740, 680);
            pnlSag.TabIndex = 1;
            // 
            // dgvModeller
            // 
            dgvModeller.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvModeller.ColumnHeadersHeight = 34;
            dgvModeller.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvModeller.Columns.AddRange(new DataGridViewColumn[] { colFoto, colMarka, colModel, colCihaz });
            dgvModeller.Dock = DockStyle.Fill;
            dgvModeller.Location = new Point(8, 56);
            dgvModeller.Name = "dgvModeller";
            dgvModeller.RowTemplate.Height = 68;
            dgvModeller.Size = new Size(716, 592);
            dgvModeller.TabIndex = 1;
            dgvModeller.CellDoubleClick += dgvModeller_CellDoubleClick;
            dgvModeller.CellPainting += dgvModeller_CellPainting;
            // 
            // colFoto
            // 
            colFoto.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colFoto.HeaderText = "Fotoğraf";
            colFoto.Name = "colFoto";
            // 
            // colMarka
            // 
            colMarka.FillWeight = 90F;
            colMarka.HeaderText = "Marka";
            colMarka.Name = "colMarka";
            // 
            // colModel
            // 
            colModel.FillWeight = 160F;
            colModel.HeaderText = "Model adı";
            colModel.Name = "colModel";
            // 
            // colCihaz
            // 
            colCihaz.FillWeight = 60F;
            colCihaz.HeaderText = "Kayıtlı cihaz";
            colCihaz.Name = "colCihaz";
            // 
            // pnlArac
            // 
            pnlArac.AutoSize = true;
            pnlArac.Controls.Add(lblMarka);
            pnlArac.Controls.Add(cmbMarka);
            pnlArac.Controls.Add(btnYeni);
            pnlArac.Controls.Add(btnDuzenle);
            pnlArac.Dock = DockStyle.Top;
            pnlArac.Location = new Point(8, 12);
            pnlArac.Name = "pnlArac";
            pnlArac.Padding = new Padding(0, 0, 0, 6);
            pnlArac.Size = new Size(716, 44);
            pnlArac.TabIndex = 0;
            // 
            // lblMarka
            // 
            lblMarka.AutoSize = true;
            lblMarka.Location = new Point(0, 8);
            lblMarka.Margin = new Padding(0, 8, 4, 0);
            lblMarka.Name = "lblMarka";
            lblMarka.Size = new Size(48, 19);
            lblMarka.TabIndex = 0;
            lblMarka.Text = "Marka";
            // 
            // cmbMarka
            // 
            cmbMarka.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMarka.Location = new Point(55, 5);
            cmbMarka.Margin = new Padding(3, 5, 24, 3);
            cmbMarka.Name = "cmbMarka";
            cmbMarka.Size = new Size(180, 25);
            cmbMarka.TabIndex = 0;
            cmbMarka.SelectedIndexChanged += cmbMarka_SelectedIndexChanged;
            // 
            // btnYeni
            // 
            btnYeni.Location = new Point(262, 3);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(130, 32);
            btnYeni.TabIndex = 1;
            btnYeni.Tag = "vurgu";
            btnYeni.Text = "+ Yeni model";
            btnYeni.Click += btnYeni_Click;
            // 
            // btnDuzenle
            // 
            btnDuzenle.Location = new Point(398, 3);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(100, 32);
            btnDuzenle.TabIndex = 2;
            btnDuzenle.Text = "Düzenle";
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // lblOzet
            // 
            lblOzet.Dock = DockStyle.Bottom;
            lblOzet.Location = new Point(8, 648);
            lblOzet.Name = "lblOzet";
            lblOzet.Size = new Size(716, 28);
            lblOzet.TabIndex = 2;
            lblOzet.Tag = "soluk";
            lblOzet.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // ModelKatalogu
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlSag);
            Controls.Add(pnlSol);
            Font = new Font("Segoe UI", 10F);
            Name = "ModelKatalogu";
            Size = new Size(1000, 680);
            Load += ModelKatalogu_Load;
            pnlSol.ResumeLayout(false);
            pnlTurIslem.ResumeLayout(false);
            pnlTurIslem.PerformLayout();
            pnlSag.ResumeLayout(false);
            pnlSag.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvModeller).EndInit();
            pnlArac.ResumeLayout(false);
            pnlArac.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSol;
        private ListBox lstTurler;
        private Label lblTurBaslik;
        private Panel pnlTurIslem;
        private TextBox txtTur;
        private ComboBox cmbTasima;
        private Button btnTurEkle;
        private Button btnTurAdlandir;
        private Panel pnlSag;
        private DataGridView dgvModeller;
        private DataGridViewTextBoxColumn colFoto;
        private DataGridViewTextBoxColumn colMarka;
        private DataGridViewTextBoxColumn colModel;
        private DataGridViewTextBoxColumn colCihaz;
        private FlowLayoutPanel pnlArac;
        private Label lblMarka;
        private ComboBox cmbMarka;
        private Button btnYeni;
        private Button btnDuzenle;
        private Label lblOzet;
    }
}
