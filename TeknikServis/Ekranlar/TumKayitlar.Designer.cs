namespace TeknikServis.Ekranlar
{
    partial class TumKayitlar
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
            servisListesi = new ServisListesi();
            SuspendLayout();
            //
            // servisListesi
            //
            servisListesi.Location = new Point(0, 0);
            servisListesi.Name = "servisListesi";
            servisListesi.Size = new Size(1040, 700);
            servisListesi.Dock = DockStyle.Fill;
            servisListesi.TarihFiltresi = true;
            //
            // TumKayitlar
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Size = new Size(1040, 700);
            Controls.Add(servisListesi);
            Font = new Font("Segoe UI", 10F);
            Name = "TumKayitlar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ServisListesi servisListesi;
    }
}
