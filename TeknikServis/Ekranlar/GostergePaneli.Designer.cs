namespace TeknikServis.Ekranlar
{
    partial class GostergePaneli
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            tlpKartlar = new TableLayoutPanel();
            pnlKart1 = new Panel();
            lblKayit = new Label();
            lblKayitBaslik = new Label();
            pnlSerit1 = new Panel();
            pnlKart2 = new Panel();
            lblCiro = new Label();
            lblCiroBaslik = new Label();
            lblCiroKargo = new Label();
            pnlSerit2 = new Panel();
            pnlKart3 = new Panel();
            lblSure = new Label();
            lblSureBaslik = new Label();
            pnlSerit3 = new Panel();
            pnlKart4 = new Panel();
            lblHazir = new Label();
            lblHazirBaslik = new Label();
            pnlSerit4 = new Panel();
            tlpPano = new TableLayoutPanel();
            pnlGrafik = new Panel();
            grafik = new TeknikServis.Siniflar.CubukGrafik();
            lblGrafikBaslik = new Label();
            tlpSag = new TableLayoutPanel();
            pnlTeknisyen = new Panel();
            dgvTeknisyen = new DataGridView();
            colTeknisyen = new DataGridViewTextBoxColumn();
            colAcik = new DataGridViewTextBoxColumn();
            colBiten = new DataGridViewTextBoxColumn();
            colOrt = new DataGridViewTextBoxColumn();
            lblTeknisyenBaslik = new Label();
            pnlMarka = new Panel();
            dgvMarka = new DataGridView();
            colMarka = new DataGridViewTextBoxColumn();
            colKayit = new DataGridViewTextBoxColumn();
            colPay = new DataGridViewTextBoxColumn();
            lblMarkaBaslik = new Label();
            pnlAlt = new Panel();
            lblKritik = new Label();
            lblDonem = new Label();
            btnExcel = new Button();
            tlpKartlar.SuspendLayout();
            pnlKart1.SuspendLayout();
            pnlKart2.SuspendLayout();
            pnlKart3.SuspendLayout();
            pnlKart4.SuspendLayout();
            tlpPano.SuspendLayout();
            pnlGrafik.SuspendLayout();
            tlpSag.SuspendLayout();
            pnlTeknisyen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTeknisyen).BeginInit();
            pnlMarka.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMarka).BeginInit();
            pnlAlt.SuspendLayout();
            SuspendLayout();
            //
            // tlpKartlar
            //
            tlpKartlar.ColumnCount = 4;
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKartlar.Controls.Add(pnlKart1, 0, 0);
            tlpKartlar.Controls.Add(pnlKart2, 1, 0);
            tlpKartlar.Controls.Add(pnlKart3, 2, 0);
            tlpKartlar.Controls.Add(pnlKart4, 3, 0);
            tlpKartlar.Dock = DockStyle.Top;
            tlpKartlar.Name = "tlpKartlar";
            tlpKartlar.Padding = new Padding(10, 10, 10, 0);
            tlpKartlar.RowCount = 1;
            tlpKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpKartlar.Size = new Size(1000, 118);
            tlpKartlar.TabIndex = 0;
            //
            // pnlKart1
            //
            pnlKart1.Controls.Add(lblKayit);
            pnlKart1.Controls.Add(lblKayitBaslik);
            pnlKart1.Controls.Add(pnlSerit1);
            pnlKart1.Dock = DockStyle.Fill;
            pnlKart1.Margin = new Padding(6);
            pnlKart1.Name = "pnlKart1";
            pnlKart1.Tag = "yuzey";
            //
            // lblKayit
            //
            lblKayit.Dock = DockStyle.Fill;
            lblKayit.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblKayit.Name = "lblKayit";
            lblKayit.Tag = "ikon";
            lblKayit.Padding = new Padding(8, 0, 0, 0);
            lblKayit.Text = "0";
            lblKayit.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblKayitBaslik
            //
            lblKayitBaslik.Dock = DockStyle.Top;
            lblKayitBaslik.Name = "lblKayitBaslik";
            lblKayitBaslik.Padding = new Padding(10, 6, 0, 0);
            lblKayitBaslik.Size = new Size(233, 30);
            lblKayitBaslik.Tag = "soluk";
            lblKayitBaslik.Text = "Bu ay kayıt";
            //
            // pnlSerit1
            //
            pnlSerit1.Dock = DockStyle.Top;
            pnlSerit1.Name = "pnlSerit1";
            pnlSerit1.Size = new Size(233, 3);
            pnlSerit1.Tag = "serit";
            //
            // pnlKart2
            //
            pnlKart2.Controls.Add(lblCiro);
            pnlKart2.Controls.Add(lblCiroBaslik);
            pnlKart2.Controls.Add(lblCiroKargo);
            pnlKart2.Controls.Add(pnlSerit2);
            pnlKart2.Dock = DockStyle.Fill;
            pnlKart2.Margin = new Padding(6);
            pnlKart2.Name = "pnlKart2";
            pnlKart2.Tag = "yuzey";
            pnlKart2.Resize += pnlKart2_Resize;
            //
            // lblCiro
            //
            lblCiro.Dock = DockStyle.Fill;
            lblCiro.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblCiro.Name = "lblCiro";
            lblCiro.Tag = "ikon";
            lblCiro.Padding = new Padding(8, 0, 0, 0);
            lblCiro.Text = "0 ₺";
            lblCiro.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblCiroBaslik
            //
            lblCiroBaslik.Dock = DockStyle.Top;
            lblCiroBaslik.Name = "lblCiroBaslik";
            lblCiroBaslik.Padding = new Padding(10, 6, 0, 0);
            lblCiroBaslik.Size = new Size(233, 30);
            lblCiroBaslik.Tag = "soluk";
            lblCiroBaslik.Text = "Bu ay ciro";
            //
            // lblCiroKargo
            //
            lblCiroKargo.Dock = DockStyle.Bottom;
            lblCiroKargo.Name = "lblCiroKargo";
            lblCiroKargo.Padding = new Padding(10, 0, 0, 4);
            lblCiroKargo.Size = new Size(233, 24);
            lblCiroKargo.Tag = "soluk";
            lblCiroKargo.Text = "Kargo: 0 ₺";
            //
            // pnlSerit2
            //
            pnlSerit2.Dock = DockStyle.Top;
            pnlSerit2.Name = "pnlSerit2";
            pnlSerit2.Size = new Size(233, 3);
            pnlSerit2.Tag = "serit";
            //
            // pnlKart3
            //
            pnlKart3.Controls.Add(lblSure);
            pnlKart3.Controls.Add(lblSureBaslik);
            pnlKart3.Controls.Add(pnlSerit3);
            pnlKart3.Dock = DockStyle.Fill;
            pnlKart3.Margin = new Padding(6);
            pnlKart3.Name = "pnlKart3";
            pnlKart3.Tag = "yuzey";
            //
            // lblSure
            //
            lblSure.Dock = DockStyle.Fill;
            lblSure.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblSure.Name = "lblSure";
            lblSure.Tag = "ikon";
            lblSure.Padding = new Padding(8, 0, 0, 0);
            lblSure.Text = "—";
            lblSure.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblSureBaslik
            //
            lblSureBaslik.Dock = DockStyle.Top;
            lblSureBaslik.Name = "lblSureBaslik";
            lblSureBaslik.Padding = new Padding(10, 6, 0, 0);
            lblSureBaslik.Size = new Size(233, 30);
            lblSureBaslik.Tag = "soluk";
            lblSureBaslik.Text = "Ort. tamir süresi";
            //
            // pnlSerit3
            //
            pnlSerit3.Dock = DockStyle.Top;
            pnlSerit3.Name = "pnlSerit3";
            pnlSerit3.Size = new Size(233, 3);
            pnlSerit3.Tag = "serit";
            //
            // pnlKart4
            //
            pnlKart4.Controls.Add(lblHazir);
            pnlKart4.Controls.Add(lblHazirBaslik);
            pnlKart4.Controls.Add(pnlSerit4);
            pnlKart4.Dock = DockStyle.Fill;
            pnlKart4.Margin = new Padding(6);
            pnlKart4.Name = "pnlKart4";
            pnlKart4.Tag = "yuzey";
            //
            // lblHazir
            //
            lblHazir.Dock = DockStyle.Fill;
            lblHazir.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblHazir.Name = "lblHazir";
            lblHazir.Tag = "ikon";
            lblHazir.Padding = new Padding(8, 0, 0, 0);
            lblHazir.Text = "0";
            lblHazir.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblHazirBaslik
            //
            lblHazirBaslik.Dock = DockStyle.Top;
            lblHazirBaslik.Name = "lblHazirBaslik";
            lblHazirBaslik.Padding = new Padding(10, 6, 0, 0);
            lblHazirBaslik.Size = new Size(233, 30);
            lblHazirBaslik.Tag = "soluk";
            lblHazirBaslik.Text = "Teslime hazır";
            //
            // pnlSerit4
            //
            pnlSerit4.Dock = DockStyle.Top;
            pnlSerit4.Name = "pnlSerit4";
            pnlSerit4.Size = new Size(233, 3);
            pnlSerit4.Tag = "serit";
            //
            // tlpPano
            //
            tlpPano.ColumnCount = 2;
            tlpPano.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPano.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 410F));
            tlpPano.Controls.Add(pnlGrafik, 0, 0);
            tlpPano.Controls.Add(tlpSag, 1, 0);
            tlpPano.Dock = DockStyle.Fill;
            tlpPano.Name = "tlpPano";
            tlpPano.Padding = new Padding(10, 0, 10, 0);
            tlpPano.RowCount = 1;
            tlpPano.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPano.TabIndex = 1;
            //
            // pnlGrafik
            //
            pnlGrafik.Controls.Add(grafik);
            pnlGrafik.Controls.Add(lblGrafikBaslik);
            pnlGrafik.Dock = DockStyle.Fill;
            pnlGrafik.Margin = new Padding(6);
            pnlGrafik.Name = "pnlGrafik";
            pnlGrafik.Padding = new Padding(12, 8, 12, 8);
            pnlGrafik.Tag = "yuzey";
            //
            // grafik
            //
            grafik.Dock = DockStyle.Fill;
            grafik.Name = "grafik";
            grafik.Tag = "yuzey";
            //
            // lblGrafikBaslik
            //
            lblGrafikBaslik.Dock = DockStyle.Top;
            lblGrafikBaslik.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblGrafikBaslik.Name = "lblGrafikBaslik";
            lblGrafikBaslik.Size = new Size(540, 30);
            lblGrafikBaslik.Text = "Son 6 ay ciro";
            //
            // tlpSag
            //
            tlpSag.ColumnCount = 1;
            tlpSag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSag.Controls.Add(pnlTeknisyen, 0, 0);
            tlpSag.Controls.Add(pnlMarka, 0, 1);
            tlpSag.Dock = DockStyle.Fill;
            tlpSag.Margin = new Padding(0);
            tlpSag.Name = "tlpSag";
            tlpSag.RowCount = 2;
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            //
            // pnlTeknisyen
            //
            pnlTeknisyen.Controls.Add(dgvTeknisyen);
            pnlTeknisyen.Controls.Add(lblTeknisyenBaslik);
            pnlTeknisyen.Dock = DockStyle.Fill;
            pnlTeknisyen.Margin = new Padding(6);
            pnlTeknisyen.Name = "pnlTeknisyen";
            pnlTeknisyen.Padding = new Padding(10, 8, 10, 8);
            pnlTeknisyen.Tag = "yuzey";
            //
            // dgvTeknisyen
            //
            dgvTeknisyen.ColumnHeadersHeight = 30;
            dgvTeknisyen.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTeknisyen.Columns.AddRange(new DataGridViewColumn[] { colTeknisyen, colAcik, colBiten, colOrt });
            dgvTeknisyen.Dock = DockStyle.Fill;
            dgvTeknisyen.Name = "dgvTeknisyen";
            dgvTeknisyen.RowTemplate.Height = 28;
            dgvTeknisyen.RowTemplate.MinimumHeight = 28;
            dgvTeknisyen.TabStop = false;
            //
            // colTeknisyen
            //
            colTeknisyen.FillWeight = 180F;
            colTeknisyen.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colTeknisyen.HeaderText = "Teknisyen";
            colTeknisyen.Name = "colTeknisyen";
            //
            // colAcik
            //
            colAcik.FillWeight = 70F;
            colAcik.HeaderText = "Açık";
            colAcik.Name = "colAcik";
            //
            // colBiten
            //
            colBiten.FillWeight = 105F;
            colBiten.HeaderText = "Bu ay biten";
            colBiten.Name = "colBiten";
            //
            // colOrt
            //
            colOrt.FillWeight = 85F;
            colOrt.HeaderText = "Ort. gün";
            colOrt.Name = "colOrt";
            //
            // lblTeknisyenBaslik
            //
            lblTeknisyenBaslik.Dock = DockStyle.Top;
            lblTeknisyenBaslik.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblTeknisyenBaslik.Name = "lblTeknisyenBaslik";
            lblTeknisyenBaslik.Size = new Size(378, 28);
            lblTeknisyenBaslik.Text = "Teknisyen başına iş";
            //
            // pnlMarka
            //
            pnlMarka.Controls.Add(dgvMarka);
            pnlMarka.Controls.Add(lblMarkaBaslik);
            pnlMarka.Dock = DockStyle.Fill;
            pnlMarka.Margin = new Padding(6);
            pnlMarka.Name = "pnlMarka";
            pnlMarka.Padding = new Padding(10, 8, 10, 8);
            pnlMarka.Tag = "yuzey";
            //
            // dgvMarka
            //
            dgvMarka.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMarka.ColumnHeadersHeight = 30;
            dgvMarka.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMarka.Columns.AddRange(new DataGridViewColumn[] { colMarka, colKayit, colPay });
            dgvMarka.Dock = DockStyle.Fill;
            dgvMarka.Name = "dgvMarka";
            dgvMarka.RowTemplate.Height = 28;
            dgvMarka.TabStop = false;
            //
            // colMarka
            //
            colMarka.FillWeight = 220F;
            colMarka.HeaderText = "Marka";
            colMarka.Name = "colMarka";
            //
            // colKayit
            //
            colKayit.FillWeight = 80F;
            colKayit.HeaderText = "Kayıt";
            colKayit.Name = "colKayit";
            //
            // colPay
            //
            colPay.FillWeight = 80F;
            colPay.HeaderText = "Pay";
            colPay.Name = "colPay";
            //
            // lblMarkaBaslik
            //
            lblMarkaBaslik.Dock = DockStyle.Top;
            lblMarkaBaslik.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblMarkaBaslik.Name = "lblMarkaBaslik";
            lblMarkaBaslik.Size = new Size(378, 28);
            lblMarkaBaslik.Text = "En çok gelen marka";
            //
            // pnlAlt
            //
            pnlAlt.Controls.Add(lblKritik);
            pnlAlt.Controls.Add(lblDonem);
            pnlAlt.Controls.Add(btnExcel);
            pnlAlt.Dock = DockStyle.Bottom;
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Padding = new Padding(16, 8, 16, 8);
            pnlAlt.Size = new Size(1000, 50);
            pnlAlt.TabIndex = 2;
            //
            // lblKritik
            //
            lblKritik.Dock = DockStyle.Fill;
            lblKritik.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblKritik.Name = "lblKritik";
            lblKritik.Text = "Kritik stok";
            lblKritik.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblDonem
            //
            lblDonem.Dock = DockStyle.Right;
            lblDonem.Name = "lblDonem";
            lblDonem.Size = new Size(300, 34);
            lblDonem.Tag = "soluk";
            lblDonem.Text = "Dönem";
            lblDonem.TextAlign = ContentAlignment.MiddleCenter;
            //
            // btnExcel
            //
            btnExcel.Dock = DockStyle.Right;
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(130, 34);
            btnExcel.TabIndex = 0;
            btnExcel.Tag = "vurgu";
            btnExcel.Text = "Excel'e aktar";
            btnExcel.Click += btnExcel_Click;
            //
            // GostergePaneli
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoScrollMinSize = new Size(720, 520);
            Controls.Add(tlpPano);
            Controls.Add(pnlAlt);
            Controls.Add(tlpKartlar);
            Font = new Font("Segoe UI", 10F);
            Name = "GostergePaneli";
            Size = new Size(1000, 680);
            Load += GostergePaneli_Load;
            tlpKartlar.ResumeLayout(false);
            pnlKart1.ResumeLayout(false);
            pnlKart2.ResumeLayout(false);
            pnlKart3.ResumeLayout(false);
            pnlKart4.ResumeLayout(false);
            tlpPano.ResumeLayout(false);
            pnlGrafik.ResumeLayout(false);
            tlpSag.ResumeLayout(false);
            pnlTeknisyen.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTeknisyen).EndInit();
            pnlMarka.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMarka).EndInit();
            pnlAlt.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpKartlar;
        private Panel pnlKart1;
        private Label lblKayit;
        private Label lblKayitBaslik;
        private Panel pnlSerit1;
        private Panel pnlKart2;
        private Label lblCiro;
        private Label lblCiroBaslik;
        private Label lblCiroKargo;
        private Panel pnlSerit2;
        private Panel pnlKart3;
        private Label lblSure;
        private Label lblSureBaslik;
        private Panel pnlSerit3;
        private Panel pnlKart4;
        private Label lblHazir;
        private Label lblHazirBaslik;
        private Panel pnlSerit4;
        private TableLayoutPanel tlpPano;
        private Panel pnlGrafik;
        private TeknikServis.Siniflar.CubukGrafik grafik;
        private Label lblGrafikBaslik;
        private TableLayoutPanel tlpSag;
        private Panel pnlTeknisyen;
        private DataGridView dgvTeknisyen;
        private DataGridViewTextBoxColumn colTeknisyen;
        private DataGridViewTextBoxColumn colAcik;
        private DataGridViewTextBoxColumn colBiten;
        private DataGridViewTextBoxColumn colOrt;
        private Label lblTeknisyenBaslik;
        private Panel pnlMarka;
        private DataGridView dgvMarka;
        private DataGridViewTextBoxColumn colMarka;
        private DataGridViewTextBoxColumn colKayit;
        private DataGridViewTextBoxColumn colPay;
        private Label lblMarkaBaslik;
        private Panel pnlAlt;
        private Label lblKritik;
        private Label lblDonem;
        private Button btnExcel;
    }
}
