namespace TeknikServis.Formlar
{
    partial class AnaForm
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
            pnlMenu = new Panel();
            flpMenu = new FlowLayoutPanel();
            pnlCizgi = new Panel();
            pnlAlt = new Panel();
            btnCikis = new Button();
            btnTema = new Button();
            pnlProfil = new Panel();
            lblAvatar = new Label();
            lblAd = new Label();
            lblRol = new Label();
            pnlUst = new Panel();
            lblEkranBaslik = new Label();
            lblTarih = new Label();
            pnlSerit = new Panel();
            pnlIcerik = new Panel();
            pnlMenu.SuspendLayout();
            pnlAlt.SuspendLayout();
            pnlProfil.SuspendLayout();
            pnlUst.SuspendLayout();
            SuspendLayout();
            //
            // pnlMenu
            //
            pnlMenu.Controls.Add(flpMenu);
            pnlMenu.Controls.Add(pnlCizgi);
            pnlMenu.Controls.Add(pnlAlt);
            pnlMenu.Controls.Add(pnlProfil);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(240, 760);
            pnlMenu.TabIndex = 0;
            pnlMenu.Tag = "menu";
            //
            // flpMenu
            //
            flpMenu.AutoScroll = true;
            flpMenu.Dock = DockStyle.Fill;
            flpMenu.FlowDirection = FlowDirection.TopDown;
            flpMenu.Name = "flpMenu";
            flpMenu.Padding = new Padding(0, 8, 0, 0);
            flpMenu.TabIndex = 1;
            flpMenu.WrapContents = false;
            //
            // pnlCizgi
            //
            pnlCizgi.Dock = DockStyle.Top;
            pnlCizgi.Name = "pnlCizgi";
            pnlCizgi.Size = new Size(240, 1);
            pnlCizgi.Tag = "serit";
            //
            // pnlAlt
            //
            pnlAlt.Controls.Add(btnCikis);
            pnlAlt.Controls.Add(btnTema);
            pnlAlt.Dock = DockStyle.Bottom;
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Size = new Size(240, 104);
            pnlAlt.TabIndex = 2;
            //
            // btnTema
            //
            btnTema.Location = new Point(0, 6);
            btnTema.Name = "btnTema";
            btnTema.Padding = new Padding(52, 0, 0, 0);
            btnTema.Size = new Size(240, 46);
            btnTema.TabIndex = 0;
            btnTema.Text = "Koyu tema";
            btnTema.TextAlign = ContentAlignment.MiddleLeft;
            btnTema.Click += btnTema_Click;
            //
            // btnCikis
            //
            btnCikis.Location = new Point(0, 54);
            btnCikis.Name = "btnCikis";
            btnCikis.Padding = new Padding(52, 0, 0, 0);
            btnCikis.Size = new Size(240, 46);
            btnCikis.TabIndex = 1;
            btnCikis.Text = "Çıkış";
            btnCikis.TextAlign = ContentAlignment.MiddleLeft;
            btnCikis.Click += btnCikis_Click;
            //
            // pnlProfil
            //
            pnlProfil.Controls.Add(lblRol);
            pnlProfil.Controls.Add(lblAd);
            pnlProfil.Controls.Add(lblAvatar);
            pnlProfil.Dock = DockStyle.Top;
            pnlProfil.Name = "pnlProfil";
            pnlProfil.Size = new Size(240, 166);
            pnlProfil.TabIndex = 0;
            //
            // lblAvatar
            //
            lblAvatar.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            lblAvatar.ForeColor = Color.White;
            lblAvatar.BackColor = Color.FromArgb(37, 99, 235);
            lblAvatar.Location = new Point(84, 18);
            lblAvatar.Name = "lblAvatar";
            lblAvatar.Size = new Size(72, 72);
            lblAvatar.Tag = "sabit";
            lblAvatar.Text = "AY";
            lblAvatar.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblAd
            //
            lblAd.AutoEllipsis = true;
            lblAd.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblAd.Location = new Point(0, 100);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(240, 26);
            lblAd.Text = "Ad Soyad";
            lblAd.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblRol
            //
            lblRol.Location = new Point(0, 126);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(240, 22);
            lblRol.Tag = "soluk";
            lblRol.Text = "Rol";
            lblRol.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pnlUst
            //
            pnlUst.Controls.Add(lblEkranBaslik);
            pnlUst.Controls.Add(lblTarih);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Name = "pnlUst";
            pnlUst.Padding = new Padding(20, 0, 20, 0);
            pnlUst.Size = new Size(1040, 56);
            pnlUst.TabIndex = 1;
            pnlUst.Tag = "bar";
            //
            // lblEkranBaslik
            //
            lblEkranBaslik.Dock = DockStyle.Fill;
            lblEkranBaslik.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblEkranBaslik.Name = "lblEkranBaslik";
            lblEkranBaslik.Tag = "bar";
            lblEkranBaslik.Text = "Ekran";
            lblEkranBaslik.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblTarih
            //
            lblTarih.Dock = DockStyle.Right;
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(200, 56);
            lblTarih.Tag = "soluk";
            lblTarih.Text = "01.01.2026";
            lblTarih.TextAlign = ContentAlignment.MiddleRight;
            //
            // pnlSerit
            //
            pnlSerit.Dock = DockStyle.Top;
            pnlSerit.Name = "pnlSerit";
            pnlSerit.Size = new Size(1040, 3);
            pnlSerit.Tag = "serit";
            //
            // pnlIcerik
            //
            pnlIcerik.Dock = DockStyle.Fill;
            pnlIcerik.Name = "pnlIcerik";
            pnlIcerik.TabIndex = 2;
            //
            // AnaForm
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 760);
            Controls.Add(pnlIcerik);
            Controls.Add(pnlSerit);
            Controls.Add(pnlUst);
            Controls.Add(pnlMenu);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1000, 600);
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TeknikServis Pro";
            Load += AnaForm_Load;
            pnlMenu.ResumeLayout(false);
            pnlAlt.ResumeLayout(false);
            pnlProfil.ResumeLayout(false);
            pnlUst.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private FlowLayoutPanel flpMenu;
        private Panel pnlCizgi;
        private Panel pnlAlt;
        private Button btnTema;
        private Button btnCikis;
        private Panel pnlProfil;
        private Label lblAvatar;
        private Label lblAd;
        private Label lblRol;
        private Panel pnlUst;
        private Label lblEkranBaslik;
        private Label lblTarih;
        private Panel pnlSerit;
        private Panel pnlIcerik;
    }
}
