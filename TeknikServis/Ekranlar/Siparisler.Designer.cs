namespace TeknikServis.Ekranlar
{
    partial class Siparisler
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
            btnGeldi = new Button();
            pnlTablo = new Panel();
            dgvSiparisler = new DataGridView();
            pnlAlt = new Panel();
            lblBilgi = new Label();
            pnlUst.SuspendLayout();
            pnlTablo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSiparisler).BeginInit();
            pnlAlt.SuspendLayout();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.Controls.Add(btnGeldi);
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
            lblOzet.Text = "Tedarikçiden beklenen siparişler · çift tık: Servis Detayı";
            //
            // btnDetay
            //
            btnDetay.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDetay.Cursor = Cursors.Hand;
            btnDetay.Location = new Point(734, 14);
            btnDetay.Name = "btnDetay";
            btnDetay.Size = new Size(110, 32);
            btnDetay.TabIndex = 0;
            btnDetay.Text = "Detayı aç";
            btnDetay.Click += btnDetay_Click;
            //
            // btnGeldi
            //
            btnGeldi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGeldi.Cursor = Cursors.Hand;
            btnGeldi.Location = new Point(852, 14);
            btnGeldi.Name = "btnGeldi";
            btnGeldi.Size = new Size(132, 32);
            btnGeldi.TabIndex = 1;
            btnGeldi.Tag = "vurgu";
            btnGeldi.Text = "Geldi";
            btnGeldi.Click += btnGeldi_Click;
            //
            // btnTedarikYok
            //
            btnTedarikYok.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTedarikYok.Cursor = Cursors.Hand;
            btnTedarikYok.Location = new Point(582, 14);
            btnTedarikYok.Name = "btnTedarikYok";
            btnTedarikYok.Size = new Size(144, 32);
            btnTedarikYok.TabIndex = 4;
            btnTedarikYok.Text = "Tedarik edilemiyor";
            btnTedarikYok.Click += btnTedarikYok_Click;
            //
            // pnlTablo
            //
            pnlTablo.Controls.Add(dgvSiparisler);
            pnlTablo.Dock = DockStyle.Fill;
            pnlTablo.Location = new Point(0, 60);
            pnlTablo.Name = "pnlTablo";
            pnlTablo.Padding = new Padding(16, 4, 16, 4);
            pnlTablo.Size = new Size(1000, 584);
            //
            // dgvSiparisler
            //
            dgvSiparisler.ColumnHeadersHeight = 34;
            dgvSiparisler.Dock = DockStyle.Fill;
            dgvSiparisler.Location = new Point(16, 4);
            dgvSiparisler.Name = "dgvSiparisler";
            dgvSiparisler.RowTemplate.Height = 36;
            dgvSiparisler.Size = new Size(968, 576);
            dgvSiparisler.TabIndex = 2;
            dgvSiparisler.CellDoubleClick += dgvSiparisler_CellDoubleClick;
            dgvSiparisler.SelectionChanged += dgvSiparisler_SelectionChanged;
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
            lblBilgi.Text = "'Geldi' seçildiğinde parça stoğa girer, talep Verildi olur ve servis kaydı Tamirde durumuna geçer.";
            //
            // Siparisler
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlTablo);
            Controls.Add(pnlAlt);
            Controls.Add(pnlUst);
            Font = new Font("Segoe UI", 10F);
            Name = "Siparisler";
            Size = new Size(1000, 680);
            Load += Siparisler_Load;
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlTablo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSiparisler).EndInit();
            pnlAlt.ResumeLayout(false);
            pnlAlt.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private Label lblOzet;
        private Button btnDetay;
        private Button btnTedarikYok;
        private Button btnGeldi;
        private Panel pnlTablo;
        private DataGridView dgvSiparisler;
        private Panel pnlAlt;
        private Label lblBilgi;
    }
}
