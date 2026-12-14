namespace TeknikServis.Formlar
{
    partial class Acilis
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
            lblIkon = new Label();
            lblUrun = new Label();
            lblAlt = new Label();
            cubukYukleniyor = new ProgressBar();
            lblDurum = new Label();
            pnlSerit = new Panel();
            SuspendLayout();
            //
            // pnlSerit
            //
            pnlSerit.Dock = DockStyle.Top;
            pnlSerit.Location = new Point(0, 0);
            pnlSerit.Name = "pnlSerit";
            pnlSerit.Size = new Size(520, 5);
            pnlSerit.TabIndex = 0;
            pnlSerit.Tag = "serit";
            //
            // lblIkon
            //
            lblIkon.Font = new Font("Segoe MDL2 Assets", 36F);
            lblIkon.Location = new Point(40, 60);
            lblIkon.Name = "lblIkon";
            lblIkon.Size = new Size(80, 80);
            lblIkon.TabIndex = 1;
            lblIkon.Tag = "ikon";
            lblIkon.Text = "";
            lblIkon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblUrun
            //
            lblUrun.AutoSize = true;
            lblUrun.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
            lblUrun.Location = new Point(130, 62);
            lblUrun.Name = "lblUrun";
            lblUrun.TabIndex = 2;
            lblUrun.Text = "TeknikServis Pro";
            //
            // lblAlt
            //
            lblAlt.AutoSize = true;
            lblAlt.Font = new Font("Segoe UI", 11F);
            lblAlt.Location = new Point(134, 110);
            lblAlt.Name = "lblAlt";
            lblAlt.TabIndex = 3;
            lblAlt.Tag = "soluk";
            lblAlt.Text = "Teknik servis ürün takip otomasyonu";
            //
            // cubukYukleniyor
            //
            cubukYukleniyor.Location = new Point(40, 200);
            cubukYukleniyor.MarqueeAnimationSpeed = 25;
            cubukYukleniyor.Name = "cubukYukleniyor";
            cubukYukleniyor.Size = new Size(440, 8);
            cubukYukleniyor.Style = ProgressBarStyle.Marquee;
            cubukYukleniyor.TabIndex = 4;
            //
            // lblDurum
            //
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(40, 220);
            lblDurum.Name = "lblDurum";
            lblDurum.TabIndex = 5;
            lblDurum.Tag = "soluk";
            lblDurum.Text = "Yükleniyor…";
            //
            // Acilis
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 290);
            Controls.Add(lblDurum);
            Controls.Add(cubukYukleniyor);
            Controls.Add(lblAlt);
            Controls.Add(lblUrun);
            Controls.Add(lblIkon);
            Controls.Add(pnlSerit);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Acilis";
            ShowInTaskbar = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TeknikServis Pro";
            Shown += Acilis_Shown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIkon;
        private Label lblUrun;
        private Label lblAlt;
        private ProgressBar cubukYukleniyor;
        private Label lblDurum;
        private Panel pnlSerit;
    }
}
