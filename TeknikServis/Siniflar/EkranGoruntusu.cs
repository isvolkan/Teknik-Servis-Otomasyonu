using System.Drawing.Imaging;
using TeknikServis.Formlar;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// "--ekran-goruntusu &lt;klasör&gt;" modu: rapordaki görselleri üretir.
    /// Ekran yakalanmaz; pencereler ekran dışında, odak almadan açılır ve yalnız kendileri bitmap'e çizilir.
    /// </summary>
    internal static class EkranGoruntusu
    {
        private const int Genislik = 1280, Yukseklik = 760;

        public static int Calistir(string klasor)
        {
            try
            {
                Directory.CreateDirectory(klasor);
                Veritabani.Hazirla();
                Uret(klasor);
                return 0;
            }
            catch (Exception hata)
            {
                File.WriteAllText(Path.Combine(klasor, "ekran-hata.log"), hata.ToString());
                return 1;
            }
        }

        private static void Uret(string klasor)
        {
            string Yol(string ad) => Path.Combine(klasor, "ekran-" + ad + ".png");

            Tema.Koyu = false;
            Tema.Vurgu = Tema.Renk("#2563EB");
            using (var giris = new SessizGiris())
            {
                Goster(giris);
                Kaydet(giris, Yol("01-giris"));
            }

            Pencere("serkan", false, pencere =>
            {
                Menu(pencere, "Servis listesi");
                Kaydet(pencere, Yol("02-ana-pencere"));

                Menu(pencere, "Yeni kayıt");
                YeniKaydiDoldur(pencere);
                Kaydet(pencere, Yol("03-yeni-kayit"));

                // Liste görseli 02'den farklı olsun: duruma göre süzülmüş hali
                Menu(pencere, "Servis listesi");
                DurumSuz(pencere, Durumlar.Tamirde);
                Kaydet(pencere, Yol("04-servis-listesi"));

                Menu(pencere, "Profilim");
                Kaydet(pencere, Yol("10-profilim"));

                // Teslim ve ödeme: teslime hazır bir kayıt seçili açılır (yoksa boş ekran)
                var hazir = Veritabani.Tablo("SELECT ServisID FROM ServisKayitlari WHERE Durum = @d LIMIT 1",
                                             ("@d", Durumlar.TeslimeHazir));
                if (hazir.Rows.Count > 0)
                {
                    int id = Convert.ToInt32(hazir.Rows[0][0]);
                    Gezinti.EkranAc(() => new Ekranlar.TeslimOdeme(id), "Teslim ve ödeme");
                }
                else Menu(pencere, "Teslim ve ödeme");
                Kaydet(pencere, Yol("13-teslim-odeme"));

                Menu(pencere, "Müşteriler");
                Kaydet(pencere, Yol("14-musteriler"));
            });

            Pencere("ilke", false, pencere =>
            {
                Menu(pencere, "Parça talepleri");
                Kaydet(pencere, Yol("15-parca-talepleri"));
                Menu(pencere, "Siparişler");
                Kaydet(pencere, Yol("16-siparisler"));
            });

            Pencere("umutcan", false, pencere =>
            {
                Menu(pencere, "Tüm kayıtlar");
                Kaydet(pencere, Yol("17-tum-kayitlar"));
                Menu(pencere, "Personel");
                Kaydet(pencere, Yol("18-personel"));
                Menu(pencere, "Model kataloğu");
                Kaydet(pencere, Yol("19-model-katalogu"));
                Menu(pencere, "Ayarlar");
                Kaydet(pencere, Yol("20-ayarlar"));
                Menu(pencere, "Raporlar");
                Kaydet(pencere, Yol("21-raporlar"));
            });

            // Teknisyen görseli: tamirdeki bir kayıt (yoksa teklif bekleyen)
            var (teknisyen, isId) = KayitBul(
                "SELECT k.KullaniciAdi, s.ServisID FROM ServisKayitlari s JOIN Kullanicilar k ON k.KullaniciID = s.TeknisyenID " +
                "WHERE s.Durum IN (@a, @b) ORDER BY s.Durum = @a DESC, k.KullaniciAdi = 'berk' DESC LIMIT 1",
                ("@a", Durumlar.Tamirde), ("@b", Durumlar.TeklifBekliyor));
            Pencere(teknisyen, false, pencere =>
            {
                Gezinti.ServisDetayiAc(isId);
                Kaydet(pencere, Yol("05-servis-detayi"));
            });
            Pencere(teknisyen, true, pencere =>
            {
                Gezinti.ServisDetayiAc(isId);
                Kaydet(pencere, Yol("11-servis-detayi-koyu"));
            });
            Pencere("berk", false, pencere => Kaydet(pencere, Yol("06-islerim")));
            Pencere("ilke", false, pencere => Kaydet(pencere, Yol("07-stok")));
            Pencere("umutcan", false, pencere => Kaydet(pencere, Yol("08-gosterge-paneli")));

            Pencere("mehmet", false, pencere =>
            {
                Kaydet(pencere, Yol("09-cihazlarim"));
                var (_, teklifId) = KayitBul(
                    "SELECT '', s.ServisID FROM ServisKayitlari s JOIN Cihazlar c ON c.CihazID = s.CihazID " +
                    "WHERE c.MusteriID = @m AND s.Durum = @d LIMIT 1",
                    ("@m", Oturum.Id), ("@d", Durumlar.TeklifBekliyor));
                Gezinti.ServisDetayiAc(teklifId);
                Kaydet(pencere, Yol("12-servis-detayi-musteri"));

                Menu(pencere, "Bildirimler");
                Kaydet(pencere, Yol("22-bildirimler"));
            });
        }

        private static (string, int) KayitBul(string sql, params (string ad, object deger)[] parametreler)
        {
            var t = Veritabani.Tablo(sql, parametreler);
            if (t.Rows.Count == 0) throw new InvalidOperationException("Örnek kayıt bulunamadı: " + sql);
            return (Convert.ToString(t.Rows[0][0]), Convert.ToInt32(t.Rows[0][1]));
        }

        private static void OturumAc(string kullanici, bool koyu)
        {
            var p = Veritabani.Tablo("SELECT KullaniciID, AdSoyad, Rol FROM Kullanicilar WHERE KullaniciAdi = @k", ("@k", kullanici));
            if (p.Rows.Count > 0)
            {
                var r = p.Rows[0];
                Oturum.PersonelGirisi(Convert.ToInt32(r[0]), (string)r[1], Enum.Parse<Rol>((string)r[2]), koyu);
                return;
            }
            var m = Veritabani.Tablo("SELECT MusteriID, AdSoyad FROM Musteriler WHERE KullaniciAdi = @k", ("@k", kullanici));
            Oturum.MusteriGirisi(Convert.ToInt32(m.Rows[0][0]), (string)m.Rows[0][1], koyu);
        }

        private static void Pencere(string kullanici, bool koyu, Action<AnaForm> islem)
        {
            OturumAc(kullanici, koyu);
            using var pencere = new SessizAnaForm();
            Goster(pencere);
            islem(pencere);
            pencere.Close();
            Oturum.Kapat();
        }

        private static void Goster(Form form)
        {
            form.FormBorderStyle = FormBorderStyle.None; // yalnız uygulamanın içeriği çizilir
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(-4000, -4000);
            form.ShowInTaskbar = false;
            if (form is AnaForm) form.ClientSize = new Size(Genislik, Yukseklik);
            form.Show();
            Bekle();
        }

        private static void Bekle()
        {
            for (int i = 0; i < 40; i++)
            {
                Application.DoEvents();
                Thread.Sleep(20);
            }
        }

        private static void Kaydet(Form form, string yol)
        {
            Bekle();
            using var resim = new Bitmap(form.Width, form.Height);
            form.DrawToBitmap(resim, new Rectangle(Point.Empty, form.Size));
            resim.Save(yol, ImageFormat.Png);
        }

        private static T Bul<T>(Control kok, string ad) where T : Control =>
            (T)kok.Controls.Find(ad, true).First();

        private static void Menu(AnaForm pencere, string baslik)
        {
            Bul<FlowLayoutPanel>(pencere, "flpMenu").Controls.OfType<Button>().First(b => b.Text == baslik).PerformClick();
            Bekle();
        }

        private static void DurumSuz(AnaForm pencere, string durum)
        {
            var kutu = Tumu(pencere).OfType<ComboBox>().First(c => c.Items.Cast<object>().Any(o => o.ToString() == durum));
            kutu.SelectedIndex = kutu.FindStringExact(durum);
        }

        private static IEnumerable<Control> Tumu(Control kok) =>
            kok.Controls.Cast<Control>().SelectMany(k => Tumu(k).Prepend(k));

        private static void YeniKaydiDoldur(AnaForm pencere)
        {
            var musteri = Bul<ComboBox>(pencere, "cmbMusteri");
            musteri.SelectedIndex = 0;

            // Görseli olan ilk model seçilir
            var t = Veritabani.Tablo(
                "SELECT t.TurAdi, m.Marka, m.ModelAdi FROM Modeller m JOIN CihazTurleri t ON t.TurID = m.TurID " +
                "WHERE COALESCE(m.FotoDosya, '') <> '' ORDER BY t.TurAdi = 'Telefon' DESC, m.ModelID LIMIT 1");
            string[] adlar = { "cmbTur", "cmbMarka", "cmbModel" };
            for (int i = 0; i < adlar.Length; i++)
            {
                var kutu = Bul<ComboBox>(pencere, adlar[i]);
                kutu.SelectedIndex = kutu.FindStringExact(Convert.ToString(t.Rows[0][i]));
            }

            Bul<TextBox>(pencere, "txtSeriNo").Text = "SN-48213957";
            Bul<TextBox>(pencere, "txtAriza").Text = "Ekran kırık, dokunmatik bazı bölgelerde çalışmıyor.";
            Bul<TextBox>(pencere, "txtHasar").Text = "Sağ alt köşede çizik";
            Bul<TextBox>(pencere, "txtOnKontrol").Text = "Cihaz açılıyor, şarj alıyor.";
            Bul<CheckBox>(pencere, "chkSarj").Checked = true;
            Bul<CheckBox>(pencere, "chkKutu").Checked = true;
            Bul<ListBox>(pencere, "lstTeknisyen").SelectedIndex = 0;
        }

        private sealed class SessizAnaForm : AnaForm
        {
            protected override bool ShowWithoutActivation => true;
        }

        private sealed class SessizGiris : GirisSecenekleri
        {
            protected override bool ShowWithoutActivation => true;
        }
    }
}
