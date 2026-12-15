using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AkdagMermerLojistikSistemi.data;

namespace AkdagMermerLojistikSistemi.ui
{
    public partial class FiloMuduruPenceresi : Window
    {
        public FiloMuduruPenceresi(string kullaniciAdi = "")
        {
            InitializeComponent();

            if (string.IsNullOrWhiteSpace(kullaniciAdi))
            {
                TxtKullaniciBaslik.Text = "Filo Müdürü";
                TxtAvatarHarf.Text = "FM";
            }
            else
            {
                string temizIsim = kullaniciAdi.Trim();
                TxtKullaniciBaslik.Text = $"Filo Müdürü - {temizIsim}";

                var kelimeler = temizIsim.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                TxtAvatarHarf.Text = kelimeler.Length >= 2
                    ? $"{kelimeler[0][0]}{kelimeler[1][0]}".ToUpper()
                    : temizIsim.Substring(0, Math.Min(2, temizIsim.Length)).ToUpper();
            }

            DashboardVerileriniYukle();
            MaliyetParametreleriniYukle();
            DigerSekmeVerileriniYukle();
        }

        private void SldMotorinSenaryo_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (TxtSliderDeger == null || LineKendiFilo == null) return;

            double degisimYuzde = Math.Round(e.NewValue);
            double yeniLitreFiyat = 45.0 * (1.0 + degisimYuzde / 100.0);
            string isaret = degisimYuzde > 0 ? "+" : "";
            TxtSliderDeger.Text = $"{isaret}%{degisimYuzde} ({yeniLitreFiyat:F1} TL/L)";

            double yakitPayi = 1500.0 * (1.0 + degisimYuzde / 100.0);
            double yeniDegisken = 1000.0 + yakitPayi;
            double birimKatki = 7500.0 - yeniDegisken;

            int basaBasSefer = birimKatki > 0 ? (int)Math.Round(710000.0 / birimKatki) : 999;
            TxtBasaBasEtiket.Text = $"N* = {basaBasSefer} Sefer/Yıl";

            double kaymaY = degisimYuzde * 0.45;
            LineKendiFilo.Y2 = Math.Max(15, Math.Min(110, 55 - kaymaY));

            double oran = Math.Min(1.0, Math.Max(0.1, basaBasSefer / 300.0));
            double yeniX = 30 + (oran * 510);
            double yeniY = 130 - (oran * 110);

            Canvas.SetLeft(DotKesisim, yeniX - 5);
            Canvas.SetTop(DotKesisim, yeniY - 5);
            Canvas.SetLeft(BrdNoktaEtiket, Math.Min(410, Math.Max(20, yeniX - 45)));
            Canvas.SetTop(BrdNoktaEtiket, Math.Max(8, yeniY - 32));

            if (basaBasSefer <= 180)
            {
                TxtBasaBasKarar.Text = "Ek Araç Alımı: ÖNERİLİR";
                TxtBasaBasKarar.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#34D399"));
                BrdBasaBasKarar.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#064E3B"));
                BrdBasaBasKarar.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#10B981"));
            }
            else
            {
                TxtBasaBasKarar.Text = "Ek Araç Alımı: ÖNERİLMEZ (3PL)";
                TxtBasaBasKarar.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F87171"));
                BrdBasaBasKarar.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#450A0A"));
                BrdBasaBasKarar.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EF4444"));
            }
        }

