namespace TeknikServis.Ekranlar
{
    partial class ServisListesi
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
            tblKartlar = new TableLayoutPanel();
            pnlKartToplam = new Panel();
            pnlSeritToplam = new Panel();
            lblBaslikToplam = new Label();
            lblSayiToplam = new Label();
            pnlKartAcik = new Panel();
            pnlSeritAcik = new Panel();
            lblBaslikAcik = new Label();
            lblSayiAcik = new Label();
            pnlKartHazir = new Panel();
            pnlSeritHazir = new Panel();
            lblBaslikHazir = new Label();
            lblSayiHazir = new Label();
            pnlKartBuAy = new Panel();
            pnlSeritBuAy = new Panel();
            lblBaslikBuAy = new Label();
            lblSayiBuAy = new Label();
            lblAra = new Label();
            lblDurumSec = new Label();
            txtAra = new TextBox();
            cmbDurum = new ComboBox();
            btnDetay = new Button();
            pnlTarih = new Panel();
            chkTarih = new CheckBox();
            dtpBas = new DateTimePicker();
            dtpBit = new DateTimePicker();
            lblTire = new Label();
            dgvKayitlar = new DataGridView();
            colFis = new DataGridViewTextBoxColumn();
            colMusteri = new DataGridViewTextBoxColumn();
            colGelis = new DataGridViewTextBoxColumn();
            colTeknisyen = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            colUcret = new DataGridViewTextBoxColumn();
            colBekleme = new DataGridViewTextBoxColumn();
            colNot = new DataGridViewTextBoxColumn();
            lblSonuc = new Label();
            tblKartlar.SuspendLayout();
            pnlKartToplam.SuspendLayout();
            pnlKartAcik.SuspendLayout();
            pnlKartHazir.SuspendLayout();
            pnlKartBuAy.SuspendLayout();
            pnlTarih.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKayitlar).BeginInit();
            SuspendLayout();
            //
            // tblKartlar
            //
            tblKartlar.Controls.Add(pnlKartToplam);
            tblKartlar.Controls.Add(pnlKartAcik);
            tblKartlar.Controls.Add(pnlKartHazir);
            tblKartlar.Controls.Add(pnlKartBuAy);
            tblKartlar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tblKartlar.Location = new Point(14, 10);
            tblKartlar.Name = "tblKartlar";
            tblKartlar.Size = new Size(1012, 84);
            tblKartlar.ColumnCount = 4;
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblKartlar.RowCount = 1;
            tblKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            //
            // pnlKartToplam
            //
            pnlKartToplam.Controls.Add(pnlSeritToplam);
            pnlKartToplam.Controls.Add(lblBaslikToplam);
            pnlKartToplam.Controls.Add(lblSayiToplam);
            pnlKartToplam.Name = "pnlKartToplam";
            pnlKartToplam.Size = new Size(241, 78);
            pnlKartToplam.Dock = DockStyle.Fill;
            pnlKartToplam.Margin = new Padding(6, 3, 6, 3);
            pnlKartToplam.Tag = "yuzey";
            //
            // pnlSeritToplam
            //
            pnlSeritToplam.Location = new Point(0, 0);
            pnlSeritToplam.Name = "pnlSeritToplam";
            pnlSeritToplam.Size = new Size(241, 3);
            pnlSeritToplam.Dock = DockStyle.Top;
            pnlSeritToplam.Tag = "serit";
            //
            // lblBaslikToplam
            //
            lblBaslikToplam.Location = new Point(12, 7);
            lblBaslikToplam.Name = "lblBaslikToplam";
            lblBaslikToplam.AutoSize = true;
            lblBaslikToplam.Tag = "soluk";
            lblBaslikToplam.Text = "Toplam kayıt";
            //
            // lblSayiToplam
            //
            lblSayiToplam.Location = new Point(10, 30);
            lblSayiToplam.Name = "lblSayiToplam";
            lblSayiToplam.AutoSize = true;
            lblSayiToplam.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblSayiToplam.Tag = "ikon";
            lblSayiToplam.Text = "0";
            //
            // pnlKartAcik
            //
            pnlKartAcik.Controls.Add(pnlSeritAcik);
            pnlKartAcik.Controls.Add(lblBaslikAcik);
            pnlKartAcik.Controls.Add(lblSayiAcik);
            pnlKartAcik.Name = "pnlKartAcik";
            pnlKartAcik.Size = new Size(241, 78);
            pnlKartAcik.Dock = DockStyle.Fill;
            pnlKartAcik.Margin = new Padding(6, 3, 6, 3);
            pnlKartAcik.Tag = "yuzey";
            //
            // pnlSeritAcik
            //
            pnlSeritAcik.Location = new Point(0, 0);
            pnlSeritAcik.Name = "pnlSeritAcik";
            pnlSeritAcik.Size = new Size(241, 3);
            pnlSeritAcik.Dock = DockStyle.Top;
            pnlSeritAcik.Tag = "serit";
            //
            // lblBaslikAcik
            //
            lblBaslikAcik.Location = new Point(12, 7);
            lblBaslikAcik.Name = "lblBaslikAcik";
            lblBaslikAcik.AutoSize = true;
            lblBaslikAcik.Tag = "soluk";
            lblBaslikAcik.Text = "Açık işler";
            //
            // lblSayiAcik
            //
            lblSayiAcik.Location = new Point(10, 30);
            lblSayiAcik.Name = "lblSayiAcik";
            lblSayiAcik.AutoSize = true;
            lblSayiAcik.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblSayiAcik.Tag = "ikon";
            lblSayiAcik.Text = "0";
            //
            // pnlKartHazir
            //
            pnlKartHazir.Controls.Add(pnlSeritHazir);
            pnlKartHazir.Controls.Add(lblBaslikHazir);
            pnlKartHazir.Controls.Add(lblSayiHazir);
            pnlKartHazir.Name = "pnlKartHazir";
            pnlKartHazir.Size = new Size(241, 78);
            pnlKartHazir.Dock = DockStyle.Fill;
            pnlKartHazir.Margin = new Padding(6, 3, 6, 3);
            pnlKartHazir.Tag = "yuzey";
            //
            // pnlSeritHazir
            //
            pnlSeritHazir.Location = new Point(0, 0);
            pnlSeritHazir.Name = "pnlSeritHazir";
            pnlSeritHazir.Size = new Size(241, 3);
            pnlSeritHazir.Dock = DockStyle.Top;
            pnlSeritHazir.Tag = "serit";
            //
            // lblBaslikHazir
            //
            lblBaslikHazir.Location = new Point(12, 7);
            lblBaslikHazir.Name = "lblBaslikHazir";
            lblBaslikHazir.AutoSize = true;
            lblBaslikHazir.Tag = "soluk";
            lblBaslikHazir.Text = "Teslime hazır";
            //
            // lblSayiHazir
            //
            lblSayiHazir.Location = new Point(10, 30);
            lblSayiHazir.Name = "lblSayiHazir";
            lblSayiHazir.AutoSize = true;
            lblSayiHazir.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblSayiHazir.Tag = "ikon";
            lblSayiHazir.Text = "0";
            //
            // pnlKartBuAy
            //
            pnlKartBuAy.Controls.Add(pnlSeritBuAy);
            pnlKartBuAy.Controls.Add(lblBaslikBuAy);
            pnlKartBuAy.Controls.Add(lblSayiBuAy);
            pnlKartBuAy.Name = "pnlKartBuAy";
            pnlKartBuAy.Size = new Size(241, 78);
            pnlKartBuAy.Dock = DockStyle.Fill;
            pnlKartBuAy.Margin = new Padding(6, 3, 6, 3);
            pnlKartBuAy.Tag = "yuzey";
            //
            // pnlSeritBuAy
            //
            pnlSeritBuAy.Location = new Point(0, 0);
            pnlSeritBuAy.Name = "pnlSeritBuAy";
            pnlSeritBuAy.Size = new Size(241, 3);
            pnlSeritBuAy.Dock = DockStyle.Top;
            pnlSeritBuAy.Tag = "serit";
            //
            // lblBaslikBuAy
            //
            lblBaslikBuAy.Location = new Point(12, 7);
            lblBaslikBuAy.Name = "lblBaslikBuAy";
            lblBaslikBuAy.AutoSize = true;
            lblBaslikBuAy.Tag = "soluk";
            lblBaslikBuAy.Text = "Bu ay gelen";
            //
            // lblSayiBuAy
            //
            lblSayiBuAy.Location = new Point(10, 30);
            lblSayiBuAy.Name = "lblSayiBuAy";
            lblSayiBuAy.AutoSize = true;
            lblSayiBuAy.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblSayiBuAy.Tag = "ikon";
            lblSayiBuAy.Text = "0";
            //
            // lblAra
            //
            lblAra.Location = new Point(20, 97);
            lblAra.Name = "lblAra";
            lblAra.AutoSize = true;
            lblAra.Tag = "soluk";
            lblAra.Text = "Ara (fiş no, müşteri, seri no, telefon)";
            //
            // lblDurumSec
            //
            lblDurumSec.Location = new Point(410, 97);
            lblDurumSec.Name = "lblDurumSec";
            lblDurumSec.AutoSize = true;
            lblDurumSec.Tag = "soluk";
            lblDurumSec.Text = "Durum";
            //
            // txtAra
            //
            txtAra.Location = new Point(20, 122);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(380, 25);
            txtAra.TabIndex = 0;
            txtAra.TextChanged += Filtre_Degisti;
            //
            // cmbDurum
            //
            cmbDurum.Location = new Point(410, 121);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(180, 25);
            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurum.TabIndex = 1;
            cmbDurum.SelectedIndexChanged += Filtre_Degisti;
            //
            // btnDetay
            //
            btnDetay.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDetay.Location = new Point(900, 118);
            btnDetay.Name = "btnDetay";
            btnDetay.Size = new Size(120, 32);
            btnDetay.TabIndex = 2;
            btnDetay.Tag = "vurgu";
            btnDetay.Text = "Detayı aç";
            btnDetay.Click += btnDetay_Click;
            //
            // pnlTarih
            //
            pnlTarih.Controls.Add(chkTarih);
            pnlTarih.Controls.Add(dtpBas);
            pnlTarih.Controls.Add(dtpBit);
            pnlTarih.Controls.Add(lblTire);
            pnlTarih.Location = new Point(20, 154);
            pnlTarih.Name = "pnlTarih";
            pnlTarih.Size = new Size(640, 32);
            pnlTarih.Visible = false;
            //
            // chkTarih
            //
            chkTarih.Location = new Point(0, 5);
            chkTarih.Name = "chkTarih";
            chkTarih.AutoSize = true;
            chkTarih.TabIndex = 3;
            chkTarih.Text = "Geliş tarihi aralığı:";
            chkTarih.CheckedChanged += Filtre_Degisti;
            //
            // dtpBas
            //
            dtpBas.Location = new Point(170, 2);
            dtpBas.Name = "dtpBas";
            dtpBas.Size = new Size(130, 25);
            dtpBas.Format = DateTimePickerFormat.Custom;
            dtpBas.CustomFormat = "dd.MM.yyyy";
            dtpBas.TabIndex = 4;
            dtpBas.ValueChanged += Tarih_Degisti;
            //
            // dtpBit
            //
            dtpBit.Location = new Point(320, 2);
            dtpBit.Name = "dtpBit";
            dtpBit.Size = new Size(130, 25);
            dtpBit.Format = DateTimePickerFormat.Custom;
            dtpBit.CustomFormat = "dd.MM.yyyy";
            dtpBit.TabIndex = 5;
            dtpBit.ValueChanged += Tarih_Degisti;
            //
            // lblTire
            //
            lblTire.Location = new Point(304, 5);
            lblTire.Name = "lblTire";
            lblTire.AutoSize = true;
            lblTire.Text = "-";
            //
            // dgvKayitlar
            //
            dgvKayitlar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            dgvKayitlar.AllowUserToAddRows = false;
            dgvKayitlar.AllowUserToResizeRows = false;
            dgvKayitlar.ColumnHeadersHeight = 38;
            dgvKayitlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvKayitlar.Columns.AddRange(new DataGridViewColumn[] { colFis, colMusteri, colGelis, colTeknisyen, colDurum, colUcret, colBekleme, colNot });
            dgvKayitlar.RowTemplate.Height = 30;
            dgvKayitlar.RowTemplate.MinimumHeight = 30;
            dgvKayitlar.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvKayitlar.ReadOnly = true;
            dgvKayitlar.RowHeadersVisible = false;
            dgvKayitlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKayitlar.MultiSelect = false;
            dgvKayitlar.Location = new Point(20, 160);
            dgvKayitlar.Name = "dgvKayitlar";
            dgvKayitlar.Size = new Size(1000, 500);
            dgvKayitlar.TabIndex = 6;
            dgvKayitlar.CellDoubleClick += dgvKayitlar_CellDoubleClick;
            //
            // colFis
            //
            colFis.HeaderText = "Fiş no";
            colFis.Name = "colFis";
            colFis.FillWeight = 114F;
            colFis.ReadOnly = true;
            //
            // colMusteri
            //
            colMusteri.HeaderText = "Müşteri / cihaz";
            colMusteri.Name = "colMusteri";
            colMusteri.FillWeight = 128F;
            colMusteri.Tag = "serbest";
            colMusteri.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colMusteri.ReadOnly = true;
            //
            // colGelis
            //
            colGelis.HeaderText = "Geliş";
            colGelis.Name = "colGelis";
            colGelis.FillWeight = 83F;
            colGelis.ReadOnly = true;
            //
            // colTeknisyen
            //
            colTeknisyen.HeaderText = "Teknisyen";
            colTeknisyen.Name = "colTeknisyen";
            colTeknisyen.FillWeight = 80F;
            colTeknisyen.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colTeknisyen.ReadOnly = true;
            //
            // colDurum
            //
            colDurum.HeaderText = "Durum";
            colDurum.Name = "colDurum";
            colDurum.FillWeight = 98F;
            colDurum.ReadOnly = true;
            colDurum.DataPropertyName = "Durum";
            //
            // colNot
            //
            colNot.HeaderText = "Not";
            colNot.Name = "colNot";
            colNot.FillWeight = 88F;
            colNot.ReadOnly = true;
            colNot.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colDurum.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            //
            // colUcret
            //
            colUcret.HeaderText = "Ücret";
            colUcret.Name = "colUcret";
            colUcret.FillWeight = 66F;
            colUcret.ReadOnly = true;
            colUcret.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            //
            // colBekleme
            //
            colBekleme.HeaderText = "Bekliyor";
            colBekleme.Name = "colBekleme";
            colBekleme.FillWeight = 72F;
            colBekleme.ReadOnly = true;
            //
            // lblSonuc
            //
            lblSonuc.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSonuc.Location = new Point(20, 667);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.AutoSize = true;
            lblSonuc.Tag = "soluk";
            lblSonuc.Text = "0 kayıt";
            //
            // ServisListesi
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Size = new Size(1040, 700);
            Controls.Add(tblKartlar);
            Controls.Add(lblAra);
            Controls.Add(lblDurumSec);
            Controls.Add(txtAra);
            Controls.Add(cmbDurum);
            Controls.Add(btnDetay);
            Controls.Add(pnlTarih);
            Controls.Add(dgvKayitlar);
            Controls.Add(lblSonuc);
            Font = new Font("Segoe UI", 10F);
            Name = "ServisListesi";
            Load += ServisListesi_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKayitlar).EndInit();
            tblKartlar.ResumeLayout(false);
            tblKartlar.PerformLayout();
            pnlKartToplam.ResumeLayout(false);
            pnlKartToplam.PerformLayout();
            pnlKartAcik.ResumeLayout(false);
            pnlKartAcik.PerformLayout();
            pnlKartHazir.ResumeLayout(false);
            pnlKartHazir.PerformLayout();
            pnlKartBuAy.ResumeLayout(false);
            pnlKartBuAy.PerformLayout();
            pnlTarih.ResumeLayout(false);
            pnlTarih.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tblKartlar;
        private Panel pnlKartToplam;
        private Panel pnlSeritToplam;
        private Label lblBaslikToplam;
        private Label lblSayiToplam;
        private Panel pnlKartAcik;
        private Panel pnlSeritAcik;
        private Label lblBaslikAcik;
        private Label lblSayiAcik;
        private Panel pnlKartHazir;
        private Panel pnlSeritHazir;
        private Label lblBaslikHazir;
        private Label lblSayiHazir;
        private Panel pnlKartBuAy;
        private Panel pnlSeritBuAy;
        private Label lblBaslikBuAy;
        private Label lblSayiBuAy;
        private Label lblAra;
        private Label lblDurumSec;
        private TextBox txtAra;
        private ComboBox cmbDurum;
        private Button btnDetay;
        private Panel pnlTarih;
        private CheckBox chkTarih;
        private DateTimePicker dtpBas;
        private DateTimePicker dtpBit;
        private Label lblTire;
        private DataGridView dgvKayitlar;
        private DataGridViewTextBoxColumn colFis;
        private DataGridViewTextBoxColumn colMusteri;
        private DataGridViewTextBoxColumn colGelis;
        private DataGridViewTextBoxColumn colTeknisyen;
        private DataGridViewTextBoxColumn colDurum;
        private DataGridViewTextBoxColumn colUcret;
        private DataGridViewTextBoxColumn colBekleme;
        private DataGridViewTextBoxColumn colNot;
        private Label lblSonuc;
    }
}
