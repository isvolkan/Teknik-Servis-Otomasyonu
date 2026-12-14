namespace TeknikServis.Ekranlar
{
    partial class BildirimlerEkrani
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
            btnTumunuOku = new Button();
            pnlTablo = new Panel();
            dgvBildirimler = new DataGridView();
            pnlAlt = new Panel();
            lblBilgi = new Label();
            pnlUst.SuspendLayout();
            pnlTablo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBildirimler).BeginInit();
            pnlAlt.SuspendLayout();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.Controls.Add(btnTumunuOku);
            pnlUst.Controls.Add(lblOzet);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(1000, 58);
            //
            // lblOzet
            //
            lblOzet.AutoSize = true;
            lblOzet.Location = new Point(16, 19);
            lblOzet.Name = "lblOzet";
            lblOzet.Tag = "soluk";
            lblOzet.Text = "Bildirimleriniz";
            //
            // btnTumunuOku
            //
            btnTumunuOku.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTumunuOku.Cursor = Cursors.Hand;
            btnTumunuOku.Location = new Point(804, 13);
            btnTumunuOku.Name = "btnTumunuOku";
            btnTumunuOku.Size = new Size(180, 32);
            btnTumunuOku.TabIndex = 0;
            btnTumunuOku.Text = "Tümünü okundu yap";
            btnTumunuOku.Click += btnTumunuOku_Click;
            //
            // pnlTablo
            //
            pnlTablo.Controls.Add(dgvBildirimler);
            pnlTablo.Dock = DockStyle.Fill;
            pnlTablo.Location = new Point(0, 58);
            pnlTablo.Name = "pnlTablo";
            pnlTablo.Padding = new Padding(16, 4, 16, 4);
            pnlTablo.Size = new Size(1000, 586);
            //
            // dgvBildirimler
            //
            dgvBildirimler.ColumnHeadersHeight = 34;
            dgvBildirimler.Cursor = Cursors.Hand;
            dgvBildirimler.Dock = DockStyle.Fill;
            dgvBildirimler.Location = new Point(16, 4);
            dgvBildirimler.Name = "dgvBildirimler";
            dgvBildirimler.RowTemplate.Height = 40;
            dgvBildirimler.Size = new Size(968, 578);
            dgvBildirimler.TabIndex = 1;
            dgvBildirimler.CellClick += dgvBildirimler_CellClick;
            dgvBildirimler.CellFormatting += dgvBildirimler_CellFormatting;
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
            lblBilgi.Text = "Kalın satırlar okunmamış bildirimlerdir · tıklayınca okundu işaretlenir ve Servis Detayı açılır.";
            //
            // BildirimlerEkrani
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlTablo);
            Controls.Add(pnlAlt);
            Controls.Add(pnlUst);
            Font = new Font("Segoe UI", 10F);
            Name = "BildirimlerEkrani";
            Size = new Size(1000, 680);
            Load += BildirimlerEkrani_Load;
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlTablo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBildirimler).EndInit();
            pnlAlt.ResumeLayout(false);
            pnlAlt.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private Label lblOzet;
        private Button btnTumunuOku;
        private Panel pnlTablo;
        private DataGridView dgvBildirimler;
        private Panel pnlAlt;
        private Label lblBilgi;
    }
}
