namespace TeknikServis.Ekranlar
{
    partial class Raporlar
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
            pnlArac = new FlowLayoutPanel();
            lblTur = new Label();
            cmbTur = new ComboBox();
            lblBas = new Label();
            dtpBas = new DateTimePicker();
            lblBitis = new Label();
            dtpBitis = new DateTimePicker();
            btnGoster = new Button();
            btnExcel = new Button();
            pnlTablo = new Panel();
            dgvRapor = new DataGridView();
            lblOzet = new Label();
            pnlArac.SuspendLayout();
            pnlTablo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRapor).BeginInit();
            SuspendLayout();
            //
            // pnlArac
            //
            pnlArac.AutoSize = true;
            pnlArac.Controls.Add(lblTur);
            pnlArac.Controls.Add(cmbTur);
            pnlArac.Controls.Add(lblBas);
            pnlArac.Controls.Add(dtpBas);
            pnlArac.Controls.Add(lblBitis);
            pnlArac.Controls.Add(dtpBitis);
            pnlArac.Controls.Add(btnGoster);
            pnlArac.Controls.Add(btnExcel);
            pnlArac.Dock = DockStyle.Top;
            pnlArac.Name = "pnlArac";
            pnlArac.Padding = new Padding(12, 12, 12, 8);
            pnlArac.TabIndex = 0;
            //
            // lblTur
            //
            lblTur.AutoSize = true;
            lblTur.Margin = new Padding(4, 8, 4, 0);
            lblTur.Name = "lblTur";
            lblTur.Text = "Rapor";
            //
            // cmbTur
            //
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.Items.AddRange(new object[] { "Aylık kayıt ve ciro", "Teknisyen performansı", "Marka / tür dağılımı", "Parça kullanımı" });
            cmbTur.Margin = new Padding(3, 4, 12, 3);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(200, 25);
            cmbTur.TabIndex = 0;
            //
            // lblBas
            //
            lblBas.AutoSize = true;
            lblBas.Margin = new Padding(4, 8, 4, 0);
            lblBas.Name = "lblBas";
            lblBas.Text = "Başlangıç";
            //
            // dtpBas
            //
            dtpBas.CustomFormat = "dd.MM.yyyy";
            dtpBas.Format = DateTimePickerFormat.Custom;
            dtpBas.Margin = new Padding(3, 4, 12, 3);
            dtpBas.Name = "dtpBas";
            dtpBas.Size = new Size(120, 25);
            dtpBas.TabIndex = 1;
            //
            // lblBitis
            //
            lblBitis.AutoSize = true;
            lblBitis.Margin = new Padding(4, 8, 4, 0);
            lblBitis.Name = "lblBitis";
            lblBitis.Text = "Bitiş";
            //
            // dtpBitis
            //
            dtpBitis.CustomFormat = "dd.MM.yyyy";
            dtpBitis.Format = DateTimePickerFormat.Custom;
            dtpBitis.Margin = new Padding(3, 4, 12, 3);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.Size = new Size(120, 25);
            dtpBitis.TabIndex = 2;
            //
            // btnGoster
            //
            btnGoster.Name = "btnGoster";
            btnGoster.Size = new Size(90, 32);
            btnGoster.TabIndex = 3;
            btnGoster.Tag = "vurgu";
            btnGoster.Text = "Göster";
            btnGoster.Click += btnGoster_Click;
            //
            // btnExcel
            //
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(120, 32);
            btnExcel.TabIndex = 4;
            btnExcel.Text = "Excel'e aktar";
            btnExcel.Click += btnExcel_Click;
            //
            // pnlTablo
            //
            pnlTablo.Controls.Add(dgvRapor);
            pnlTablo.Dock = DockStyle.Fill;
            pnlTablo.Name = "pnlTablo";
            pnlTablo.Padding = new Padding(16, 4, 16, 4);
            pnlTablo.TabIndex = 1;
            //
            // dgvRapor
            //
            dgvRapor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRapor.ColumnHeadersHeight = 34;
            dgvRapor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRapor.Dock = DockStyle.Fill;
            dgvRapor.Name = "dgvRapor";
            dgvRapor.RowTemplate.Height = 30;
            dgvRapor.TabIndex = 0;
            dgvRapor.CellFormatting += dgvRapor_CellFormatting;
            //
            // lblOzet
            //
            lblOzet.Dock = DockStyle.Bottom;
            lblOzet.Name = "lblOzet";
            lblOzet.Padding = new Padding(16, 0, 0, 0);
            lblOzet.Size = new Size(1000, 30);
            lblOzet.Tag = "soluk";
            lblOzet.TextAlign = ContentAlignment.MiddleLeft;
            //
            // Raporlar
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlTablo);
            Controls.Add(lblOzet);
            Controls.Add(pnlArac);
            Font = new Font("Segoe UI", 10F);
            Name = "Raporlar";
            Size = new Size(1000, 680);
            Load += Raporlar_Load;
            pnlArac.ResumeLayout(false);
            pnlArac.PerformLayout();
            pnlTablo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRapor).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel pnlArac;
        private Label lblTur;
        private ComboBox cmbTur;
        private Label lblBas;
        private DateTimePicker dtpBas;
        private Label lblBitis;
        private DateTimePicker dtpBitis;
        private Button btnGoster;
        private Button btnExcel;
        private Panel pnlTablo;
        private DataGridView dgvRapor;
        private Label lblOzet;
    }
}
