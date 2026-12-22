namespace TeknikServis.Formlar
{
    partial class IsAktar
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
            pnlSerit = new Panel();
            lblBilgi = new Label();
            rdoDagit = new RadioButton();
            rdoTek = new RadioButton();
            cmbTeknisyen = new ComboBox();
            btnVazgec = new Button();
            btnKaydet = new Button();
            SuspendLayout();
            //
            // pnlSerit
            //
            pnlSerit.Name = "pnlSerit";
            pnlSerit.Dock = DockStyle.Top;
            pnlSerit.Size = new Size(460, 4);
            pnlSerit.Tag = "serit";
            //
            // lblBilgi
            //
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Location = new Point(30, 16);
            lblBilgi.Size = new Size(400, 60);
            lblBilgi.Text = "";
            //
            // rdoDagit
            //
            rdoDagit.Name = "rdoDagit";
            rdoDagit.Location = new Point(30, 84);
            rdoDagit.Size = new Size(400, 24);
            rdoDagit.TabIndex = 0;
            rdoDagit.Checked = true;
            rdoDagit.Text = "İş yüküne göre aktif teknisyenlere dağıt";
            rdoDagit.CheckedChanged += rdo_CheckedChanged;
            //
            // rdoTek
            //
            rdoTek.Name = "rdoTek";
            rdoTek.Location = new Point(30, 114);
            rdoTek.Size = new Size(400, 24);
            rdoTek.TabIndex = 1;
            rdoTek.Text = "Tek teknisyene aktar";
            rdoTek.CheckedChanged += rdo_CheckedChanged;
            //
            // cmbTeknisyen
            //
            cmbTeknisyen.Name = "cmbTeknisyen";
            cmbTeknisyen.Location = new Point(48, 144);
            cmbTeknisyen.Size = new Size(382, 25);
            cmbTeknisyen.TabIndex = 2;
            cmbTeknisyen.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTeknisyen.Enabled = false;
            //
            // btnVazgec
            //
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Location = new Point(200, 198);
            btnVazgec.Size = new Size(100, 32);
            btnVazgec.TabIndex = 4;
            btnVazgec.Text = "Vazgeç";
            btnVazgec.DialogResult = DialogResult.Cancel;
            //
            // btnKaydet
            //
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Location = new Point(310, 198);
            btnKaydet.Size = new Size(120, 32);
            btnKaydet.TabIndex = 3;
            btnKaydet.Text = "İşleri aktar";
            btnKaydet.Click += btnKaydet_Click;
            btnKaydet.Tag = "vurgu";
            //
            // IsAktar
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnVazgec;
            ClientSize = new Size(460, 250);
            Controls.Add(pnlSerit);
            Controls.Add(lblBilgi);
            Controls.Add(rdoDagit);
            Controls.Add(rdoTek);
            Controls.Add(cmbTeknisyen);
            Controls.Add(btnVazgec);
            Controls.Add(btnKaydet);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "IsAktar";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "İşleri aktar";
            Load += IsAktar_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSerit;
        private Label lblBilgi;
        private RadioButton rdoDagit;
        private RadioButton rdoTek;
        private ComboBox cmbTeknisyen;
        private Button btnVazgec;
        private Button btnKaydet;
    }
}
