namespace TeknikServis.Formlar
{
    partial class ModelDuzenle
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                onizleme?.Dispose();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlFoto = new Panel();
            btnFoto = new Button();
            lblTurBaslik = new Label();
            cmbTur = new ComboBox();
            lblMarkaBaslik = new Label();
            cmbMarka = new ComboBox();
            lblModelBaslik = new Label();
            txtModel = new TextBox();
            btnKaydet = new Button();
            btnVazgec = new Button();
            SuspendLayout();
            //
            // pnlFoto
            //
            pnlFoto.Location = new Point(24, 22);
            pnlFoto.Name = "pnlFoto";
            pnlFoto.Size = new Size(180, 150);
            pnlFoto.Paint += pnlFoto_Paint;
            //
            // btnFoto
            //
            btnFoto.Location = new Point(24, 202);
            btnFoto.Name = "btnFoto";
            btnFoto.Size = new Size(180, 32);
            btnFoto.TabIndex = 3;
            btnFoto.Text = "Fotoğraf seç";
            btnFoto.Click += btnFoto_Click;
            //
            // lblTurBaslik
            //
            lblTurBaslik.AutoSize = true;
            lblTurBaslik.Location = new Point(224, 18);
            lblTurBaslik.Name = "lblTurBaslik";
            lblTurBaslik.Tag = "soluk";
            lblTurBaslik.Text = "Cihaz türü";
            //
            // cmbTur
            //
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.Location = new Point(224, 38);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(260, 25);
            cmbTur.TabIndex = 0;
            //
            // lblMarkaBaslik
            //
            lblMarkaBaslik.AutoSize = true;
            lblMarkaBaslik.Location = new Point(224, 72);
            lblMarkaBaslik.Name = "lblMarkaBaslik";
            lblMarkaBaslik.Tag = "soluk";
            lblMarkaBaslik.Text = "Marka (seç ya da yaz)";
            //
            // cmbMarka
            //
            cmbMarka.Location = new Point(224, 92);
            cmbMarka.MaxLength = 40;
            cmbMarka.Name = "cmbMarka";
            cmbMarka.Size = new Size(260, 25);
            cmbMarka.TabIndex = 1;
            //
            // lblModelBaslik
            //
            lblModelBaslik.AutoSize = true;
            lblModelBaslik.Location = new Point(224, 126);
            lblModelBaslik.Name = "lblModelBaslik";
            lblModelBaslik.Tag = "soluk";
            lblModelBaslik.Text = "Model adı";
            //
            // txtModel
            //
            txtModel.Location = new Point(224, 146);
            txtModel.MaxLength = 80;
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(260, 25);
            txtModel.TabIndex = 2;
            //
            // btnKaydet
            //
            btnKaydet.Location = new Point(274, 236);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(100, 34);
            btnKaydet.TabIndex = 4;
            btnKaydet.Tag = "vurgu";
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // btnVazgec
            //
            btnVazgec.DialogResult = DialogResult.Cancel;
            btnVazgec.Location = new Point(384, 236);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 5;
            btnVazgec.Text = "Vazgeç";
            //
            // ModelDuzenle
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnVazgec;
            ClientSize = new Size(510, 290);
            Controls.Add(pnlFoto);
            Controls.Add(btnFoto);
            Controls.Add(lblTurBaslik);
            Controls.Add(cmbTur);
            Controls.Add(lblMarkaBaslik);
            Controls.Add(cmbMarka);
            Controls.Add(lblModelBaslik);
            Controls.Add(txtModel);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ModelDuzenle";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Model";
            Load += ModelDuzenle_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlFoto;
        private Button btnFoto;
        private Label lblTurBaslik;
        private ComboBox cmbTur;
        private Label lblMarkaBaslik;
        private ComboBox cmbMarka;
        private Label lblModelBaslik;
        private TextBox txtModel;
        private Button btnKaydet;
        private Button btnVazgec;
    }
}
