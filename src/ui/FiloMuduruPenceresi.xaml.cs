using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using AkdagMermerLojistikSistemi.data;

namespace AkdagMermerLojistikSistemi.ui
{
    public partial class FiloMuduruPenceresi : Window
    {
        private double _bazYakitFiyati = 45.0;

        public FiloMuduruPenceresi(string kullaniciAdi = "")
        {
            InitializeComponent();

            TxtKullaniciBaslik.Text = string.IsNullOrWhiteSpace(kullaniciAdi)
                ? "Filo Müdürü"
                : $"Filo Müdürü - {kullaniciAdi.Trim()}";

            DbInitializer.VeritabaniniKur();
            TumVerileriYukle();

            Loaded += (s, e) => GrafikCiz();
            SizeChanged += (s, e) => GrafikCiz();
        }

        private void TumVerileriYukle()
        {
            try
            {
                using var baglanti = DatabaseConnection.BaglantiOlustur();
                string bugun = DateTime.Today.ToString("yyyy-MM-dd");

                // 1. Parametreler
                var parametreler = new List<FmParametreSatir>();
                using (var cmd = baglanti.CreateCommand())
                {
                    cmd.CommandText = "SELECT Id, Anahtar, Deger, Birim, Aciklama, GuncellemeTarihi FROM MaliyetParametresi ORDER BY Id;";
                    using var r = cmd.ExecuteReader();
                    while (r.Read())
                    {
                        var p = new FmParametreSatir
                        {
                            Id = r.GetInt32(0),
                            Anahtar = r.GetString(1),
                            Deger = r.GetDouble(2),
                            Birim = r.GetString(3),
                            Aciklama = r.GetString(4),
                            GuncellemeTarihi = r.GetString(5)
                        };
                        parametreler.Add(p);
                        if (p.Anahtar == "YakitBirimFiyatiTL")
                            _bazYakitFiyati = p.Deger;
                    }
                }
                DgParametreler.ItemsSource = parametreler;
                SenaryoMetniniGuncelle();

                // 2. Filo sayıları
                long cekiciSayisi = 0, aktifCekici = 0, dorseSayisi = 0, bakimdakiSayisi = 0;
                using (var cmd = baglanti.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM Cekici;";
                    cekiciSayisi = (long)(cmd.ExecuteScalar() ?? 0);
                    cmd.CommandText = "SELECT COUNT(*) FROM Cekici WHERE AktifMi = 1;";
                    aktifCekici = (long)(cmd.ExecuteScalar() ?? 0);
                    cmd.CommandText = "SELECT COUNT(*) FROM Dorse;";
                    dorseSayisi = (long)(cmd.ExecuteScalar() ?? 0);
                    cmd.CommandText = "SELECT COUNT(DISTINCT CekiciId) FROM BakimKaydi WHERE Durum IN ('Planlandi', 'DevamEdiyor');";
                    bakimdakiSayisi = (long)(cmd.ExecuteScalar() ?? 0);
                }

                double kullanilabilirlik = cekiciSayisi > 0 ? (double)aktifCekici / cekiciSayisi * 100.0 : 0;
                TxtKpiKullanilabilirlik.Text = $"%{kullanilabilirlik:N1}";
                TxtKpiFiloDetay.Text = $"{cekiciSayisi} Çekici, {dorseSayisi} Dorse | {bakimdakiSayisi} Bakımda";

                // 3. Bugünkü seferler
                long kendiSeferBugun = 0, disSeferBugun = 0;
                using (var cmd = baglanti.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM Sefer WHERE PlanlananBaslangic LIKE $bugun;";
                    cmd.Parameters.AddWithValue("$bugun", $"{bugun}%");
                    kendiSeferBugun = (long)(cmd.ExecuteScalar() ?? 0);

                    cmd.CommandText = "SELECT COUNT(*) FROM DisTasiyiciAtamasi WHERE PlanlananTarih LIKE $bugun;";
                    disSeferBugun = (long)(cmd.ExecuteScalar() ?? 0);
                }
                TxtKpiBugunkuSefer.Text = $"{kendiSeferBugun + disSeferBugun} Sefer";
                TxtKpiBugunkuDetay.Text = $"{kendiSeferBugun} Kendi Filo | {disSeferBugun} 3PL Nakliye";

                // 4. Aktif Ağır Yük Seferleri & Kantar Doğrulama
                var aktifSeferler = new List<FmAktifSeferSatir>();
                using (var cmd = baglanti.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT s.Id, c.Plaka, d.Plaka, sr.AdSoyad,
                               lc.Ad || ' - ' || lv.Ad,
                               COALESCE(s.KantarAgirlikTon, 0),
                               d.AzamiYukTon,
                               s.Durum
                        FROM Sefer s
                        INNER JOIN Cekici c ON c.Id = s.CekiciId
                        INNER JOIN Dorse d ON d.Id = s.DorseId
                        INNER JOIN Surucu sr ON sr.Id = s.SurucuId
                        INNER JOIN Guzergah g ON g.Id = s.GuzergahId
                        INNER JOIN Lokasyon lc ON lc.Id = g.CikisLokasyonId
                        INNER JOIN Lokasyon lv ON lv.Id = g.VarisLokasyonId
                        ORDER BY s.Id DESC LIMIT 25;";
                    using var r = cmd.ExecuteReader();
                    while (r.Read())
                    {
                        double kantar = r.GetDouble(5);
                        double azami = r.GetDouble(6);
                        double doluluk = (kantar > 0 && azami > 0) ? (kantar / azami) * 100.0 : 0;

                        aktifSeferler.Add(new FmAktifSeferSatir
                        {
                            SeferNo = $"SF-{r.GetInt32(0):D4}",
                            AracDorse = $"{r.GetString(1)} / {r.GetString(2)}",
                            Surucu = r.GetString(3),
                            Guzergah = r.GetString(4),
                            BlokYuku = kantar > 0 ? $"{kantar:N1}" : "-",
                            KantarAgirligi = kantar > 0 ? $"{kantar:N1} ton" : "Bekleniyor",
                            Doluluk = doluluk > 0 ? $"%{doluluk:N1}" : "-",
                            Durum = r.GetString(7),
                            DolulukSayi = doluluk
                        });
                    }
                }
                DgAktifSeferler.ItemsSource = aktifSeferler;

                double ortDoluluk = aktifSeferler.Any(x => x.DolulukSayi > 0)
                    ? aktifSeferler.Where(x => x.DolulukSayi > 0).Average(x => x.DolulukSayi)
                    : 0;
                TxtKpiDoluluk.Text = $"%{ortDoluluk:N1}";

                // 5. Yaklaşan Önleyici Bakım & Tarih Tahmini
                var yaklasanBakimlar = new List<FmYaklasanBakimSatir>();
                using (var cmd = baglanti.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT c.Plaka, b.KayitTipi, b.KmSayaci, b.BaslangicTarihi, b.Durum
                        FROM BakimKaydi b
                        INNER JOIN Cekici c ON c.Id = b.CekiciId
                        WHERE b.Durum IN ('Planlandi', 'DevamEdiyor')
                        ORDER BY b.Id DESC;";
                    using var r = cmd.ExecuteReader();
                    while (r.Read())
                    {
                        yaklasanBakimlar.Add(new FmYaklasanBakimSatir
                        {
                            Plaka = r.GetString(0),
                            BakimTuru = r.GetString(1),
                            KalanBilgi = $"{r.GetDouble(2):N0} km",
                            TahminiTarih = r.GetString(3),
                            OnerilenGun = r.GetString(4)
                        });
                    }
                }
                DgYaklasanBakim.ItemsSource = yaklasanBakimlar;

                // 6. 3PL Tarifeleri & Atamalar
                var tarifeler = new List<FmTarifeSatir>();
                using (var cmd = baglanti.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT dt.FirmaAdi, lc.Ad || ' - ' || lv.Ad, t.TarifeTipi, t.BirimFiyat
                        FROM DisTasiyiciTarifesi t
                        INNER JOIN DisTasiyici dt ON dt.Id = t.DisTasiyiciId
                        INNER JOIN Guzergah g ON g.Id = t.GuzergahId
                        INNER JOIN Lokasyon lc ON lc.Id = g.CikisLokasyonId
                        INNER JOIN Lokasyon lv ON lv.Id = g.VarisLokasyonId;";
                    using var r = cmd.ExecuteReader();
                    while (r.Read())
                    {
                        tarifeler.Add(new FmTarifeSatir
                        {
                            FirmaAdi = r.GetString(0),
                            Guzergah = r.GetString(1),
                            TarifeTipi = r.GetString(2),
                            BirimFiyat = r.GetDouble(3)
                        });
                    }
                }
                Dg3PLTarifeleri.ItemsSource = tarifeler;

                var atamalar = new List<FmAtamaSatir>();
                double disToplam = 0;
                using (var cmd = baglanti.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT dt.FirmaAdi, a.PlanlananTarih, a.Tutar, a.Durum
                        FROM DisTasiyiciAtamasi a
                        INNER JOIN DisTasiyici dt ON dt.Id = a.DisTasiyiciId
                        ORDER BY a.Id DESC;";
                    using var r = cmd.ExecuteReader();
                    while (r.Read())
                    {
                        double t = r.GetDouble(2);
                        disToplam += t;
                        atamalar.Add(new FmAtamaSatir
                        {
                            FirmaAdi = r.GetString(0),
                            PlanlananTarih = r.GetString(1),
                            Tutar = t,
                            Durum = r.GetString(3)
                        });
                    }
                }
                DgDisTasiyiciAtamalari.ItemsSource = atamalar;

                // 7. Araç TCO & Yakıt Analizi
                var tcoList = new List<FmTcoSatir>();
                double toplamYakit = 0, toplamBakim = 0;
                long yakitAdet = 0, bakimAdet = 0;
                using (var cmd = baglanti.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT c.Plaka, c.GuncelKm,
                               COALESCE((SELECT SUM(Litre) FROM YakitKaydi WHERE CekiciId = c.Id), 0),
                               COALESCE((SELECT SUM(Tutar) FROM YakitKaydi WHERE CekiciId = c.Id), 0),
                               COALESCE((SELECT SUM(Maliyet) FROM BakimKaydi WHERE CekiciId = c.Id), 0)
                        FROM Cekici c
                        ORDER BY c.Plaka;";
                    using var r = cmd.ExecuteReader();
                    while (r.Read())
                    {
                        double ym = r.GetDouble(3);
                        double bm = r.GetDouble(4);
                        toplamYakit += ym;
                        toplamBakim += bm;
                        tcoList.Add(new FmTcoSatir
                        {
                            Plaka = r.GetString(0),
                            GuncelKm = r.GetDouble(1),
                            ToplamLitre = r.GetDouble(2),
                            YakitMaliyeti = ym,
                            BakimMaliyeti = bm
                        });
                    }
                }
                DgAracTCO.ItemsSource = tcoList;

                using (var cmd = baglanti.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM YakitKaydi;";
                    yakitAdet = (long)(cmd.ExecuteScalar() ?? 0);
                    cmd.CommandText = "SELECT COUNT(*) FROM BakimKaydi;";
                    bakimAdet = (long)(cmd.ExecuteScalar() ?? 0);
                }

                // Maliyet & Karar Raporları
                DgMaliyetRaporlari.ItemsSource = new[]
                {
                    new FmRaporSatir { Kalem = "Yakıt Giderleri", Adet = yakitAdet, Tutar = toplamYakit, Not = "YakitKaydi tablosu toplamı" },
                    new FmRaporSatir { Kalem = "Bakım & Arıza Giderleri", Adet = bakimAdet, Tutar = toplamBakim, Not = "BakimKaydi tablosu toplamı" },
                    new FmRaporSatir { Kalem = "3PL Dış Taşıyıcı Giderleri", Adet = atamalar.Count, Tutar = disToplam, Not = "DisTasiyiciAtamasi tablosu toplamı" }
                };

                // Bildirimler & Uyarılar
                var bildirimler = new List<FmBildirimSatir>();
                foreach (var b in yaklasanBakimlar)
                    bildirimler.Add(new FmBildirimSatir { Seviye = "Uyarı", Konu = b.Plaka, Mesaj = $"{b.BakimTuru} kaydı açık ({b.OnerilenGun})." });
                if (bildirimler.Count == 0)
                    bildirimler.Add(new FmBildirimSatir { Seviye = "Bilgi", Konu = "Sistem", Mesaj = "Şu an açık bakım veya anomali uyarısı yok." });
                DgBildirimler.ItemsSource = bildirimler;
                TxtKpiAnomali.Text = $"{yaklasanBakimlar.Count} Uyarı";

                // Ton-Km (tahmini/mevcut veriye göre)
                double toplamGider = toplamYakit + toplamBakim;
                TxtKpiTonKm.Text = toplamGider > 0 ? $"{(toplamGider / Math.Max(1, tcoList.Sum(x => x.GuncelKm))):N2} TL/km" : "0 TL/ton-km";
                double ort3PL = atamalar.Count > 0 ? atamalar.Average(x => x.Tutar) : 0;
                TxtKpi3PLOrt.Text = $"3PL Ortalaması: {ort3PL:N0} TL";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veriler yüklenirken hata oluştu:\n{ex.Message}", "Veritabanı Hatası", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SldMotorin_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (TxtMotorinSenaryo == null) return;
            SenaryoMetniniGuncelle();
            GrafikCiz();
        }

        private void SenaryoMetniniGuncelle()
        {
            double yuzde = SldMotorin.Value;
            double yeniFiyat = _bazYakitFiyati * (1.0 + yuzde / 100.0);
            string isaret = yuzde > 0 ? "+" : "";
            TxtMotorinSenaryo.Text = $"%{isaret}{yuzde:N0} ({yeniFiyat:N1} TL/L)";

            // Hem veritabanındaki YakitBirimFiyatiTL hem de slider değişimini hesaba kat
            double referansFiyat = 45.0;
            double toplamFarkYuzde = ((yeniFiyat - referansFiyat) / referansFiyat) * 100.0;
            int nYildiz = (int)Math.Round(142 + (toplamFarkYuzde * 1.1));
            if (nYildiz < 10) nYildiz = 10;

            TxtBasaBasN.Text = $"N* = {nYildiz} Sefer/Yıl";

            if (nYildiz <= 180)
            {
                TxtOneri.Text = "Ek Araç Alımı ÖNERİLİR";
                TxtOneri.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#34D399"));
                BrdOneri.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#064E3B"));
            }
            else
            {
                TxtOneri.Text = "3PL Kullanımı ÖNERİLİR";
                TxtOneri.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FBBF24"));
                BrdOneri.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#78350F"));
            }
        }

        private void GrafikCiz()
        {
            if (GrafikCanvas == null) return;
            GrafikCanvas.Children.Clear();

            double w = GrafikCanvas.ActualWidth;
            double h = GrafikCanvas.ActualHeight;
            if (w <= 10 || h <= 10) return;

            double yeniFiyat = _bazYakitFiyati * (1.0 + (SldMotorin?.Value ?? 0) / 100.0);
            double toplamFarkYuzde = ((yeniFiyat - 45.0) / 45.0) * 100.0;

            var cizgi3PL = new Line
            {
                X1 = 0,
                Y1 = h * 0.88,
                X2 = w,
                Y2 = h * 0.14,
                Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#34D399")),
                StrokeThickness = 2
            };

            var cizgiKendi = new Line
            {
                X1 = 0,
                Y1 = h * 0.62,
                X2 = w,
                Y2 = h * Math.Clamp(0.32 - (toplamFarkYuzde * 0.002), 0.08, 0.58),
                Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3B82F6")),
                StrokeThickness = 2
            };

            GrafikCanvas.Children.Add(cizgi3PL);
            GrafikCanvas.Children.Add(cizgiKendi);
        }

        private void NavMenu_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button tiklanan) return;

