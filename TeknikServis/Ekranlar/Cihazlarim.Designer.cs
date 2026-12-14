namespace TeknikServis.Ekranlar
{
    partial class Cihazlarim
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ResimleriTemizle();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            pnlUst = new Panel();
            lblOzet = new Label();
            btnFisimiEkle = new Button();
            pnlKartAlani = new Panel();
            flpCihazlar = new FlowLayoutPanel();
            pnlGecmis = new Panel();
            lblGecmisBaslik = new Label();
            dgvGecmis = new DataGridView();
            pnlUst.SuspendLayout();
            pnlKartAlani.SuspendLayout();
            pnlGecmis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).BeginInit();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.Controls.Add(btnFisimiEkle);
            pnlUst.Controls.Add(lblOzet);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(1000, 56);
            //
            // lblOzet
            //
            lblOzet.AutoSize = true;
            lblOzet.Location = new Point(16, 18);
            lblOzet.Name = "lblOzet";
            lblOzet.Tag = "soluk";
            lblOzet.Text = "Aktif servis kayıtlarınız";
            //
            // btnFisimiEkle
            //
            btnFisimiEkle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnFisimiEkle.Cursor = Cursors.Hand;
            btnFisimiEkle.Location = new Point(844, 12);
            btnFisimiEkle.Name = "btnFisimiEkle";
            btnFisimiEkle.Size = new Size(140, 32);
            btnFisimiEkle.TabIndex = 0;
            btnFisimiEkle.Tag = "vurgu";
            btnFisimiEkle.Text = "+ Fişimi ekle";
            btnFisimiEkle.Click += btnFisimiEkle_Click;
            //
            // pnlKartAlani
            //
            pnlKartAlani.Controls.Add(flpCihazlar);
            pnlKartAlani.Dock = DockStyle.Fill;
            pnlKartAlani.Location = new Point(0, 56);
            pnlKartAlani.Name = "pnlKartAlani";
            pnlKartAlani.Padding = new Padding(16, 4, 16, 8);
            pnlKartAlani.Size = new Size(1000, 384);
            //
            // flpCihazlar
            //
            flpCihazlar.AutoScroll = true;
            flpCihazlar.Dock = DockStyle.Fill;
            flpCihazlar.Location = new Point(16, 4);
            flpCihazlar.Name = "flpCihazlar";
            flpCihazlar.Size = new Size(968, 372);
            flpCihazlar.TabIndex = 1;
            //
            // pnlGecmis
            //
            pnlGecmis.Controls.Add(dgvGecmis);
            pnlGecmis.Controls.Add(lblGecmisBaslik);
            pnlGecmis.Dock = DockStyle.Bottom;
            pnlGecmis.Location = new Point(0, 440);
            pnlGecmis.Name = "pnlGecmis";
            pnlGecmis.Padding = new Padding(16, 8, 16, 14);
            pnlGecmis.Size = new Size(1000, 240);
            //
            // lblGecmisBaslik
            //
            lblGecmisBaslik.Dock = DockStyle.Top;
            lblGecmisBaslik.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblGecmisBaslik.Location = new Point(16, 8);
            lblGecmisBaslik.Name = "lblGecmisBaslik";
            lblGecmisBaslik.Size = new Size(968, 28);
            lblGecmisBaslik.Text = "Geçmiş tamirler";
            //
            // dgvGecmis
            //
            dgvGecmis.ColumnHeadersHeight = 32;
            dgvGecmis.Dock = DockStyle.Fill;
            dgvGecmis.Location = new Point(16, 36);
            dgvGecmis.Name = "dgvGecmis";
            dgvGecmis.RowTemplate.Height = 32;
            dgvGecmis.Size = new Size(968, 190);
            dgvGecmis.TabIndex = 2;
            dgvGecmis.CellDoubleClick += dgvGecmis_CellDoubleClick;
            //
            // Cihazlarim
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlKartAlani);
            Controls.Add(pnlGecmis);
            Controls.Add(pnlUst);
            Font = new Font("Segoe UI", 10F);
            Name = "Cihazlarim";
            Size = new Size(1000, 680);
            Load += Cihazlarim_Load;
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlKartAlani.ResumeLayout(false);
            pnlGecmis.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private Label lblOzet;
        private Button btnFisimiEkle;
        private Panel pnlKartAlani;
        private FlowLayoutPanel flpCihazlar;
        private Panel pnlGecmis;
        private Label lblGecmisBaslik;
        private DataGridView dgvGecmis;
    }
}
