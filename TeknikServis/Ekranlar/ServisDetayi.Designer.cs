namespace TeknikServis.Ekranlar
{
    partial class ServisDetayi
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
            lblBaslik = new Label();
            lblFisNo = new Label();
            lblDurum = new Label();
            pnlButonlar = new Panel();
            flpButonlar = new FlowLayoutPanel();
            btnOnKontrol = new Button();
            btnSonKontrol = new Button();
            btnTeslim = new Button();
            btnTeklif = new Button();
            btnParcaIste = new Button();
            btnTamirBitti = new Button();
            btnOnayla = new Button();
            btnReddet = new Button();
            btnParcaVer = new Button();
            btnSiparis = new Button();
            btnGeldi = new Button();
            lblRolBilgi = new Label();
            pnlGovde = new Panel();
            tlpGovde = new TableLayoutPanel();
            tlpSol = new TableLayoutPanel();
            pnlCihaz = new Panel();
            lblCihazBaslik = new Label();
            picModel = new PictureBox();
            lblCihazAd = new Label();
            lblCihaz = new Label();
            lblMusteriAd = new Label();
            lblMusteri = new Label();
            lblSeriAd = new Label();
            lblSeri = new Label();
            lblTelefonAd = new Label();
            lblTelefon = new Label();
            lblGelisAd = new Label();
            lblGelis = new Label();
            lblTeknisyenAd = new Label();
            lblTeknisyen = new Label();
            lblGarantiAd = new Label();
            lblGaranti = new Label();
            lblKabulEdenAd = new Label();
            lblKabulEden = new Label();
            tlpCihazBilgi = new TableLayoutPanel();
            pnlOnKontrol = new Panel();
            lblOnKontrolBaslik = new Label();
            lblArizaAd = new Label();
            lblAriza = new Label();
            lblAksesuarAd = new Label();
            lblAksesuar = new Label();
            lblHasarAd = new Label();
            lblHasar = new Label();
            lblAciliyorAd = new Label();
            lblAciliyor = new Label();
            lblOnNotAd = new Label();
            lblOnNot = new Label();
            tlpOnKontrol = new TableLayoutPanel();
            pnlFotolar = new Panel();
            lblFotoBaslik = new Label();
            lblFotoBilgi = new Label();
            picFoto1 = new PictureBox();
            lblFoto1 = new Label();
            picFoto2 = new PictureBox();
            lblFoto2 = new Label();
            picFoto3 = new PictureBox();
            lblFoto3 = new Label();
            picFoto4 = new PictureBox();
            lblFoto4 = new Label();
            pnlTeklifler = new Panel();
            lblTeklifBaslik = new Label();
            dgvTeklifler = new DataGridView();
            lblTeklifYok = new Label();
            pnlTalepler = new Panel();
            lblTalepBaslik = new Label();
            dgvTalepler = new DataGridView();
            lblTalepYok = new Label();
            pnlOdemeler = new Panel();
            lblOdemeBaslik = new Label();
            lblUcret = new Label();
            dgvOdemeler = new DataGridView();
            lblOdemeYok = new Label();
            pnlGecmis = new Panel();
            lblGecmisBaslik = new Label();
            flpGecmis = new FlowLayoutPanel();
            pnlUst.SuspendLayout();
            pnlButonlar.SuspendLayout();
            flpButonlar.SuspendLayout();
            pnlGovde.SuspendLayout();
            tlpGovde.SuspendLayout();
            tlpSol.SuspendLayout();
            pnlCihaz.SuspendLayout();
            tlpCihazBilgi.SuspendLayout();
            pnlOnKontrol.SuspendLayout();
            tlpOnKontrol.SuspendLayout();
            pnlFotolar.SuspendLayout();
            pnlTeklifler.SuspendLayout();
            pnlTalepler.SuspendLayout();
            pnlOdemeler.SuspendLayout();
            pnlGecmis.SuspendLayout();
            flpGecmis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picModel).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picFoto1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picFoto2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picFoto3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picFoto4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTeklifler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTalepler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOdemeler).BeginInit();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.Controls.Add(lblDurum);
            pnlUst.Controls.Add(lblFisNo);
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(1000, 60);
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            lblBaslik.Location = new Point(20, 14);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "Servis detayı";
            //
            // lblFisNo
            //
            lblFisNo.AutoSize = true;
            lblFisNo.Font = new Font("Segoe UI", 11F);
            lblFisNo.Location = new Point(178, 22);
            lblFisNo.Name = "lblFisNo";
            lblFisNo.Tag = "soluk";
            lblFisNo.Text = "SRV-2026-0000";
            //
            // lblDurum
            //
            lblDurum.BackColor = Color.FromArgb(254, 240, 138);
            lblDurum.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblDurum.ForeColor = Color.FromArgb(113, 63, 18);
            lblDurum.Location = new Point(300, 20);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(130, 26);
            lblDurum.Tag = "sabit";
            lblDurum.Text = "Teklif bekliyor";
            lblDurum.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pnlButonlar
            //
            pnlButonlar.Controls.Add(flpButonlar);
            pnlButonlar.Dock = DockStyle.Bottom;
            pnlButonlar.Name = "pnlButonlar";
            pnlButonlar.Size = new Size(1000, 64);
            pnlButonlar.Tag = "yuzey";
            //
            // flpButonlar
            //
            flpButonlar.Controls.Add(btnOnKontrol);
            flpButonlar.Controls.Add(btnSonKontrol);
            flpButonlar.Controls.Add(btnTeslim);
            flpButonlar.Controls.Add(btnTeklif);
            flpButonlar.Controls.Add(btnParcaIste);
            flpButonlar.Controls.Add(btnTamirBitti);
            flpButonlar.Controls.Add(btnOnayla);
            flpButonlar.Controls.Add(btnReddet);
            flpButonlar.Controls.Add(btnParcaVer);
            flpButonlar.Controls.Add(btnSiparis);
            flpButonlar.Controls.Add(btnGeldi);
            flpButonlar.Controls.Add(lblRolBilgi);
            flpButonlar.Dock = DockStyle.Fill;
            flpButonlar.Name = "flpButonlar";
            flpButonlar.Padding = new Padding(12, 12, 12, 0);
            flpButonlar.Size = new Size(1000, 64);
            flpButonlar.Tag = "yuzey";
            flpButonlar.WrapContents = false;
            //
            // btnOnKontrol
            //
            btnOnKontrol.AutoSize = true;
            btnOnKontrol.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnOnKontrol.Margin = new Padding(0, 0, 8, 0);
            btnOnKontrol.MinimumSize = new Size(120, 38);
            btnOnKontrol.Name = "btnOnKontrol";
            btnOnKontrol.Padding = new Padding(10, 0, 10, 0);
            btnOnKontrol.TabIndex = 20;
            btnOnKontrol.Tag = "vurgu";
            btnOnKontrol.Text = "Ön kontrolü tamamla";
            btnOnKontrol.Click += btnOnKontrol_Click;
            //
            // btnSonKontrol
            //
            btnSonKontrol.AutoSize = true;
            btnSonKontrol.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSonKontrol.Margin = new Padding(0, 0, 8, 0);
            btnSonKontrol.MinimumSize = new Size(120, 38);
            btnSonKontrol.Name = "btnSonKontrol";
            btnSonKontrol.Padding = new Padding(10, 0, 10, 0);
            btnSonKontrol.TabIndex = 21;
            btnSonKontrol.Tag = "vurgu";
            btnSonKontrol.Text = "Son kontrol tamam";
            btnSonKontrol.Click += btnSonKontrol_Click;
            //
            // btnTeslim
            //
            btnTeslim.AutoSize = true;
            btnTeslim.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnTeslim.Margin = new Padding(0, 0, 8, 0);
            btnTeslim.MinimumSize = new Size(120, 38);
            btnTeslim.Name = "btnTeslim";
            btnTeslim.Padding = new Padding(10, 0, 10, 0);
            btnTeslim.TabIndex = 22;
            btnTeslim.Tag = "vurgu";
            btnTeslim.Text = "Teslim et";
            btnTeslim.Click += btnTeslim_Click;
            //
            // btnTeklif
            //
            btnTeklif.AutoSize = true;
            btnTeklif.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnTeklif.Margin = new Padding(0, 0, 8, 0);
            btnTeklif.MinimumSize = new Size(120, 38);
            btnTeklif.Name = "btnTeklif";
            btnTeklif.Padding = new Padding(10, 0, 10, 0);
            btnTeklif.TabIndex = 23;
            btnTeklif.Tag = "vurgu";
            btnTeklif.Text = "Teklif hazırla";
            btnTeklif.Click += btnTeklif_Click;
            //
            // btnParcaIste
            //
            btnParcaIste.AutoSize = true;
            btnParcaIste.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnParcaIste.Margin = new Padding(0, 0, 8, 0);
            btnParcaIste.MinimumSize = new Size(120, 38);
            btnParcaIste.Name = "btnParcaIste";
            btnParcaIste.Padding = new Padding(10, 0, 10, 0);
            btnParcaIste.TabIndex = 24;
            btnParcaIste.Tag = "vurgu";
            btnParcaIste.Text = "Parça iste";
            btnParcaIste.Click += btnParcaIste_Click;
            //
            // btnTamirBitti
            //
            btnTamirBitti.AutoSize = true;
            btnTamirBitti.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnTamirBitti.Margin = new Padding(0, 0, 8, 0);
            btnTamirBitti.MinimumSize = new Size(120, 38);
            btnTamirBitti.Name = "btnTamirBitti";
            btnTamirBitti.Padding = new Padding(10, 0, 10, 0);
            btnTamirBitti.TabIndex = 25;
            btnTamirBitti.Tag = "vurgu";
            btnTamirBitti.Text = "Tamir bitti";
            btnTamirBitti.Click += btnTamirBitti_Click;
            //
            // btnOnayla
            //
            btnOnayla.AutoSize = true;
            btnOnayla.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnOnayla.Margin = new Padding(0, 0, 8, 0);
            btnOnayla.MinimumSize = new Size(120, 38);
            btnOnayla.Name = "btnOnayla";
            btnOnayla.Padding = new Padding(10, 0, 10, 0);
            btnOnayla.TabIndex = 26;
            btnOnayla.Tag = "vurgu";
            btnOnayla.Text = "Seçeneği onayla";
            btnOnayla.Click += btnOnayla_Click;
            //
            // btnReddet
            //
            btnReddet.AutoSize = true;
            btnReddet.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnReddet.Margin = new Padding(0, 0, 8, 0);
            btnReddet.MinimumSize = new Size(120, 38);
            btnReddet.Name = "btnReddet";
            btnReddet.Padding = new Padding(10, 0, 10, 0);
            btnReddet.TabIndex = 27;
            btnReddet.Text = "Reddet";
            btnReddet.Click += btnReddet_Click;
            //
            // btnParcaVer
            //
            btnParcaVer.AutoSize = true;
            btnParcaVer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnParcaVer.Margin = new Padding(0, 0, 8, 0);
            btnParcaVer.MinimumSize = new Size(120, 38);
            btnParcaVer.Name = "btnParcaVer";
            btnParcaVer.Padding = new Padding(10, 0, 10, 0);
            btnParcaVer.TabIndex = 28;
            btnParcaVer.Tag = "vurgu";
            btnParcaVer.Text = "Parçayı ver";
            btnParcaVer.Click += btnParcaVer_Click;
            //
            // btnSiparis
            //
            btnSiparis.AutoSize = true;
            btnSiparis.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSiparis.Margin = new Padding(0, 0, 8, 0);
            btnSiparis.MinimumSize = new Size(120, 38);
            btnSiparis.Name = "btnSiparis";
            btnSiparis.Padding = new Padding(10, 0, 10, 0);
            btnSiparis.TabIndex = 29;
            btnSiparis.Tag = "vurgu";
            btnSiparis.Text = "Sipariş et";
            btnSiparis.Click += btnSiparis_Click;
            //
            // btnGeldi
            //
            btnGeldi.AutoSize = true;
            btnGeldi.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnGeldi.Margin = new Padding(0, 0, 8, 0);
            btnGeldi.MinimumSize = new Size(120, 38);
            btnGeldi.Name = "btnGeldi";
            btnGeldi.Padding = new Padding(10, 0, 10, 0);
            btnGeldi.TabIndex = 30;
            btnGeldi.Tag = "vurgu";
            btnGeldi.Text = "Geldi";
            btnGeldi.Click += btnGeldi_Click;
            //
            // lblRolBilgi
            //
            lblRolBilgi.AutoSize = true;
            lblRolBilgi.Margin = new Padding(8, 10, 0, 0);
            lblRolBilgi.Name = "lblRolBilgi";
            lblRolBilgi.Tag = "soluk";
            lblRolBilgi.Text = "Durum bilgisi";
            //
            // pnlGovde
            //
            pnlGovde.AutoScroll = true;
            pnlGovde.Controls.Add(tlpGovde);
            pnlGovde.Dock = DockStyle.Fill;
            pnlGovde.Name = "pnlGovde";
            pnlGovde.Padding = new Padding(16, 4, 16, 8);
            pnlGovde.Size = new Size(1000, 556);
            //
            // tlpGovde
            //
            tlpGovde.AutoSize = true;
            tlpGovde.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpGovde.ColumnCount = 2;
            tlpGovde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            tlpGovde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpGovde.Controls.Add(tlpSol, 0, 0);
            tlpGovde.Controls.Add(pnlGecmis, 1, 0);
            tlpGovde.Dock = DockStyle.Top;
            tlpGovde.Location = new Point(16, 4);
            tlpGovde.Name = "tlpGovde";
            tlpGovde.RowCount = 1;
            tlpGovde.RowStyles.Add(new RowStyle());
            tlpGovde.Size = new Size(951, 1012);
            //
            // tlpSol
            //
            tlpSol.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tlpSol.AutoSize = true;
            tlpSol.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpSol.ColumnCount = 1;
            tlpSol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSol.Controls.Add(pnlCihaz, 0, 0);
            tlpSol.Controls.Add(pnlOnKontrol, 0, 1);
            tlpSol.Controls.Add(pnlFotolar, 0, 2);
            tlpSol.Controls.Add(pnlTeklifler, 0, 3);
            tlpSol.Controls.Add(pnlTalepler, 0, 4);
            tlpSol.Controls.Add(pnlOdemeler, 0, 5);
            tlpSol.Margin = new Padding(0, 0, 8, 0);
            tlpSol.Name = "tlpSol";
            tlpSol.RowCount = 6;
            tlpSol.RowStyles.Add(new RowStyle());
            tlpSol.RowStyles.Add(new RowStyle());
            tlpSol.RowStyles.Add(new RowStyle());
            tlpSol.RowStyles.Add(new RowStyle());
            tlpSol.RowStyles.Add(new RowStyle());
            tlpSol.RowStyles.Add(new RowStyle());
            tlpSol.Size = new Size(592, 1012);
            //
            // pnlCihaz
            //
            pnlCihaz.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlCihaz.Controls.Add(tlpCihazBilgi);
            pnlCihaz.Controls.Add(picModel);
            pnlCihaz.Controls.Add(lblCihazBaslik);
            pnlCihaz.Margin = new Padding(0, 0, 0, 12);
            pnlCihaz.Name = "pnlCihaz";
            pnlCihaz.Size = new Size(592, 176);
            pnlCihaz.Tag = "yuzey";
            //
            // lblCihazBaslik
            //
            lblCihazBaslik.AutoSize = true;
            lblCihazBaslik.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblCihazBaslik.Location = new Point(16, 12);
            lblCihazBaslik.Name = "lblCihazBaslik";
            lblCihazBaslik.Text = "Cihaz ve müşteri";
            //
            // picModel
            //
            picModel.Location = new Point(16, 44);
            picModel.Name = "picModel";
            picModel.Size = new Size(116, 116);
            picModel.SizeMode = PictureBoxSizeMode.Zoom;
            picModel.TabStop = false;
            //
            // lblCihazAd
            //
            lblCihazAd.Dock = DockStyle.Fill;
            lblCihazAd.AutoEllipsis = true;
            lblCihazAd.TextAlign = ContentAlignment.MiddleLeft;
            lblCihazAd.Name = "lblCihazAd";
            lblCihazAd.Tag = "soluk";
            lblCihazAd.Text = "Cihaz";
            //
            // lblCihaz
            //
            lblCihaz.Dock = DockStyle.Fill;
            lblCihaz.AutoEllipsis = true;
            lblCihaz.TextAlign = ContentAlignment.MiddleLeft;
            lblCihaz.Name = "lblCihaz";
            lblCihaz.Text = "—";
            //
            // lblMusteriAd
            //
            lblMusteriAd.Dock = DockStyle.Fill;
            lblMusteriAd.AutoEllipsis = true;
            lblMusteriAd.TextAlign = ContentAlignment.MiddleLeft;
            lblMusteriAd.Name = "lblMusteriAd";
            lblMusteriAd.Tag = "soluk";
            lblMusteriAd.Text = "Müşteri";
            //
            // lblMusteri
            //
            lblMusteri.Dock = DockStyle.Fill;
            lblMusteri.AutoEllipsis = true;
            lblMusteri.TextAlign = ContentAlignment.MiddleLeft;
            lblMusteri.Name = "lblMusteri";
            lblMusteri.Text = "—";
            //
            // lblSeriAd
            //
            lblSeriAd.Dock = DockStyle.Fill;
            lblSeriAd.AutoEllipsis = true;
            lblSeriAd.TextAlign = ContentAlignment.MiddleLeft;
            lblSeriAd.Name = "lblSeriAd";
            lblSeriAd.Tag = "soluk";
            lblSeriAd.Text = "Seri no";
            //
            // lblSeri
            //
            lblSeri.Dock = DockStyle.Fill;
            lblSeri.AutoEllipsis = true;
            lblSeri.TextAlign = ContentAlignment.MiddleLeft;
            lblSeri.Name = "lblSeri";
            lblSeri.Text = "—";
            //
            // lblTelefonAd
            //
            lblTelefonAd.Dock = DockStyle.Fill;
            lblTelefonAd.AutoEllipsis = true;
            lblTelefonAd.TextAlign = ContentAlignment.MiddleLeft;
            lblTelefonAd.Name = "lblTelefonAd";
            lblTelefonAd.Tag = "soluk";
            lblTelefonAd.Text = "Telefon";
            //
            // lblTelefon
            //
            lblTelefon.Dock = DockStyle.Fill;
            lblTelefon.AutoEllipsis = true;
            lblTelefon.TextAlign = ContentAlignment.MiddleLeft;
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Text = "—";
            //
            // lblGelisAd
            //
            lblGelisAd.Dock = DockStyle.Fill;
            lblGelisAd.AutoEllipsis = true;
            lblGelisAd.TextAlign = ContentAlignment.MiddleLeft;
            lblGelisAd.Name = "lblGelisAd";
            lblGelisAd.Tag = "soluk";
            lblGelisAd.Text = "Geliş";
            //
            // lblGelis
            //
            lblGelis.Dock = DockStyle.Fill;
            lblGelis.AutoEllipsis = true;
            lblGelis.TextAlign = ContentAlignment.MiddleLeft;
            lblGelis.Name = "lblGelis";
            lblGelis.Text = "—";
            //
            // lblTeknisyenAd
            //
            lblTeknisyenAd.Dock = DockStyle.Fill;
            lblTeknisyenAd.AutoEllipsis = true;
            lblTeknisyenAd.TextAlign = ContentAlignment.MiddleLeft;
            lblTeknisyenAd.Name = "lblTeknisyenAd";
            lblTeknisyenAd.Tag = "soluk";
            lblTeknisyenAd.Text = "Teknisyen";
            //
            // lblTeknisyen
            //
            lblTeknisyen.Dock = DockStyle.Fill;
            lblTeknisyen.AutoEllipsis = true;
            lblTeknisyen.TextAlign = ContentAlignment.MiddleLeft;
            lblTeknisyen.Name = "lblTeknisyen";
            lblTeknisyen.Text = "—";
            //
            // lblGarantiAd
            //
            lblGarantiAd.Dock = DockStyle.Fill;
            lblGarantiAd.AutoEllipsis = true;
            lblGarantiAd.TextAlign = ContentAlignment.MiddleLeft;
            lblGarantiAd.Name = "lblGarantiAd";
            lblGarantiAd.Tag = "soluk";
            lblGarantiAd.Text = "Garanti";
            //
            // lblGaranti
            //
            lblGaranti.Dock = DockStyle.Fill;
            lblGaranti.AutoEllipsis = true;
            lblGaranti.TextAlign = ContentAlignment.MiddleLeft;
            lblGaranti.Name = "lblGaranti";
            lblGaranti.Text = "—";
            //
            // lblKabulEdenAd
            //
            lblKabulEdenAd.Dock = DockStyle.Fill;
            lblKabulEdenAd.AutoEllipsis = true;
            lblKabulEdenAd.TextAlign = ContentAlignment.MiddleLeft;
            lblKabulEdenAd.Name = "lblKabulEdenAd";
            lblKabulEdenAd.Tag = "soluk";
            lblKabulEdenAd.Text = "Kabul eden";
            //
            // lblKabulEden
            //
            lblKabulEden.Dock = DockStyle.Fill;
            lblKabulEden.AutoEllipsis = true;
            lblKabulEden.TextAlign = ContentAlignment.MiddleLeft;
            lblKabulEden.Name = "lblKabulEden";
            lblKabulEden.Text = "—";
            //
            // tlpCihazBilgi
            //
            tlpCihazBilgi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tlpCihazBilgi.ColumnCount = 4;
            tlpCihazBilgi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78F));
            tlpCihazBilgi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60.5F));
            tlpCihazBilgi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
            tlpCihazBilgi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39.5F));
            tlpCihazBilgi.Controls.Add(lblCihazAd, 0, 0);
            tlpCihazBilgi.Controls.Add(lblCihaz, 1, 0);
            tlpCihazBilgi.Controls.Add(lblMusteriAd, 2, 0);
            tlpCihazBilgi.Controls.Add(lblMusteri, 3, 0);
            tlpCihazBilgi.Controls.Add(lblSeriAd, 0, 1);
            tlpCihazBilgi.Controls.Add(lblSeri, 1, 1);
            tlpCihazBilgi.Controls.Add(lblTelefonAd, 2, 1);
            tlpCihazBilgi.Controls.Add(lblTelefon, 3, 1);
            tlpCihazBilgi.Controls.Add(lblGelisAd, 0, 2);
            tlpCihazBilgi.Controls.Add(lblGelis, 1, 2);
            tlpCihazBilgi.Controls.Add(lblTeknisyenAd, 2, 2);
            tlpCihazBilgi.Controls.Add(lblTeknisyen, 3, 2);
            tlpCihazBilgi.Controls.Add(lblGarantiAd, 0, 3);
            tlpCihazBilgi.Controls.Add(lblGaranti, 1, 3);
            tlpCihazBilgi.Controls.Add(lblKabulEdenAd, 2, 3);
            tlpCihazBilgi.Controls.Add(lblKabulEden, 3, 3);
            tlpCihazBilgi.Location = new Point(144, 44);
            tlpCihazBilgi.Name = "tlpCihazBilgi";
            tlpCihazBilgi.RowCount = 4;
            tlpCihazBilgi.RowStyles.Add(new RowStyle(SizeType.Percent, 25.00F));
            tlpCihazBilgi.RowStyles.Add(new RowStyle(SizeType.Percent, 25.00F));
            tlpCihazBilgi.RowStyles.Add(new RowStyle(SizeType.Percent, 25.00F));
            tlpCihazBilgi.RowStyles.Add(new RowStyle(SizeType.Percent, 25.00F));
            tlpCihazBilgi.Size = new Size(432, 120);
            //
            // pnlOnKontrol
            //
            pnlOnKontrol.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlOnKontrol.Controls.Add(tlpOnKontrol);
            pnlOnKontrol.Controls.Add(lblOnKontrolBaslik);
            pnlOnKontrol.Margin = new Padding(0, 0, 0, 12);
            pnlOnKontrol.Name = "pnlOnKontrol";
            pnlOnKontrol.Size = new Size(592, 176);
            pnlOnKontrol.Tag = "yuzey";
            //
            // lblOnKontrolBaslik
            //
            lblOnKontrolBaslik.AutoSize = true;
            lblOnKontrolBaslik.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblOnKontrolBaslik.Location = new Point(16, 12);
            lblOnKontrolBaslik.Name = "lblOnKontrolBaslik";
            lblOnKontrolBaslik.Text = "Arıza ve ön kontrol";
            //
            // lblArizaAd
            //
            lblArizaAd.Dock = DockStyle.Fill;
            lblArizaAd.AutoEllipsis = true;
            lblArizaAd.TextAlign = ContentAlignment.MiddleLeft;
            lblArizaAd.Name = "lblArizaAd";
            lblArizaAd.Tag = "soluk";
            lblArizaAd.Text = "Arıza";
            //
            // lblAriza
            //
            lblAriza.Dock = DockStyle.Fill;
            lblAriza.AutoEllipsis = true;
            lblAriza.TextAlign = ContentAlignment.MiddleLeft;
            lblAriza.Name = "lblAriza";
            lblAriza.Text = "—";
            //
            // lblAksesuarAd
            //
            lblAksesuarAd.Dock = DockStyle.Fill;
            lblAksesuarAd.AutoEllipsis = true;
            lblAksesuarAd.TextAlign = ContentAlignment.MiddleLeft;
            lblAksesuarAd.Name = "lblAksesuarAd";
            lblAksesuarAd.Tag = "soluk";
            lblAksesuarAd.Text = "Aksesuarlar";
            //
            // lblAksesuar
            //
            lblAksesuar.Dock = DockStyle.Fill;
            lblAksesuar.AutoEllipsis = true;
            lblAksesuar.TextAlign = ContentAlignment.MiddleLeft;
            lblAksesuar.Name = "lblAksesuar";
            lblAksesuar.Text = "—";
            //
            // lblHasarAd
            //
            lblHasarAd.Dock = DockStyle.Fill;
            lblHasarAd.AutoEllipsis = true;
            lblHasarAd.TextAlign = ContentAlignment.MiddleLeft;
            lblHasarAd.Name = "lblHasarAd";
            lblHasarAd.Tag = "soluk";
            lblHasarAd.Text = "Görünür hasar";
            //
            // lblHasar
            //
            lblHasar.Dock = DockStyle.Fill;
            lblHasar.AutoEllipsis = true;
            lblHasar.TextAlign = ContentAlignment.MiddleLeft;
            lblHasar.Name = "lblHasar";
            lblHasar.Text = "—";
            //
            // lblAciliyorAd
            //
            lblAciliyorAd.Dock = DockStyle.Fill;
            lblAciliyorAd.AutoEllipsis = true;
            lblAciliyorAd.TextAlign = ContentAlignment.MiddleLeft;
            lblAciliyorAd.Name = "lblAciliyorAd";
            lblAciliyorAd.Tag = "soluk";
            lblAciliyorAd.Text = "Açılıyor mu";
            //
            // lblAciliyor
            //
            lblAciliyor.Dock = DockStyle.Fill;
            lblAciliyor.AutoEllipsis = true;
            lblAciliyor.TextAlign = ContentAlignment.MiddleLeft;
            lblAciliyor.Name = "lblAciliyor";
            lblAciliyor.Text = "—";
            //
            // lblOnNotAd
            //
            lblOnNotAd.Dock = DockStyle.Fill;
            lblOnNotAd.AutoEllipsis = true;
            lblOnNotAd.TextAlign = ContentAlignment.MiddleLeft;
            lblOnNotAd.Name = "lblOnNotAd";
            lblOnNotAd.Tag = "soluk";
            lblOnNotAd.Text = "Ön kontrol notu";
            //
            // lblOnNot
            //
            lblOnNot.Dock = DockStyle.Fill;
            lblOnNot.AutoEllipsis = true;
            lblOnNot.TextAlign = ContentAlignment.MiddleLeft;
            lblOnNot.Name = "lblOnNot";
            lblOnNot.Text = "—";
            //
            // tlpOnKontrol
            //
            tlpOnKontrol.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tlpOnKontrol.ColumnCount = 2;
            tlpOnKontrol.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlpOnKontrol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpOnKontrol.Controls.Add(lblArizaAd, 0, 0);
            tlpOnKontrol.Controls.Add(lblAriza, 1, 0);
            tlpOnKontrol.Controls.Add(lblAksesuarAd, 0, 1);
            tlpOnKontrol.Controls.Add(lblAksesuar, 1, 1);
            tlpOnKontrol.Controls.Add(lblHasarAd, 0, 2);
            tlpOnKontrol.Controls.Add(lblHasar, 1, 2);
            tlpOnKontrol.Controls.Add(lblAciliyorAd, 0, 3);
            tlpOnKontrol.Controls.Add(lblAciliyor, 1, 3);
            tlpOnKontrol.Controls.Add(lblOnNotAd, 0, 4);
            tlpOnKontrol.Controls.Add(lblOnNot, 1, 4);
            tlpOnKontrol.Location = new Point(16, 44);
            tlpOnKontrol.Name = "tlpOnKontrol";
            tlpOnKontrol.RowCount = 5;
            tlpOnKontrol.RowStyles.Add(new RowStyle(SizeType.Percent, 20.00F));
            tlpOnKontrol.RowStyles.Add(new RowStyle(SizeType.Percent, 20.00F));
            tlpOnKontrol.RowStyles.Add(new RowStyle(SizeType.Percent, 20.00F));
            tlpOnKontrol.RowStyles.Add(new RowStyle(SizeType.Percent, 20.00F));
            tlpOnKontrol.RowStyles.Add(new RowStyle(SizeType.Percent, 20.00F));
            tlpOnKontrol.Size = new Size(560, 120);
            //
            // pnlFotolar
            //
            pnlFotolar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFotolar.Controls.Add(picFoto1);
            pnlFotolar.Controls.Add(lblFoto1);
            pnlFotolar.Controls.Add(picFoto2);
            pnlFotolar.Controls.Add(lblFoto2);
            pnlFotolar.Controls.Add(picFoto3);
            pnlFotolar.Controls.Add(lblFoto3);
            pnlFotolar.Controls.Add(picFoto4);
            pnlFotolar.Controls.Add(lblFoto4);
            pnlFotolar.Controls.Add(lblFotoBilgi);
            pnlFotolar.Controls.Add(lblFotoBaslik);
            pnlFotolar.Margin = new Padding(0, 0, 0, 12);
            pnlFotolar.Name = "pnlFotolar";
            pnlFotolar.Size = new Size(592, 176);
            pnlFotolar.Tag = "yuzey";
            //
            // lblFotoBaslik
            //
            lblFotoBaslik.AutoSize = true;
            lblFotoBaslik.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblFotoBaslik.Location = new Point(16, 12);
            lblFotoBaslik.Name = "lblFotoBaslik";
            lblFotoBaslik.Text = "Ön kontrol fotoğrafları";
            //
            // lblFotoBilgi
            //
            lblFotoBilgi.AutoSize = true;
            lblFotoBilgi.Location = new Point(206, 15);
            lblFotoBilgi.Name = "lblFotoBilgi";
            lblFotoBilgi.Tag = "soluk";
            lblFotoBilgi.Text = "0 / 4 · büyütmek için tıklayın";
            //
            // picFoto1
            //
            picFoto1.BorderStyle = BorderStyle.FixedSingle;
            picFoto1.Location = new Point(16, 44);
            picFoto1.Name = "picFoto1";
            picFoto1.Size = new Size(130, 96);
            picFoto1.SizeMode = PictureBoxSizeMode.Zoom;
            picFoto1.TabStop = false;
            picFoto1.Click += picFoto_Click;
            //
            // lblFoto1
            //
            lblFoto1.AutoEllipsis = true;
            lblFoto1.Font = new Font("Segoe UI", 8.5F);
            lblFoto1.Location = new Point(16, 144);
            lblFoto1.Name = "lblFoto1";
            lblFoto1.Size = new Size(130, 20);
            lblFoto1.Tag = "soluk";
            lblFoto1.Text = "—";
            //
            // picFoto2
            //
            picFoto2.BorderStyle = BorderStyle.FixedSingle;
            picFoto2.Location = new Point(156, 44);
            picFoto2.Name = "picFoto2";
            picFoto2.Size = new Size(130, 96);
            picFoto2.SizeMode = PictureBoxSizeMode.Zoom;
            picFoto2.TabStop = false;
            picFoto2.Click += picFoto_Click;
            //
            // lblFoto2
            //
            lblFoto2.AutoEllipsis = true;
            lblFoto2.Font = new Font("Segoe UI", 8.5F);
            lblFoto2.Location = new Point(156, 144);
            lblFoto2.Name = "lblFoto2";
            lblFoto2.Size = new Size(130, 20);
            lblFoto2.Tag = "soluk";
            lblFoto2.Text = "—";
            //
            // picFoto3
            //
            picFoto3.BorderStyle = BorderStyle.FixedSingle;
            picFoto3.Location = new Point(296, 44);
            picFoto3.Name = "picFoto3";
            picFoto3.Size = new Size(130, 96);
            picFoto3.SizeMode = PictureBoxSizeMode.Zoom;
            picFoto3.TabStop = false;
            picFoto3.Click += picFoto_Click;
            //
            // lblFoto3
            //
            lblFoto3.AutoEllipsis = true;
            lblFoto3.Font = new Font("Segoe UI", 8.5F);
            lblFoto3.Location = new Point(296, 144);
            lblFoto3.Name = "lblFoto3";
            lblFoto3.Size = new Size(130, 20);
            lblFoto3.Tag = "soluk";
            lblFoto3.Text = "—";
            //
            // picFoto4
            //
            picFoto4.BorderStyle = BorderStyle.FixedSingle;
            picFoto4.Location = new Point(436, 44);
            picFoto4.Name = "picFoto4";
            picFoto4.Size = new Size(130, 96);
            picFoto4.SizeMode = PictureBoxSizeMode.Zoom;
            picFoto4.TabStop = false;
            picFoto4.Click += picFoto_Click;
            //
            // lblFoto4
            //
            lblFoto4.AutoEllipsis = true;
            lblFoto4.Font = new Font("Segoe UI", 8.5F);
            lblFoto4.Location = new Point(436, 144);
            lblFoto4.Name = "lblFoto4";
            lblFoto4.Size = new Size(130, 20);
            lblFoto4.Tag = "soluk";
            lblFoto4.Text = "—";
            //
            // pnlTeklifler
            //
            pnlTeklifler.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlTeklifler.Controls.Add(lblTeklifYok);
            pnlTeklifler.Controls.Add(dgvTeklifler);
            pnlTeklifler.Controls.Add(lblTeklifBaslik);
            pnlTeklifler.Margin = new Padding(0, 0, 0, 12);
            pnlTeklifler.Name = "pnlTeklifler";
            pnlTeklifler.Size = new Size(592, 176);
            pnlTeklifler.Tag = "yuzey";
            //
            // lblTeklifBaslik
            //
            lblTeklifBaslik.AutoSize = true;
            lblTeklifBaslik.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblTeklifBaslik.Location = new Point(16, 12);
            lblTeklifBaslik.Name = "lblTeklifBaslik";
            lblTeklifBaslik.Text = "Teklifler (tamir seçenekleri)";
            //
            // dgvTeklifler
            //
            dgvTeklifler.AllowUserToAddRows = false;
            dgvTeklifler.AllowUserToDeleteRows = false;
            dgvTeklifler.AllowUserToResizeRows = false;
            dgvTeklifler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTeklifler.Location = new Point(16, 44);
            dgvTeklifler.Name = "dgvTeklifler";
            dgvTeklifler.ReadOnly = true;
            dgvTeklifler.RowHeadersVisible = false;
            dgvTeklifler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTeklifler.Size = new Size(560, 118);
            dgvTeklifler.TabIndex = 10;
            //
            // lblTeklifYok
            //
            lblTeklifYok.AutoSize = true;
            lblTeklifYok.Location = new Point(24, 90);
            lblTeklifYok.Name = "lblTeklifYok";
            lblTeklifYok.Tag = "soluk";
            lblTeklifYok.Text = "Henüz teklif hazırlanmadı.";
            //
            // pnlTalepler
            //
            pnlTalepler.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlTalepler.Controls.Add(lblTalepYok);
            pnlTalepler.Controls.Add(dgvTalepler);
            pnlTalepler.Controls.Add(lblTalepBaslik);
            pnlTalepler.Margin = new Padding(0, 0, 0, 12);
            pnlTalepler.Name = "pnlTalepler";
            pnlTalepler.Size = new Size(592, 176);
            pnlTalepler.Tag = "yuzey";
            //
            // lblTalepBaslik
            //
            lblTalepBaslik.AutoSize = true;
            lblTalepBaslik.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblTalepBaslik.Location = new Point(16, 12);
            lblTalepBaslik.Name = "lblTalepBaslik";
            lblTalepBaslik.Text = "Parça talepleri";
            //
            // dgvTalepler
            //
            dgvTalepler.AllowUserToAddRows = false;
            dgvTalepler.AllowUserToDeleteRows = false;
            dgvTalepler.AllowUserToResizeRows = false;
            dgvTalepler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTalepler.Location = new Point(16, 44);
            dgvTalepler.Name = "dgvTalepler";
            dgvTalepler.ReadOnly = true;
            dgvTalepler.RowHeadersVisible = false;
            dgvTalepler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTalepler.Size = new Size(560, 118);
            dgvTalepler.TabIndex = 11;
            //
            // lblTalepYok
            //
            lblTalepYok.AutoSize = true;
            lblTalepYok.Location = new Point(24, 90);
            lblTalepYok.Name = "lblTalepYok";
            lblTalepYok.Tag = "soluk";
            lblTalepYok.Text = "Parça talebi yok.";
            //
            // pnlOdemeler
            //
            pnlOdemeler.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlOdemeler.Controls.Add(lblOdemeYok);
            pnlOdemeler.Controls.Add(lblUcret);
            pnlOdemeler.Controls.Add(dgvOdemeler);
            pnlOdemeler.Controls.Add(lblOdemeBaslik);
            pnlOdemeler.Margin = new Padding(0, 0, 0, 12);
            pnlOdemeler.Name = "pnlOdemeler";
            pnlOdemeler.Size = new Size(592, 150);
            pnlOdemeler.Tag = "yuzey";
            //
            // lblOdemeBaslik
            //
            lblOdemeBaslik.AutoSize = true;
            lblOdemeBaslik.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblOdemeBaslik.Location = new Point(16, 12);
            lblOdemeBaslik.Name = "lblOdemeBaslik";
            lblOdemeBaslik.Text = "Ödemeler";
            //
            // lblUcret
            //
            lblUcret.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUcret.Location = new Point(316, 14);
            lblUcret.Name = "lblUcret";
            lblUcret.Size = new Size(260, 20);
            lblUcret.Tag = "soluk";
            lblUcret.Text = "Ücret: —";
            lblUcret.TextAlign = ContentAlignment.MiddleRight;
            //
            // dgvOdemeler
            //
            dgvOdemeler.AllowUserToAddRows = false;
            dgvOdemeler.AllowUserToDeleteRows = false;
            dgvOdemeler.AllowUserToResizeRows = false;
            dgvOdemeler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOdemeler.Location = new Point(16, 44);
            dgvOdemeler.Name = "dgvOdemeler";
            dgvOdemeler.ReadOnly = true;
            dgvOdemeler.RowHeadersVisible = false;
            dgvOdemeler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOdemeler.Size = new Size(560, 92);
            dgvOdemeler.TabIndex = 12;
            //
            // lblOdemeYok
            //
            lblOdemeYok.AutoSize = true;
            lblOdemeYok.Location = new Point(24, 80);
            lblOdemeYok.Name = "lblOdemeYok";
            lblOdemeYok.Tag = "soluk";
            lblOdemeYok.Text = "Henüz ödeme alınmadı.";
            //
            // pnlGecmis
            //
            pnlGecmis.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlGecmis.Controls.Add(flpGecmis);
            pnlGecmis.Controls.Add(lblGecmisBaslik);
            pnlGecmis.Margin = new Padding(8, 0, 0, 12);
            pnlGecmis.Name = "pnlGecmis";
            pnlGecmis.Size = new Size(351, 700);
            pnlGecmis.Tag = "yuzey";
            //
            // lblGecmisBaslik
            //
            lblGecmisBaslik.AutoSize = true;
            lblGecmisBaslik.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblGecmisBaslik.Location = new Point(16, 12);
            lblGecmisBaslik.Name = "lblGecmisBaslik";
            lblGecmisBaslik.Text = "Durum geçmişi";
            //
            // flpGecmis
            //
            flpGecmis.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpGecmis.AutoScroll = true;
            flpGecmis.FlowDirection = FlowDirection.TopDown;
            flpGecmis.Location = new Point(12, 44);
            flpGecmis.Name = "flpGecmis";
            flpGecmis.Size = new Size(327, 644);
            flpGecmis.Tag = "yuzey";
            flpGecmis.WrapContents = false;
            flpGecmis.Resize += flpGecmis_Resize;
            //
            // ServisDetayi
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlGovde);
            Controls.Add(pnlButonlar);
            Controls.Add(pnlUst);
            Font = new Font("Segoe UI", 10F);
            Name = "ServisDetayi";
            Size = new Size(1000, 680);
            Load += ServisDetayi_Load;
            ((System.ComponentModel.ISupportInitialize)picModel).EndInit();
            ((System.ComponentModel.ISupportInitialize)picFoto1).EndInit();
            ((System.ComponentModel.ISupportInitialize)picFoto2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picFoto3).EndInit();
            ((System.ComponentModel.ISupportInitialize)picFoto4).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTeklifler).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTalepler).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOdemeler).EndInit();
            flpGecmis.ResumeLayout(false);
            flpGecmis.PerformLayout();
            pnlGecmis.ResumeLayout(false);
            pnlGecmis.PerformLayout();
            pnlOdemeler.ResumeLayout(false);
            pnlOdemeler.PerformLayout();
            pnlTalepler.ResumeLayout(false);
            pnlTalepler.PerformLayout();
            pnlTeklifler.ResumeLayout(false);
            pnlTeklifler.PerformLayout();
            pnlFotolar.ResumeLayout(false);
            pnlFotolar.PerformLayout();
            tlpOnKontrol.ResumeLayout(false);
            tlpOnKontrol.PerformLayout();
            pnlOnKontrol.ResumeLayout(false);
            pnlOnKontrol.PerformLayout();
            tlpCihazBilgi.ResumeLayout(false);
            tlpCihazBilgi.PerformLayout();
            pnlCihaz.ResumeLayout(false);
            pnlCihaz.PerformLayout();
            tlpSol.ResumeLayout(false);
            tlpSol.PerformLayout();
            tlpGovde.ResumeLayout(false);
            tlpGovde.PerformLayout();
            pnlGovde.ResumeLayout(false);
            pnlGovde.PerformLayout();
            flpButonlar.ResumeLayout(false);
            flpButonlar.PerformLayout();
            pnlButonlar.ResumeLayout(false);
            pnlButonlar.PerformLayout();
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private Label lblBaslik;
        private Label lblFisNo;
        private Label lblDurum;
        private Panel pnlButonlar;
        private FlowLayoutPanel flpButonlar;
        private Button btnOnKontrol;
        private Button btnSonKontrol;
        private Button btnTeslim;
        private Button btnTeklif;
        private Button btnParcaIste;
        private Button btnTamirBitti;
        private Button btnOnayla;
        private Button btnReddet;
        private Button btnParcaVer;
        private Button btnSiparis;
        private Button btnGeldi;
        private Label lblRolBilgi;
        private Panel pnlGovde;
        private TableLayoutPanel tlpGovde;
        private TableLayoutPanel tlpSol;
        private Panel pnlCihaz;
        private Label lblCihazBaslik;
        private PictureBox picModel;
        private Label lblCihazAd;
        private Label lblCihaz;
        private Label lblMusteriAd;
        private Label lblMusteri;
        private Label lblSeriAd;
        private Label lblSeri;
        private Label lblTelefonAd;
        private Label lblTelefon;
        private Label lblGelisAd;
        private Label lblGelis;
        private Label lblTeknisyenAd;
        private Label lblTeknisyen;
        private Label lblGarantiAd;
        private Label lblGaranti;
        private Label lblKabulEdenAd;
        private Label lblKabulEden;
        private TableLayoutPanel tlpCihazBilgi;
        private Panel pnlOnKontrol;
        private Label lblOnKontrolBaslik;
        private Label lblArizaAd;
        private Label lblAriza;
        private Label lblAksesuarAd;
        private Label lblAksesuar;
        private Label lblHasarAd;
        private Label lblHasar;
        private Label lblAciliyorAd;
        private Label lblAciliyor;
        private Label lblOnNotAd;
        private Label lblOnNot;
        private TableLayoutPanel tlpOnKontrol;
        private Panel pnlFotolar;
        private Label lblFotoBaslik;
        private Label lblFotoBilgi;
        private PictureBox picFoto1;
        private Label lblFoto1;
        private PictureBox picFoto2;
        private Label lblFoto2;
        private PictureBox picFoto3;
        private Label lblFoto3;
        private PictureBox picFoto4;
        private Label lblFoto4;
        private Panel pnlTeklifler;
        private Label lblTeklifBaslik;
        private DataGridView dgvTeklifler;
        private Label lblTeklifYok;
        private Panel pnlTalepler;
        private Label lblTalepBaslik;
        private DataGridView dgvTalepler;
        private Label lblTalepYok;
        private Panel pnlOdemeler;
        private Label lblOdemeBaslik;
        private Label lblUcret;
        private DataGridView dgvOdemeler;
        private Label lblOdemeYok;
        private Panel pnlGecmis;
        private Label lblGecmisBaslik;
        private FlowLayoutPanel flpGecmis;
    }
}
