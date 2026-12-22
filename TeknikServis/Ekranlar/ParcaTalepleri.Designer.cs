namespace TeknikServis.Ekranlar
{
    partial class ParcaTalepleri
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
            pnlUst = new Panel();
            lblOzet = new Label();
            btnDetay = new Button();
            btnTedarikYok = new Button();
            btnSiparisEt = new Button();
            btnParcaVer = new Button();
            pnlTablo = new Panel();
            dgvTalepler = new DataGridView();
            pnlAlt = new Panel();
            lblBilgi = new Label();
            pnlUst.SuspendLayout();
            pnlTablo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTalepler).BeginInit();
            pnlAlt.SuspendLayout();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.Controls.Add(btnParcaVer);
            pnlUst.Controls.Add(btnSiparisEt);
            pnlUst.Controls.Add(btnTedarikYok);
            pnlUst.Controls.Add(btnDetay);
            pnlUst.Controls.Add(lblOzet);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(1000, 60);
            //
            // lblOzet
            //
            lblOzet.AutoSize = true;
            lblOzet.Location = new Point(16, 20);
            lblOzet.Name = "lblOzet";
            lblOzet.Tag = "soluk";
            lblOzet.Text = "Bekleyen parça talepleri · çift tık: Servis Detayı";
            //
            // btnDetay
            //
            btnDetay.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDetay.Cursor = Cursors.Hand;
            btnDetay.Location = new Point(622, 14);
            btnDetay.Name = "btnDetay";
            btnDetay.Size = new Size(104, 32);
            btnDetay.TabIndex = 0;
            btnDetay.Text = "Detayı aç";
            btnDetay.Click += btnDetay_Click;
            //
            // btnSiparisEt
            //
            btnSiparisEt.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSiparisEt.Cursor = Cursors.Hand;
            btnSiparisEt.Location = new Point(734, 14);
            btnSiparisEt.Name = "btnSiparisEt";
            btnSiparisEt.Size = new Size(116, 32);
            btnSiparisEt.TabIndex = 1;
            btnSiparisEt.Text = "Sipariş et";
            btnSiparisEt.Click += btnSiparisEt_Click;
            //
            // btnParcaVer
            //
            btnParcaVer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnParcaVer.Cursor = Cursors.Hand;
            btnParcaVer.Location = new Point(858, 14);
            btnParcaVer.Name = "btnParcaVer";
            btnParcaVer.Size = new Size(126, 32);
            btnParcaVer.TabIndex = 2;
            btnParcaVer.Tag = "vurgu";
            btnParcaVer.Text = "Parçayı ver";
            btnParcaVer.Click += btnParcaVer_Click;
            //
            // btnTedarikYok
            //
            btnTedarikYok.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTedarikYok.Cursor = Cursors.Hand;
            btnTedarikYok.Location = new Point(470, 14);
            btnTedarikYok.Name = "btnTedarikYok";
            btnTedarikYok.Size = new Size(144, 32);
            btnTedarikYok.TabIndex = 4;
            btnTedarikYok.Text = "Tedarik edilemiyor";
            btnTedarikYok.Click += btnTedarikYok_Click;
            //
            // pnlTablo
            //
            pnlTablo.Controls.Add(dgvTalepler);
            pnlTablo.Dock = DockStyle.Fill;
            pnlTablo.Location = new Point(0, 60);
            pnlTablo.Name = "pnlTablo";
            pnlTablo.Padding = new Padding(16, 4, 16, 4);
            pnlTablo.Size = new Size(1000, 584);
            //
            // dgvTalepler
            //
            dgvTalepler.ColumnHeadersHeight = 34;
            dgvTalepler.Dock = DockStyle.Fill;
            dgvTalepler.Location = new Point(16, 4);
            dgvTalepler.Name = "dgvTalepler";
            dgvTalepler.RowTemplate.Height = 36;
            dgvTalepler.Size = new Size(968, 576);
            dgvTalepler.TabIndex = 3;
            dgvTalepler.CellDoubleClick += dgvTalepler_CellDoubleClick;
            dgvTalepler.CellFormatting += dgvTalepler_CellFormatting;
            dgvTalepler.SelectionChanged += dgvTalepler_SelectionChanged;
            //
            // pnlAlt
            //
            pnlAlt.Controls.Add(lblBilgi);
            pnlAlt.Dock = DockStyle.Bottom;
            pnlAlt.Location = new Point(0, 644);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Size = new Size(1000, 36);
            //
            // lblBilgi
            //
            lblBilgi.AutoSize = true;
            lblBilgi.Font = new Font("Segoe UI", 9F);
            lblBilgi.Location = new Point(16, 10);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Tag = "soluk";
            lblBilgi.Text = "Seçili talep için stok yeterliyse 'Parçayı ver', değilse 'Sipariş et' kullanın. Çift tık: Servis Detayı.";
            //
            // ParcaTalepleri
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlTablo);
            Controls.Add(pnlAlt);
            Controls.Add(pnlUst);
            Font = new Font("Segoe UI", 10F);
            Name = "ParcaTalepleri";
            Size = new Size(1000, 680);
            Load += ParcaTalepleri_Load;
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlTablo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTalepler).EndInit();
            pnlAlt.ResumeLayout(false);
            pnlAlt.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private Label lblOzet;
        private Button btnDetay;
        private Button btnTedarikYok;
        private Button btnSiparisEt;
        private Button btnParcaVer;
        private Panel pnlTablo;
        private DataGridView dgvTalepler;
        private Panel pnlAlt;
        private Label lblBilgi;
    }
}
