using System.Data;
using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>Seçili parça için stok siparişi veren küçük pencere (Depo).</summary>
    public partial class StokSiparisi : Form
    {
        private readonly int parcaId;

        public StokSiparisi(int parcaId)
        {
            InitializeComponent();
            this.parcaId = parcaId;

            DataRow p = Veritabani.Tablo("SELECT ParcaAdi, StokMiktari, KritikStok FROM Parcalar WHERE ParcaID = @p", ("@p", parcaId)).Rows[0];
            int stok = Convert.ToInt32(p["StokMiktari"]), kritik = Convert.ToInt32(p["KritikStok"]);
            int yolda = StokSiparisleri.YoldaAdet(parcaId);
            lblStok.Text = $"Stok: {stok} · Kritik: {kritik}" + (yolda > 0 ? $" · Yolda: {yolda} adet" : "");
            nudAdet.Value = StokSiparisleri.OnerilenAdet(stok, kritik, yolda);

            // Uzun ad ikinci satıra iner; alttaki denetimler pencerenin altına bağlı olduğu için onunla birlikte kayar
            int tekSatir = lblParca.Height;
            lblParca.Text = p["ParcaAdi"].ToString().Replace("&", "&&");
            Height += lblParca.Height - tekSatir;
        }

        private void StokSiparisi_Load(object sender, EventArgs e) => Tema.Uygula(this);

        private void btnTamam_Click(object sender, EventArgs e)
        {
            lblHata.Text = SayiKutusu.IlkHata(nudAdet) ?? "";
            if (lblHata.Text != "") return;
            if (GirdiDenetimi.Bos(txtTedarikci.Text))
            {
                lblHata.Text = "Tedarikçi adını girin.";
                txtTedarikci.Focus();
                return;
            }
            try
            {
                StokSiparisleri.Ver(parcaId, (int)nudAdet.Value, txtTedarikci.Text);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, HataBildirimi.Cevir(ex), "Stok siparişi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
