namespace TeknikServis.Formlar
{
    partial class FotoGoster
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
            picFoto = new PictureBox();
            pnlAlt = new Panel();
            lblAciklama = new Label();
            btnKapat = new Button();
            ((System.ComponentModel.ISupportInitialize)picFoto).BeginInit();
            pnlAlt.SuspendLayout();
            SuspendLayout();
            //
            // pnlSerit
            //
            pnlSerit.Dock = DockStyle.Top;
            pnlSerit.Name = "pnlSerit";
            pnlSerit.Size = new Size(760, 4);
            pnlSerit.Tag = "serit";
            //
            // picFoto
            //
            picFoto.Dock = DockStyle.Fill;
            picFoto.Name = "picFoto";
            picFoto.Padding = new Padding(12);
            picFoto.SizeMode = PictureBoxSizeMode.Zoom;
            picFoto.TabStop = false;
            //
            // pnlAlt
            //
            pnlAlt.Controls.Add(lblAciklama);
            pnlAlt.Controls.Add(btnKapat);
            pnlAlt.Dock = DockStyle.Bottom;
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Size = new Size(760, 56);
            pnlAlt.Tag = "yuzey";
            //
            // lblAciklama
            //
            lblAciklama.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblAciklama.AutoEllipsis = true;
            lblAciklama.Location = new Point(16, 18);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new Size(600, 22);
            lblAciklama.Text = "Fotoğraf";
            //
            // btnKapat
            //
            btnKapat.Anchor = AnchorStyles.Right;
            btnKapat.DialogResult = DialogResult.Cancel;
            btnKapat.Location = new Point(632, 11);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(112, 34);
            btnKapat.TabIndex = 0;
            btnKapat.Tag = "vurgu";
            btnKapat.Text = "Kapat";
            btnKapat.Click += btnKapat_Click;
            //
            // FotoGoster
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnKapat;
            ClientSize = new Size(760, 600);
            Controls.Add(picFoto);
            Controls.Add(pnlAlt);
            Controls.Add(pnlSerit);
            Font = new Font("Segoe UI", 10F);
            MinimizeBox = false;
            MinimumSize = new Size(420, 340);
            Name = "FotoGoster";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ön kontrol fotoğrafı";
            ((System.ComponentModel.ISupportInitialize)picFoto).EndInit();
            pnlAlt.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSerit;
        private PictureBox picFoto;
        private Panel pnlAlt;
        private Label lblAciklama;
        private Button btnKapat;
    }
}
