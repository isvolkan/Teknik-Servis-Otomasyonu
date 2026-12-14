using System.Drawing.Drawing2D;
using System.Globalization;
using Microsoft.Data.Sqlite;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// Servis Detayı butonlarının veritabanı işleri (PROJE-PLANI.md "Servis akışı" buton → durum tablosu).
    /// Her işlem tek transaction içinde yapılır; durum değişikliği ServisHareketleri'ne yazılır.
    /// Kayıt bu arada başka biri tarafından değiştirildiyse hata fırlatılır (ekran yenilenmeli).
    /// </summary>
    public static class ServisIslemleri
    {
        public const int EnFazlaFoto = 4;

        /// <summary>Teklif diyalogundan gelen bir seçenek.</summary>
        public record TeklifSecenegi(string Secenek, string Aciklama, decimal Tutar);

        // ================= Kabul =================

        /// <summary>Kabul edildi → Ön kontrol. Seçilen fotoğraflar Fotograflar/ klasörüne kopyalanır.</summary>
        public static void OnKontroluTamamla(int servisId, IEnumerable<string> fotoYollari)
        {
            var kopyalananlar = new List<string>();
            try
            {
                Islem((b, t) =>
                {
                    string fisNo = FisNo(b, t, servisId);
                    long mevcut = Convert.ToInt64(Tek(b, t, "SELECT COUNT(*) FROM ServisFotograflari WHERE ServisID = @s", ("@s", servisId)));
                    foreach (string yol in fotoYollari ?? Enumerable.Empty<string>())
                    {
                        if (mevcut >= EnFazlaFoto) break;
                        mevcut++;
                        string dosya = FotoKopyala(yol, fisNo, (int)mevcut);
                        kopyalananlar.Add(dosya);
                        Komut(b, t, "INSERT INTO ServisFotograflari (ServisID, FotoDosya, Aciklama) VALUES (@s, @f, @a)",
                              ("@s", servisId), ("@f", dosya), ("@a", "Ön kontrol fotoğrafı " + mevcut));
                    }
                    DurumDegistir(b, t, servisId, Durumlar.KabulEdildi, Durumlar.OnKontrol,
                                  "Ön kontrol tamamlandı, teknisyene atandı");
                });
            }
            catch
            {
                // İşlem geri alındıysa kopyalanan dosyalar da kalmasın
                foreach (string dosya in kopyalananlar)
                    try { File.Delete(Path.Combine(Veritabani.FotoKlasoru, dosya)); } catch { /* önemsiz */ }
                throw;
            }
        }

        /// <summary>Son kontrol → Teslime hazır; müşteriye bildirim.</summary>
        public static void SonKontrolTamam(int servisId) => Islem((b, t) =>
        {
            DurumDegistir(b, t, servisId, Durumlar.SonKontrol, Durumlar.TeslimeHazir, "Son kontrol tamam");
            Bildirim(b, t, servisId, $"{FisNo(b, t, servisId)} numaralı cihazınız teslime hazır.");
        });

        // ================= Teknisyen =================

        /// <summary>Ön kontrol → Teklif bekliyor; seçenekler kaydedilir, müşteriye bildirim.</summary>
        public static void TeklifKaydet(int servisId, IReadOnlyList<TeklifSecenegi> secenekler)
        {
            if (secenekler == null || secenekler.Count == 0)
                throw new InvalidOperationException("En az bir seçenek girilmeli.");

            Islem((b, t) =>
            {
                AtananKontrol(b, t, servisId);
                string simdi = Simdi();
                // Önceden kalmış yanıtlanmamış teklif varsa yenileriyle değiştir
                Komut(b, t, "DELETE FROM Teklifler WHERE ServisID = @s AND Durum = 'Bekliyor'", ("@s", servisId));
                foreach (var s in secenekler)
                    Komut(b, t, "INSERT INTO Teklifler (ServisID, Secenek, Aciklama, Tutar, Durum, Tarih) VALUES (@s, @se, @a, @tu, 'Bekliyor', @ta)",
                          ("@s", servisId), ("@se", s.Secenek), ("@a", s.Aciklama), ("@tu", s.Tutar), ("@ta", simdi));

                DurumDegistir(b, t, servisId, Durumlar.OnKontrol, Durumlar.TeklifBekliyor,
                              $"Tamir seçenekleri hazırlandı ({string.Join(", ", secenekler.Select(x => x.Secenek))})");
                Bildirim(b, t, servisId,
                         $"{FisNo(b, t, servisId)} numaralı kaydınız için tamir seçenekleri hazır. Lütfen birini onaylayın.");
            });
        }

        /// <summary>Tamirde iken parça talebi (durum değişmez, talep Bekliyor).</summary>
        public static void ParcaIste(int servisId, int parcaId, int adet) => Islem((b, t) =>
        {
            AtananKontrol(b, t, servisId);
            DurumKontrol(b, t, servisId, Durumlar.Tamirde);
            Komut(b, t, "INSERT INTO ParcaTalepleri (ServisID, ParcaID, Adet, TalepEdenID, Durum, TalepTarihi) " +
                        "VALUES (@s, @p, @a, @k, 'Bekliyor', @t)",
                  ("@s", servisId), ("@p", parcaId), ("@a", adet), ("@k", Oturum.Id), ("@t", Simdi()));
        });

        /// <summary>Tamirde → Son kontrol.</summary>
        public static void TamirBitti(int servisId) => Islem((b, t) =>
        {
            AtananKontrol(b, t, servisId);
            DurumDegistir(b, t, servisId, Durumlar.Tamirde, Durumlar.SonKontrol, "Tamir bitti");
        });

        // ================= Müşteri =================

        /// <summary>Teklif bekliyor → Tamirde; seçilen teklif Onaylandı, diğerleri Reddedildi.</summary>
        public static void SecenegiOnayla(int servisId, int teklifId) => Islem((b, t) =>
        {
            var satir = Tek(b, t, "SELECT Secenek || '|' || Tutar FROM Teklifler WHERE TeklifID = @id AND ServisID = @s AND Durum = 'Bekliyor'",
                            ("@id", teklifId), ("@s", servisId)) as string
                        ?? throw new InvalidOperationException("Bu seçenek artık onaylanamaz.");
            string[] parca = satir.Split('|');

            Komut(b, t, "UPDATE Teklifler SET Durum = CASE WHEN TeklifID = @id THEN 'Onaylandı' ELSE 'Reddedildi' END " +
                        "WHERE ServisID = @s AND Durum = 'Bekliyor'", ("@id", teklifId), ("@s", servisId));
            Komut(b, t, "UPDATE ServisKayitlari SET Ucret = @u WHERE ServisID = @s",
                  ("@u", Convert.ToDouble(parca[1], CultureInfo.InvariantCulture)), ("@s", servisId));
            DurumDegistir(b, t, servisId, Durumlar.TeklifBekliyor, Durumlar.Tamirde,
                          $"Müşteri {parca[0]} seçeneğini onayladı (müşteri işlemi)");
        });

        /// <summary>
        /// Teklif bekliyor → Teslime hazır; tüm teklifler Reddedildi, IadeMi = 1.
        /// Ücret inceleme ücreti olur (garanti kapsamında 0 ₺); müşteriye bildirim.
        /// </summary>
        public static void Reddet(int servisId) => Islem((b, t) =>
        {
            bool garanti = Convert.ToInt64(Tek(b, t, "SELECT GarantiKapsaminda FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId)) ?? 0L) == 1;
            decimal inceleme = 0;
            if (!garanti)
                decimal.TryParse(Tek(b, t, "SELECT Deger FROM Ayarlar WHERE Anahtar = 'IncelemeUcreti'") as string,
                                 NumberStyles.Number, CultureInfo.InvariantCulture, out inceleme);

            Komut(b, t, "UPDATE Teklifler SET Durum = 'Reddedildi' WHERE ServisID = @s AND Durum = 'Bekliyor'", ("@s", servisId));
            Komut(b, t, "UPDATE ServisKayitlari SET IadeMi = 1, Ucret = @u WHERE ServisID = @s", ("@u", inceleme), ("@s", servisId));
            DurumDegistir(b, t, servisId, Durumlar.TeklifBekliyor, Durumlar.TeslimeHazir,
                          "Müşteri teklifi reddetti (müşteri işlemi)");
            Bildirim(b, t, servisId,
                     $"{FisNo(b, t, servisId)} numaralı cihazınız onarılmadan teslime hazır." +
                     (inceleme > 0 ? $" İnceleme ücreti: {Yardimci.Para(inceleme)}." : ""));
        });

        // ================= Depo =================

        /// <summary>Bekleyen talebi stoktan karşılar (durum değişmez). Stok yetmezse hata.</summary>
        public static void ParcayiVer(int talepId) => Islem((b, t) =>
        {
            var (parcaId, adet, _) = Talep(b, t, talepId, "Bekliyor");
            long stok = Convert.ToInt64(Tek(b, t, "SELECT StokMiktari FROM Parcalar WHERE ParcaID = @p", ("@p", parcaId)));
            if (stok < adet)
                throw new InvalidOperationException($"Stok yetersiz: {stok} adet var, {adet} adet isteniyor. Parçayı sipariş edin.");

            Komut(b, t, "UPDATE Parcalar SET StokMiktari = StokMiktari - @a WHERE ParcaID = @p", ("@a", adet), ("@p", parcaId));
            Komut(b, t, "UPDATE ParcaTalepleri SET Durum = 'Verildi', SonucTarihi = @t WHERE TalepID = @id",
                  ("@t", Simdi()), ("@id", talepId));
        });

        /// <summary>Talep Sipariş edildi (tedarikçi yazılır); servis Tamirde ise → Parça bekliyor.</summary>
        public static void SiparisEt(int talepId, string tedarikci) => Islem((b, t) =>
        {
            if (string.IsNullOrWhiteSpace(tedarikci))
                throw new InvalidOperationException("Tedarikçi adı boş olamaz.");
            var (_, _, servisId) = Talep(b, t, talepId, "Bekliyor");
            Komut(b, t, "UPDATE ParcaTalepleri SET Durum = 'Sipariş edildi', Tedarikci = @td WHERE TalepID = @id",
                  ("@td", tedarikci), ("@id", talepId));

            string durum = Tek(b, t, "SELECT Durum FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId)) as string;
            if (durum == Durumlar.Tamirde)
                DurumDegistir(b, t, servisId, Durumlar.Tamirde, Durumlar.ParcaBekliyor,
                              $"Parça stokta yok, tedarikçiden sipariş edildi ({tedarikci})");
        });

        /// <summary>
        /// Sipariş edilen parça geldi: stoğa girer, talep Verildi olur ve stoktan hemen düşer.
        /// Bekleyen başka sipariş kalmadıysa Parça bekliyor → Tamirde.
        /// </summary>
        public static void Geldi(int talepId) => Islem((b, t) =>
        {
            var (parcaId, adet, servisId) = Talep(b, t, talepId, "Sipariş edildi");
            // Stoğa giriş ve teknisyene çıkış (net stok değişmez ama iki hareket de yapılır)
            Komut(b, t, "UPDATE Parcalar SET StokMiktari = StokMiktari + @a WHERE ParcaID = @p", ("@a", adet), ("@p", parcaId));
            Komut(b, t, "UPDATE Parcalar SET StokMiktari = StokMiktari - @a WHERE ParcaID = @p", ("@a", adet), ("@p", parcaId));
            Komut(b, t, "UPDATE ParcaTalepleri SET Durum = 'Verildi', SonucTarihi = @t WHERE TalepID = @id",
                  ("@t", Simdi()), ("@id", talepId));

            string durum = Tek(b, t, "SELECT Durum FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId)) as string;
            long kalan = Convert.ToInt64(Tek(b, t, "SELECT COUNT(*) FROM ParcaTalepleri WHERE ServisID = @s AND Durum = 'Sipariş edildi'",
                                             ("@s", servisId)));
            if (durum == Durumlar.ParcaBekliyor && kalan == 0)
                DurumDegistir(b, t, servisId, Durumlar.ParcaBekliyor, Durumlar.Tamirde, "Sipariş edilen parça geldi");
        });

        // ================= Ortak yardımcılar =================

        private static void Islem(Action<SqliteConnection, SqliteTransaction> is_)
        {
            using var b = Veritabani.Baglanti();
            using var t = b.BeginTransaction();
            is_(b, t);
            t.Commit();
        }

        private static SqliteCommand Hazirla(SqliteConnection b, SqliteTransaction t, string sql, (string ad, object deger)[] p)
        {
            var k = b.CreateCommand();
            k.Transaction = t;
            k.CommandText = sql;
            foreach (var (ad, deger) in p)
                k.Parameters.AddWithValue(ad, deger ?? DBNull.Value);
            return k;
        }

        private static int Komut(SqliteConnection b, SqliteTransaction t, string sql, params (string ad, object deger)[] p)
        {
            using var k = Hazirla(b, t, sql, p);
            return k.ExecuteNonQuery();
        }

        private static object Tek(SqliteConnection b, SqliteTransaction t, string sql, params (string ad, object deger)[] p)
        {
            using var k = Hazirla(b, t, sql, p);
            object sonuc = k.ExecuteScalar();
            return sonuc == DBNull.Value ? null : sonuc;
        }

        private static string Simdi() => DateTime.Now.ToString(Veritabani.TarihBicimi);

        private static string FisNo(SqliteConnection b, SqliteTransaction t, int servisId) =>
            Tek(b, t, "SELECT FisNo FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId)) as string
            ?? throw new InvalidOperationException("Servis kaydı bulunamadı.");

        /// <summary>Teknisyen işlemleri yalnız kayda atanan teknisyene açık.</summary>
        private static void AtananKontrol(SqliteConnection b, SqliteTransaction t, int servisId)
        {
            object atanan = Tek(b, t, "SELECT TeknisyenID FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId));
            if (Oturum.Rol != Rol.Teknisyen || atanan == null || Convert.ToInt64(atanan) != Oturum.Id)
                throw new InvalidOperationException("Bu işlemi yalnız kayda atanan teknisyen yapabilir.");
        }

        private static void DurumKontrol(SqliteConnection b, SqliteTransaction t, int servisId, string beklenen)
        {
            string durum = Tek(b, t, "SELECT Durum FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId)) as string;
            if (durum != beklenen)
                throw new InvalidOperationException($"Kaydın durumu \"{durum}\"; bu işlem için \"{beklenen}\" olmalı. Ekranı yenileyin.");
        }

        /// <summary>
        /// Durumu eskiden yeniye çevirir ve hareketi yazar. Personelde KullaniciID oturumdaki kişi,
        /// müşteri işlemlerinde boş kalır (açıklamada "müşteri" yazar).
        /// </summary>
        private static void DurumDegistir(SqliteConnection b, SqliteTransaction t, int servisId, string eski, string yeni, string aciklama)
        {
            int n = Komut(b, t, "UPDATE ServisKayitlari SET Durum = @y WHERE ServisID = @s AND Durum = @e",
                          ("@y", yeni), ("@s", servisId), ("@e", eski));
            if (n == 0)
                throw new InvalidOperationException($"Kaydın durumu artık \"{eski}\" değil; ekranı yenileyin.");

            object kim = Oturum.PersonelMi && Oturum.Id > 0 ? Oturum.Id : null;
            Komut(b, t, "INSERT INTO ServisHareketleri (ServisID, KullaniciID, EskiDurum, YeniDurum, Aciklama, Tarih) " +
                        "VALUES (@s, @k, @e, @y, @a, @t)",
                  ("@s", servisId), ("@k", kim), ("@e", eski), ("@y", yeni), ("@a", aciklama), ("@t", Simdi()));
        }

        private static void Bildirim(SqliteConnection b, SqliteTransaction t, int servisId, string mesaj) =>
            Komut(b, t, "INSERT INTO Bildirimler (ServisID, Mesaj, Okundu, Tarih) VALUES (@s, @m, 0, @t)",
                  ("@s", servisId), ("@m", mesaj), ("@t", Simdi()));

        /// <summary>Talebi verilen durumdaysa döndürür (parça, adet, servis).</summary>
        private static (long parcaId, long adet, int servisId) Talep(SqliteConnection b, SqliteTransaction t, int talepId, string durum)
        {
            using var k = Hazirla(b, t, "SELECT ParcaID, Adet, ServisID FROM ParcaTalepleri WHERE TalepID = @id AND Durum = @d",
                                  new (string, object)[] { ("@id", talepId), ("@d", durum) });
            using var o = k.ExecuteReader();
            if (!o.Read())
                throw new InvalidOperationException($"Talep artık \"{durum}\" değil; ekranı yenileyin.");
            return (o.GetInt64(0), o.GetInt64(1), (int)o.GetInt64(2));
        }

        /// <summary>Fotoğrafı Fotograflar/ klasörüne "FISNO_n.uzanti" adıyla kopyalar, dosya adını döndürür.</summary>
        private static string FotoKopyala(string kaynak, string fisNo, int sira)
        {
            Directory.CreateDirectory(Veritabani.FotoKlasoru);
            string uzanti = Path.GetExtension(kaynak).ToLowerInvariant();
            string dosya = $"{fisNo}_{sira}{uzanti}";
            if (File.Exists(Path.Combine(Veritabani.FotoKlasoru, dosya)))
                dosya = $"{fisNo}_{sira}_{DateTime.Now:HHmmss}{uzanti}";
            File.Copy(kaynak, Path.Combine(Veritabani.FotoKlasoru, dosya));
            return dosya;
        }
    }

    /// <summary>Servis Detayı / İşlerim ekranlarının resim yardımcıları (dosya kilitlemeden yükleme, yer tutucu).</summary>
    public static class ServisResimleri
    {
        /// <summary>Fotograflar/ klasöründeki dosyayı belleğe alır (dosya kilitli kalmaz). Yoksa null.</summary>
        public static Image Yukle(string dosya)
        {
            if (string.IsNullOrWhiteSpace(dosya)) return null;
            string yol = Path.Combine(Veritabani.FotoKlasoru, dosya);
            if (!File.Exists(yol)) return null;
            try
            {
                using var akis = new MemoryStream(File.ReadAllBytes(yol));
                using var resim = Image.FromStream(akis);
                return new Bitmap(resim);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Resim yoksa gösterilen yer tutucu: Tema zemininde ikon ve kısa yazı.</summary>
        public static Image YerTutucu(int genislik, int yukseklik, string ikon, string yazi = null)
        {
            var bmp = new Bitmap(genislik, yukseklik);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Tema.Zemin);
            float boyut = Math.Max(10, Math.Min(genislik, yukseklik) * (yazi == null ? 0.38f : 0.3f));
            using var ikonYazi = Tema.IkonFontu(boyut);
            var ikonAlan = new Rectangle(0, 0, genislik, yazi == null ? yukseklik : yukseklik * 2 / 3);
            TextRenderer.DrawText(g, ikon, ikonYazi, ikonAlan, Tema.Soluk,
                                  TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            if (yazi != null)
            {
                using var kucuk = new Font("Segoe UI", 8.5F);
                // TextRenderer küçük bitmap üzerinde tırtıklı çiziyor; DrawString düzgün kenar verir
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                using var firca = new SolidBrush(Tema.Soluk);
                using var orta = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString(yazi, kucuk, firca, new Rectangle(0, yukseklik * 2 / 3 - 6, genislik, yukseklik / 3), orta);
            }
            return bmp;
        }

        /// <summary>Resmi verilen kutuya oranını koruyarak sığdırır (liste küçük resimleri için).</summary>
        public static Image Kucult(Image kaynak, int genislik, int yukseklik)
        {
            var bmp = new Bitmap(genislik, yukseklik);
            using var g = Graphics.FromImage(bmp);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.Clear(Tema.Yuzey);
            float oran = Math.Min((float)genislik / kaynak.Width, (float)yukseklik / kaynak.Height);
            int w = (int)(kaynak.Width * oran), h = (int)(kaynak.Height * oran);
            g.DrawImage(kaynak, (genislik - w) / 2, (yukseklik - h) / 2, w, h);
            return bmp;
        }
    }
}