        private void NavMenu_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button tiklananButon) return;

            foreach (var child in NavMenuPanel.Children)
            {
                if (child is Button btn)
                {
                    btn.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#94A3B8"));
                    btn.BorderBrush = Brushes.Transparent;
                }
            }

            tiklananButon.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#38BDF8"));
            tiklananButon.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#38BDF8"));

            SayfaDashboard.Visibility = Visibility.Collapsed;
            SayfaMaliyetParametreleri.Visibility = Visibility.Collapsed;
            Sayfa3PLTarifeleri.Visibility = Visibility.Collapsed;
            SayfaMaliyetRaporlari.Visibility = Visibility.Collapsed;
            SayfaAracTco.Visibility = Visibility.Collapsed;
            SayfaFilo3PLKarar.Visibility = Visibility.Collapsed;
            SayfaBildirimler.Visibility = Visibility.Collapsed;

            string hedefSayfa = tiklananButon.Tag?.ToString() ?? "SayfaDashboard";
            if (FindName(hedefSayfa) is UIElement secilenSayfa)
            {
                secilenSayfa.Visibility = Visibility.Visible;
            }
        }

        private void DashboardVerileriniYukle()
        {
            DgYaklasanBakimlar.ItemsSource = new List<YaklasanBakimSatir>
            {
                new YaklasanBakimSatir { Plaka = "48 ABC 101", BakimTuru = "Periyodik Bakım", KalanBilgi = "1,420 km / 12 Gün", TahminiTarih = "27/12/2026", OnerilenGun = "Pazar (Düşük Yük)" },
                new YaklasanBakimSatir { Plaka = "48 YTA 202", BakimTuru = "Fren / Balata", KalanBilgi = "2,850 km / 24 Gün", TahminiTarih = "08/01/2027", OnerilenGun = "Cumartesi" },
                new YaklasanBakimSatir { Plaka = "48 GUL 303", BakimTuru = "Ağır Bakım", KalanBilgi = "4,100 km / 38 Gün", TahminiTarih = "22/01/2027", OnerilenGun = "Pazar (Düşük Yük)" }
            };

            DgAktifSeferler.ItemsSource = new List<AktifSeferSatir>
            {
                new AktifSeferSatir { SeferNo = "SEF-1102", AracDorse = "48 ABC 101 / Blok Dorsesi", Surucu = "Ahmet Y.", Guzergah = "Yatağan Ocak -> Milas Fabrika", BlokYuku = "22.5 t", KantarAgirligi = "22.4 t (-0.4%)", Doluluk = "93.7%", Durum = "Yolda" },
                new AktifSeferSatir { SeferNo = "SEF-1103", AracDorse = "48 YTA 202 / Blok Dorsesi", Surucu = "Mehmet K.", Guzergah = "Milas Ocak -> Güllük Limanı", BlokYuku = "24.1 t", KantarAgirligi = "24.2 t (+0.4%)", Doluluk = "96.4%", Durum = "Kantar Onaylı" },
                new AktifSeferSatir { SeferNo = "SEF-1104", AracDorse = "3PL - Ege Nakliye (Kiralık)", Surucu = "3PL Sürücü", Guzergah = "Milas Fabrika -> İzmir Limanı", BlokYuku = "18.5 t", KantarAgirligi = "18.6 t (+0.5%)", Doluluk = "77.1%", Durum = "Yolda" }
            };
        }

        private void MaliyetParametreleriniYukle()
        {
            var liste = new List<ParametreSatir>();
            try
            {
                using var conn = DatabaseConnection.BaglantiOlustur();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Id, Anahtar, Deger, Birim, Aciklama, GuncellemeTarihi FROM MaliyetParametresi ORDER BY Id;";
                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    liste.Add(new ParametreSatir
                    {
                        Id = dr.GetInt32(0),
                        Anahtar = dr.GetString(1),
                        Deger = dr.GetDouble(2),
                        Birim = dr.GetString(3),
                        Aciklama = dr.GetString(4),
                        GuncellemeTarihi = dr.GetString(5)
                    });
                }
            }
            catch
            {
                liste.Add(new ParametreSatir { Id = 1, Anahtar = "YakitBirimFiyatiTL", Deger = 45.0, Birim = "TL/L", Aciklama = "Güncel motorin litre fiyatı", GuncellemeTarihi = DateTime.Now.ToString("yyyy-MM-dd") });
            }
            DgMaliyetParametreleri.ItemsSource = liste;
        }

        private void BtnParametreKaydet_Click(object sender, RoutedEventArgs e)
        {
            if (DgMaliyetParametreleri.ItemsSource is not List<ParametreSatir> liste) return;
            try
            {
                using var conn = DatabaseConnection.BaglantiOlustur();
                string simdi = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                foreach (var p in liste)
                {
                    using var cmd = conn.CreateCommand();
                    cmd.CommandText = "UPDATE MaliyetParametresi SET Deger = $deger, GuncellemeTarihi = $tarih WHERE Id = $id;";
                    cmd.Parameters.AddWithValue("$deger", p.Deger);
                    cmd.Parameters.AddWithValue("$tarih", simdi);
                    cmd.Parameters.AddWithValue("$id", p.Id);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Maliyet parametreleri veritabanına kaydedildi.", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
                MaliyetParametreleriniYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt hatası: " + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DigerSekmeVerileriniYukle()
        {
            Dg3PLTarifeleri.ItemsSource = new List<TarifeSatir>
            {
                new TarifeSatir { FirmaAdi = "Ege Ağır Nakliyat A.Ş.", Guzergah = "Milas Ocak -> Güllük Limanı", TarifeTipi = "SeferBasi", BirimFiyat = "6.800 TL" },
                new TarifeSatir { FirmaAdi = "Muğla Blok Lojistik", Guzergah = "Yatağan Ocak -> İzmir Limanı", TarifeTipi = "TonBasi", BirimFiyat = "340 TL/ton" }
            };

            DgRaporOzet.ItemsSource = new List<TcoRaporSatir>
            {
                new TcoRaporSatir { Plaka = "48 ABC 101", GuncelKm = "142.500 km", SabitMaliyet = "1.020.000 TL", DegiskenMaliyet = "19.40 TL/km", ToplamTco = "2.572.000 TL", Kullanilabilirlik = "%96.7" },
                new TcoRaporSatir { Plaka = "48 YTA 202", GuncelKm = "168.200 km", SabitMaliyet = "1.080.000 TL", DegiskenMaliyet = "21.10 TL/km", ToplamTco = "2.768.000 TL", Kullanilabilirlik = "%90.0" }
            };

            YakitiGuncelle(true);

            LstBildirimler.ItemsSource = new List<string>
            {
                "⚠ [Yakıt Anomalisi] 48 YTA 202 plakalı araçta son 30 günde 4 kez %15 üzeri tüketim sapması saptandı -> TEKNİK KONTROL ÖNERİLİR.",
                "🛠 [Bakım Uyarısı] 48 ABC 101 plakalı aracın periyodik bakımına 1.420 km (tahmini 12 gün) kaldı."
            };
        }

        private void ChkOcakYolu_Changed(object sender, RoutedEventArgs e)
        {
            YakitiGuncelle(ChkOcakYoluDahil.IsChecked == true);
        }

        private void YakitiGuncelle(bool ocakYoluDahil)
        {
            if (DgYakitAnomali == null) return;
            DgYakitAnomali.ItemsSource = new List<YakitAnomaliSatir>
            {
                new YakitAnomaliSatir { Plaka = "48 YTA 202", Tarih = "2026-12-10", GercekL100Km = "49.8 L", BeklenenL100Km = ocakYoluDahil ? "41.2 L" : "36.5 L", SapmaYuzde = ocakYoluDahil ? "+20.9%" : "+36.4%", DurumMesaji = "ANOMALİ (Teknik Kontrol Önerisi)" },
                new YakitAnomaliSatir { Plaka = "48 ABC 101", Tarih = "2026-12-11", GercekL100Km = "40.5 L", BeklenenL100Km = ocakYoluDahil ? "39.8 L" : "35.0 L", SapmaYuzde = ocakYoluDahil ? "+1.8%" : "+15.7%", DurumMesaji = ocakYoluDahil ? "Normal" : "Yanlış Pozitif (Ocak Yolu Hariç)" }
            };
        }

        private void BtnCsvAktar_Click(object sender, RoutedEventArgs e)
        {
            string dosyaYolu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "AkdagMermer_TCO_Raporu.csv");
            var sb = new StringBuilder();
            sb.AppendLine("Plaka;GuncelKm;YillikSabit;DegiskenMaliyet;ToplamTCO;Kullanilabilirlik");
            sb.AppendLine("48 ABC 101;142500;1020000;19.40;2572000;%96.7");
            sb.AppendLine("48 YTA 202;168200;1080000;21.10;2768000;%90.0");
            File.WriteAllText(dosyaYolu, sb.ToString(), Encoding.UTF8);
            MessageBox.Show($"Rapor masaüstüne kaydedildi:\n{dosyaYolu}", "CSV Dışa Aktarma Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnCikisYap_Click(object sender, RoutedEventArgs e)
        {
            var sonuc = MessageBox.Show("Oturumu kapatıp çıkış yapmak istiyor musunuz?",
                                        "Çıkış Yap", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (sonuc == MessageBoxResult.Yes)
            {
                var girisEkrani = new GirisPenceresi();
                girisEkrani.Show();
                this.Close();
            }
        }
    }

    public class YaklasanBakimSatir { public string Plaka { get; set; } = ""; public string BakimTuru { get; set; } = ""; public string KalanBilgi { get; set; } = ""; public string TahminiTarih { get; set; } = ""; public string OnerilenGun { get; set; } = ""; }
    public class AktifSeferSatir { public string SeferNo { get; set; } = ""; public string AracDorse { get; set; } = ""; public string Surucu { get; set; } = ""; public string Guzergah { get; set; } = ""; public string BlokYuku { get; set; } = ""; public string KantarAgirligi { get; set; } = ""; public string Doluluk { get; set; } = ""; public string Durum { get; set; } = ""; }
    public class ParametreSatir { public int Id { get; set; } public string Anahtar { get; set; } = ""; public double Deger { get; set; } public string Birim { get; set; } = ""; public string Aciklama { get; set; } = ""; public string GuncellemeTarihi { get; set; } = ""; }
    public class TarifeSatir { public string FirmaAdi { get; set; } = ""; public string Guzergah { get; set; } = ""; public string TarifeTipi { get; set; } = ""; public string BirimFiyat { get; set; } = ""; }
    public class TcoRaporSatir { public string Plaka { get; set; } = ""; public string GuncelKm { get; set; } = ""; public string SabitMaliyet { get; set; } = ""; public string DegiskenMaliyet { get; set; } = ""; public string ToplamTco { get; set; } = ""; public string Kullanilabilirlik { get; set; } = ""; }
    public class YakitAnomaliSatir { public string Plaka { get; set; } = ""; public string Tarih { get; set; } = ""; public string GercekL100Km { get; set; } = ""; public string BeklenenL100Km { get; set; } = ""; public string SapmaYuzde { get; set; } = ""; public string DurumMesaji { get; set; } = ""; }
}