using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AkdagMermerLojistikSistemi.ui
{
    public partial class BakimSorumlusuPenceresi : Window
    {
        private readonly List<BakimSatir> _bakimKayitlari = new();
        private readonly List<TakipSatir> _takipKayitlari = new();
        private readonly List<object> _yaklasanlar = new();

        public BakimSorumlusuPenceresi(string kullaniciAdi = "")
        {
            InitializeComponent();

            TxtKullaniciBaslik.Text = string.IsNullOrWhiteSpace(kullaniciAdi)
                ? "Bakım Sorumlusu"
                : $"Bakım Sorumlusu - {kullaniciAdi.Trim()}";

            DpTarih.SelectedDate = DateTime.Today;
            OrnekVerileriYukle();
        }

        private void OrnekVerileriYukle()
        {
            CmbPlaka.ItemsSource = new[] { "48 ABC 101", "48 YTA 202", "48 GUL 303", "48 MUG 404" };
            CmbPlaka.SelectedIndex = 0;

            _bakimKayitlari.Add(new BakimSatir { Plaka = "48 YTA 202", KayitTipi = "Ariza", Tarih = "2026-12-17", Km = "168.200", Tutar = "18.500 TL", Durum = "DevamEdiyor", Aciklama = "Enjektör kontrolü ve yakıt sistemi arızası" });
            _bakimKayitlari.Add(new BakimSatir { Plaka = "48 MUG 404", KayitTipi = "Lastik", Tarih = "2026-12-18", Km = "112.400", Tutar = "24.000 TL", Durum = "DevamEdiyor", Aciklama = "Arka aks 2 adet lastik değişimi" });
            _bakimKayitlari.Add(new BakimSatir { Plaka = "48 ABC 101", KayitTipi = "PlanliBakim", Tarih = "2026-12-05", Km = "141.000", Tutar = "14.200 TL", Durum = "Tamamlandi", Aciklama = "Yağ ve filtre değişimi" });
            _bakimKayitlari.Add(new BakimSatir { Plaka = "48 GUL 303", KayitTipi = "Fren / Balata", Tarih = "2026-11-28", Km = "194.500", Tutar = "27.800 TL", Durum = "Tamamlandi", Aciklama = "Ön-arka balata seti yenilendi" });

            _yaklasanlar.Add(new { Plaka = "48 ABC 101", BakimTuru = "Periyodik Bakım", KalanBilgi = "1.420 km / 12 Gün", TahminiTarih = "31/12/2026" });
            _yaklasanlar.Add(new { Plaka = "48 YTA 202", BakimTuru = "Fren / Balata", KalanBilgi = "2.850 km / 24 Gün", TahminiTarih = "12/01/2027" });
            _yaklasanlar.Add(new { Plaka = "48 GUL 303", BakimTuru = "Ağır Bakım", KalanBilgi = "4.100 km / 38 Gün", TahminiTarih = "26/01/2027" });
            DgYaklasanlar.ItemsSource = _yaklasanlar;

            _takipKayitlari.Add(new TakipSatir { Plaka = "48 ABC 101", MuayeneTarih = "14/04/2027", SigortaTarih = "01/06/2027", LastikBilgi = "120.000 km", SonIslem = "PlanliBakim (Tamamlandı)", Durum = "Uygun" });
            _takipKayitlari.Add(new TakipSatir { Plaka = "48 YTA 202", MuayeneTarih = "28/12/2026", SigortaTarih = "15/03/2027", LastikBilgi = "145.000 km", SonIslem = "Ariza - DevamEdiyor", Durum = "Muayene Yaklaşıyor" });
            _takipKayitlari.Add(new TakipSatir { Plaka = "48 GUL 303", MuayeneTarih = "10/08/2027", SigortaTarih = "20/09/2027", LastikBilgi = "180.000 km", SonIslem = "Fren / Balata (Tamamlandı)", Durum = "Uygun" });
            _takipKayitlari.Add(new TakipSatir { Plaka = "48 MUG 404", MuayeneTarih = "05/09/2027", SigortaTarih = "11/10/2027", LastikBilgi = "112.400 km", SonIslem = "Lastik - DevamEdiyor", Durum = "Serviste / Bakımda" });

            TablolariGuncelle();
        }

        private void TablolariGuncelle()
        {
            var devamEdenler = _bakimKayitlari.Where(x => x.Durum == "DevamEdiyor").ToList();
            var tamamlananlar = _bakimKayitlari.Where(x => x.Durum == "Tamamlandi").ToList();
            int uyariSayisi = _takipKayitlari.Count(x => x.Durum != "Uygun");

            DgDevamEdenler.ItemsSource = devamEdenler;
            DgSonKayitlar.ItemsSource = devamEdenler;
            DgTumGecmis.ItemsSource = tamamlananlar;
            DgTakip.ItemsSource = _takipKayitlari.ToList();

            TxtKpiServisteki.Text = $"{devamEdenler.Count} Araç";
            TxtKpiYaklasan.Text = $"{_yaklasanlar.Count} Araç";
            TxtKpiTamamlanan.Text = $"{tamamlananlar.Count} Kayıt";
            TxtKpiUyari.Text = $"{uyariSayisi} Araç";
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

            SayfaGenelBakis.Visibility = Visibility.Collapsed;
            SayfaYeniKayit.Visibility = Visibility.Collapsed;
            SayfaBakimGecmisi.Visibility = Visibility.Collapsed;
            SayfaTakip.Visibility = Visibility.Collapsed;

            string hedef = tiklanan.Tag?.ToString() ?? "SayfaGenelBakis";
            if (FindName(hedef) is UIElement sayfa)
                sayfa.Visibility = Visibility.Visible;
        }

        private void BtnKayitEkle_Click(object sender, RoutedEventArgs e)
        {
            string plaka = CmbPlaka.SelectedItem?.ToString() ?? "-";
            string tip = (CmbKayitTipi.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "PlanliBakim";
            string tarih = (DpTarih.SelectedDate ?? DateTime.Today).ToString("yyyy-MM-dd");
            string km = string.IsNullOrWhiteSpace(TxtKm.Text) ? "-" : TxtKm.Text.Trim();
            string tutar = string.IsNullOrWhiteSpace(TxtMaliyet.Text) ? "0 TL" : $"{TxtMaliyet.Text.Trim()} TL";
            string aciklama = string.IsNullOrWhiteSpace(TxtAciklama.Text) ? "-" : TxtAciklama.Text.Trim();

            // 1. Yeni kaydı otomatik DevamEdiyor olarak ekle
            _bakimKayitlari.Insert(0, new BakimSatir
            {
                Plaka = plaka,
                KayitTipi = tip,
                Tarih = tarih,
                Km = km,
                Tutar = tutar,
                Durum = "DevamEdiyor",
                Aciklama = aciklama
            });

            // 2. Lastik & Muayene Takibi tablosundaki aynı aracı güncelle
            var takipArac = _takipKayitlari.FirstOrDefault(x => x.Plaka == plaka);
            if (takipArac != null)
            {
                if (tip == "Lastik" && km != "-")
                    takipArac.LastikBilgi = $"{km} km";

                takipArac.SonIslem = $"{tip} - DevamEdiyor";
                takipArac.Durum = "Serviste / Bakımda";
            }

            TxtKm.Clear();
            TxtMaliyet.Clear();
            TxtAciklama.Clear();

            TablolariGuncelle();
            MessageBox.Show($"{plaka} için '{tip}' kaydı eklendi ve Lastik & Muayene Takibi tablosu güncellendi.",
                            "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnTamamlandiYap_Click(object sender, RoutedEventArgs e)
        {
            if (DgSonKayitlar.SelectedItem is not BakimSatir secili)
            {
                MessageBox.Show("Lütfen tablodan bir kayıt seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            secili.Durum = "Tamamlandi";

            // Eğer bu aracın başka devam eden kaydı yoksa takip ekranında da Uygun yap
            var takipArac = _takipKayitlari.FirstOrDefault(x => x.Plaka == secili.Plaka);
            if (takipArac != null)
            {
                takipArac.SonIslem = $"{secili.KayitTipi} (Tamamlandı)";
                bool baskaAktifVarMi = _bakimKayitlari.Any(x => x.Plaka == secili.Plaka && x.Durum == "DevamEdiyor");
                if (!baskaAktifVarMi && takipArac.Durum == "Serviste / Bakımda")
                    takipArac.Durum = "Uygun";
            }

            TablolariGuncelle();
            MessageBox.Show($"{secili.Plaka} plakalı kayıt tamamlandı ve Bakım Geçmişi'ne taşındı.",
                            "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnTakipTamamla_Click(object sender, RoutedEventArgs e)
        {
            if (DgTakip.SelectedItem is not TakipSatir secili)
            {
                MessageBox.Show("Lütfen tablodan bir araç seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            secili.Durum = "Uygun";
            TablolariGuncelle();

            MessageBox.Show($"{secili.Plaka} plakalı aracın durumu 'Uygun' olarak güncellendi.",
                            "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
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

    public class BakimSatir
    {
        public string Plaka { get; set; } = "";
        public string KayitTipi { get; set; } = "";
        public string Tarih { get; set; } = "";
        public string Km { get; set; } = "";
        public string Tutar { get; set; } = "";
        public string Durum { get; set; } = "";
        public string Aciklama { get; set; } = "";
    }

    public class TakipSatir
    {
        public string Plaka { get; set; } = "";
        public string MuayeneTarih { get; set; } = "";
        public string SigortaTarih { get; set; } = "";
        public string LastikBilgi { get; set; } = "";
        public string SonIslem { get; set; } = "";
        public string Durum { get; set; } = "";
    }
}