            foreach (var child in NavMenuPanel.Children)
            {
                if (child is Button btn)
                {
                    btn.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#94A3B8"));
                    btn.BorderBrush = Brushes.Transparent;
                }
            }

            tiklanan.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#38BDF8"));
            tiklanan.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#38BDF8"));

            SayfaGenelDashboard.Visibility = Visibility.Collapsed;
            SayfaMaliyetParametreleri.Visibility = Visibility.Collapsed;
            Sayfa3PLTarifeleri.Visibility = Visibility.Collapsed;
            SayfaMaliyetRaporlari.Visibility = Visibility.Collapsed;
            SayfaAracTCO.Visibility = Visibility.Collapsed;
            SayfaKendiFilo3PL.Visibility = Visibility.Collapsed;
            SayfaBildirimler.Visibility = Visibility.Collapsed;

            string hedef = tiklanan.Tag?.ToString() ?? "SayfaGenelDashboard";
            if (FindName(hedef) is UIElement sayfa)
                sayfa.Visibility = Visibility.Visible;

            if (hedef == "SayfaGenelDashboard")
                GrafikCiz();
        }

        private void BtnParamGuncelle_Click(object sender, RoutedEventArgs e)
        {
            if (DgParametreler.SelectedItem is not FmParametreSatir secili)
            {
                MessageBox.Show("Lütfen tablodan bir parametre seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!double.TryParse(TxtYeniParamDeger.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double yeniDeger))
            {
                MessageBox.Show("Lütfen geçerli bir sayı girin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using var baglanti = DatabaseConnection.BaglantiOlustur();
                using var cmd = baglanti.CreateCommand();
                cmd.CommandText = "UPDATE MaliyetParametresi SET Deger = $deger, GuncellemeTarihi = $tarih WHERE Id = $id;";
                cmd.Parameters.AddWithValue("$deger", yeniDeger);
                cmd.Parameters.AddWithValue("$tarih", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("$id", secili.Id);
                cmd.ExecuteNonQuery();

                TxtYeniParamDeger.Clear();
                TumVerileriYukle();
                MessageBox.Show($"{secili.Anahtar} güncellendi.", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Güncelleme hatası:\n{ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCikisYap_Click(object sender, RoutedEventArgs e)
        {
            var sonuc = MessageBox.Show("Oturumu kapatıp giriş ekranına dönmek istiyor musunuz?",
                                        "Çıkış Yap", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (sonuc == MessageBoxResult.Yes)
            {
                var giris = new GirisPenceresi();
                giris.Show();
                this.Close();
            }
        }
    }

    public class FmParametreSatir
    {
        public int Id { get; set; }
        public string Anahtar { get; set; } = "";
        public double Deger { get; set; }
        public string Birim { get; set; } = "";
        public string Aciklama { get; set; } = "";
        public string GuncellemeTarihi { get; set; } = "";
    }

    public class FmAktifSeferSatir
    {
        public string SeferNo { get; set; } = "";
        public string AracDorse { get; set; } = "";
        public string Surucu { get; set; } = "";
        public string Guzergah { get; set; } = "";
        public string BlokYuku { get; set; } = "";
        public string KantarAgirligi { get; set; } = "";
        public string Doluluk { get; set; } = "";
        public string Durum { get; set; } = "";
        public double DolulukSayi { get; set; }
    }

    public class FmYaklasanBakimSatir
    {
        public string Plaka { get; set; } = "";
        public string BakimTuru { get; set; } = "";
        public string KalanBilgi { get; set; } = "";
        public string TahminiTarih { get; set; } = "";
        public string OnerilenGun { get; set; } = "";
    }

    public class FmTarifeSatir
    {
        public string FirmaAdi { get; set; } = "";
        public string Guzergah { get; set; } = "";
        public string TarifeTipi { get; set; } = "";
        public double BirimFiyat { get; set; }
        public string BirimFiyatYazi => $"{BirimFiyat:N2} TL";
    }

    public class FmAtamaSatir
    {
        public string FirmaAdi { get; set; } = "";
        public string PlanlananTarih { get; set; } = "";
        public double Tutar { get; set; }
        public string Durum { get; set; } = "";
        public string TutarYazi => $"{Tutar:N0} TL";
    }

    public class FmTcoSatir
    {
        public string Plaka { get; set; } = "";
        public double GuncelKm { get; set; }
        public double ToplamLitre { get; set; }
        public double YakitMaliyeti { get; set; }
        public double BakimMaliyeti { get; set; }

        public string KmYazi => $"{GuncelKm:N0} km";
        public string LitreYazi => $"{ToplamLitre:N0} L";
        public string YakitMaliyetYazi => $"{YakitMaliyeti:N0} TL";
        public string BakimMaliyetYazi => $"{BakimMaliyeti:N0} TL";
        public string ToplamYazi => $"{(YakitMaliyeti + BakimMaliyeti):N0} TL";
    }

    public class FmRaporSatir
    {
        public string Kalem { get; set; } = "";
        public long Adet { get; set; }
        public double Tutar { get; set; }
        public string Not { get; set; } = "";
        public string TutarYazi => $"{Tutar:N0} TL";
    }

    public class FmBildirimSatir
    {
        public string Seviye { get; set; } = "";
        public string Konu { get; set; } = "";
        public string Mesaj { get; set; } = "";
    }
}