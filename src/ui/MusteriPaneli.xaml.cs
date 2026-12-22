using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AkdagMermerLojistikSistemi.ui
{
    public partial class MusteriPaneli : Window
    {
        // Ekranda gosterilecek gecici gorunum modelleri (Repository baglaninca DB'den dolacak)
        public class CikisNoktasiItem
        {
            public int GuzergahId { get; set; }
            public string Ad { get; set; } = string.Empty;
            public string AltBilgi { get; set; } = string.Empty;
        }

        public class SepetKalemi
        {
            public int GuzergahId { get; set; }
            public string CikisNoktasi { get; set; } = string.Empty;
            public string YukTipi { get; set; } = "Blok"; // DB kuralina uygun: Blok | PlakaPaleti
            public double AgirlikTon { get; set; }
            public DateTime IstenenTarih { get; set; }

            public string Baslik => $"{(YukTipi == "Blok" ? "Blok" : "Plaka Paleti")} • {AgirlikTon:0.##} ton";
            public string Detay => $"{CikisNoktasi} | {IstenenTarih:dd.MM.yyyy}";
        }

        public class SiparisOzetSatiri
        {
            public string TalepNo { get; set; } = string.Empty;
            public string CikisNoktasi { get; set; } = string.Empty;
            public string IstenenTarih { get; set; } = string.Empty;
            public int KalemSayisi { get; set; }
            public double ToplamTon { get; set; }
            public string ToplamTonText => $"{ToplamTon:0.##} t";
            public string Durum { get; set; } = "Beklemede";
        }

        private readonly ObservableCollection<SepetKalemi> _sepet = new();
        private readonly ObservableCollection<SiparisOzetSatiri> _siparisler = new();
        private int _sayac = 104;

        public MusteriPaneli()
        {
            InitializeComponent();
            DpIstenenTarih.SelectedDate = DateTime.Today.AddDays(2);

            LstSepet.ItemsSource = _sepet;
            DgSiparisler.ItemsSource = _siparisler;

            OrnekVerileriYukle();
            SekmeGecis(anaMenuAktif: true);
            SepetGuncelle();
        }

        private void OrnekVerileriYukle()
        {
            // TODO: SQLite Guzergah tablosundan VarisLokasyonId == girisYapanMusteri.LokasyonId olanlar cekilecek
            LstCikisNoktalari.ItemsSource = new[]
            {
                new CikisNoktasiItem { GuzergahId = 1, Ad = "Ocak 1 (Yatağan)", AltBilgi = "Mesafe: 195 km • Standart Süre: 3.5 saat" },
                new CikisNoktasiItem { GuzergahId = 2, Ad = "Ocak 2 (Milas)", AltBilgi = "Mesafe: 185 km • Standart Süre: 3.2 saat" },
                new CikisNoktasiItem { GuzergahId = 3, Ad = "Fabrika (Milas)", AltBilgi = "Mesafe: 180 km • Standart Süre: 3.0 saat" }
            };
            LstCikisNoktalari.SelectedIndex = 0;

            // TODO: SQLite TasimaTalebi tablosundan musterinin mevcut siparisleri cekilecek
            _siparisler.Add(new SiparisOzetSatiri
            {
                TalepNo = "TLP-101",
                CikisNoktasi = "Fabrika (Milas)",
                IstenenTarih = DateTime.Today.AddDays(1).ToString("dd.MM.yyyy"),
                KalemSayisi = 2,
                ToplamTon = 23.5,
                Durum = "Yolda"
            });
            _siparisler.Add(new SiparisOzetSatiri
            {
                TalepNo = "TLP-102",
                CikisNoktasi = "Ocak 2 (Milas)",
                IstenenTarih = DateTime.Today.AddDays(3).ToString("dd.MM.yyyy"),
                KalemSayisi = 1,
                ToplamTon = 18.0,
                Durum = "Beklemede"
            });
        }

        private void SekmeGecis(bool anaMenuAktif)
        {
            PanelAnaMenu.Visibility = anaMenuAktif ? Visibility.Visible : Visibility.Collapsed;
            PanelSiparisOlustur.Visibility = anaMenuAktif ? Visibility.Collapsed : Visibility.Visible;

            var aktifMavi = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#38BDF8"));
            var pasifGri = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#94A3B8"));

            BtnTabAnaMenu.Foreground = anaMenuAktif ? aktifMavi : pasifGri;
            BtnTabAnaMenu.BorderBrush = anaMenuAktif ? aktifMavi : Brushes.Transparent;

            BtnTabSiparisOlustur.Foreground = !anaMenuAktif ? aktifMavi : pasifGri;
            BtnTabSiparisOlustur.BorderBrush = !anaMenuAktif ? aktifMavi : Brushes.Transparent;
        }

        private void BtnTabAnaMenu_Click(object sender, RoutedEventArgs e) => SekmeGecis(true);
        private void BtnTabSiparisOlustur_Click(object sender, RoutedEventArgs e) => SekmeGecis(false);

        private void BtnSepeteEkle_Click(object sender, RoutedEventArgs e)
        {
            if (LstCikisNoktalari.SelectedItem is not CikisNoktasiItem secilenYer)
            {
                MessageBox.Show("Lütfen bir çıkış noktası seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DpIstenenTarih.SelectedDate is null)
            {
                MessageBox.Show("Lütfen istenen teslim tarihini seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string tonMetin = TxtTon.Text.Trim().Replace(',', '.');
            if (!double.TryParse(tonMetin, NumberStyles.Any, CultureInfo.InvariantCulture, out double ton) || ton <= 0)
            {
                MessageBox.Show("Lütfen sıfırdan büyük geçerli bir ton değeri girin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Ayni talepte tum yuklerin tek bir guzergahtan cikmasi DB yapisina uygundur
            if (_sepet.Count > 0 && _sepet[0].GuzergahId != secilenYer.GuzergahId)
            {
                MessageBox.Show("Aynı taşıma talebinde yalnızca tek bir çıkış noktasından yük ekleyebilirsiniz. Farklı nokta için önce mevcut sepeti onaylayın veya boşaltın.",
                    "Güzergah Uyarısı", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _sepet.Add(new SepetKalemi
            {
                GuzergahId = secilenYer.GuzergahId,
                CikisNoktasi = secilenYer.Ad,
                YukTipi = RbBlok.IsChecked == true ? "Blok" : "PlakaPaleti",
                AgirlikTon = ton,
                IstenenTarih = DpIstenenTarih.SelectedDate.Value
            });

            TxtTon.Clear();
            SepetGuncelle();
        }

        private void BtnSepettenSil_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is SepetKalemi kalem)
            {
                _sepet.Remove(kalem);
                SepetGuncelle();
            }
        }

        private void BtnSepetiBosalt_Click(object sender, RoutedEventArgs e)
        {
            _sepet.Clear();
            SepetGuncelle();
        }

        private void BtnSepetiOnayla_Click(object sender, RoutedEventArgs e)
        {
            if (_sepet.Count == 0)
            {
                MessageBox.Show("Onaylamak için sepete en az bir yük kalemi ekleyin.", "Sepet Boş", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // TODO: Burada TasimaTalebi ve bagli YukKalemi satirlari SQLite'a kaydedilecek
            var ilk = _sepet[0];
            _siparisler.Insert(0, new SiparisOzetSatiri
            {
                TalepNo = $"TLP-{_sayac++}",
                CikisNoktasi = ilk.CikisNoktasi,
                IstenenTarih = ilk.IstenenTarih.ToString("dd.MM.yyyy"),
                KalemSayisi = _sepet.Count,
                ToplamTon = _sepet.Sum(x => x.AgirlikTon),
                Durum = "Beklemede"
            });

            _sepet.Clear();
            SepetGuncelle();
            SekmeGecis(true);
            MessageBox.Show("Taşıma talebiniz oluşturuldu ve sevk planlamaya iletildi.", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void SepetGuncelle()
        {
            double toplamTon = _sepet.Sum(x => x.AgirlikTon);
            TxtSepetToplamTon.Text = $"{toplamTon:0.##} t";
            TxtSepetOzet.Text = _sepet.Count == 0 ? "Henüz yük kalemi eklenmedi" : $"{_sepet.Count} yük kalemi eklendi";
            TxtSepetBos.Visibility = _sepet.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void BtnCikisYap_Click(object sender, RoutedEventArgs e)
        {
            var girisPenceresi = new GirisPenceresi();
            girisPenceresi.Show();
            this.Close();
        }
    }
}