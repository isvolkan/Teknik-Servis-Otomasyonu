namespace TeknikServis.Ekranlar
{
    public partial class Profilim
    {
        // Üç şifre kutusu dar pencerede kartın içinde kalacak kadar daralır; geniş pencerede Designer'daki ölçü
        private void pnlSifre_Resize(object sender, EventArgs e)
        {
            int sol = txtEskiSifre.Left, ara = LogicalToDeviceUnits(17);
            int en = Math.Min(LogicalToDeviceUnits(205), (pnlSifre.ClientSize.Width - 2 * sol - 2 * ara) / 3);
            foreach (var (etiket, kutu) in new[] { (lblEskiSifre, txtEskiSifre), (lblYeniSifre, txtYeniSifre), (lblYeniSifre2, txtYeniSifre2) })
            {
                kutu.SetBounds(sol, 0, en, 0, BoundsSpecified.X | BoundsSpecified.Width);
                etiket.Left = sol - LogicalToDeviceUnits(2);
                sol += en + ara;
            }
        }
    }
}
