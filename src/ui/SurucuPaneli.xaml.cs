using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AkdagMermerLojistikSistemi.ui
{
    public partial class SurucuPaneli : Window
    {
        // Gecici aktif sefer verileri (Repository baglaninca SQLite Sefer/Cekici/Dorse tablolarindan dolacak)
        private string _seferDurumu = "Planlandi"; // Planlandi | Yolda | Tamamlandi
        private string _tirPlaka = "48 ABC 101";
        private double _aracGuncelKm = 148520;
        private double _planlananTon = 22.5;
        private double _guzergahMesafeKm = 185;
        private double _kalanSurusSaat = 9.0;
        private double _cikisKm = 0;
        private DateTime? _gerceklesenBaslangic;
        private const double VarsayilanMotorinFiyatiTL = 45.0; // MaliyetParametresi'nden gelecek

        public SurucuPaneli()
        {
            InitializeComponent();
            VerileriEkranaYukle();
            SekmeGecis(anaMenuAktif: true);
        }

        private void VerileriEkranaYukle()
        {
            TxtTirPlaka.Text = _tirPlaka;
            TxtGuncelKm.Text = $"{_aracGuncelKm:N0} km";
            TxtToplamAgirlik.Text = $"{_planlananTon:0.##} ton";
            TxtKalanSurus.Text = $"{_kalanSurusSaat:0.#} Saat";

            TxtCikisKm.Text = _aracGuncelKm.ToString("0", CultureInfo.InvariantCulture);
            TxtKantarAgirlik.Text = _planlananTon.ToString("0.##", CultureInfo.InvariantCulture);

            TxtYakitPlaka.Text = _tirPlaka;
            TxtYakitKm.Text = _aracGuncelKm.ToString("0", CultureInfo.InvariantCulture);
            TxtYakitKmBilgi.Text = $"Mevcut sayaç: {_aracGuncelKm:N0} km (daha küçük değer girilemez)";
        }

        private void SekmeGecis(bool anaMenuAktif)
        {
            PanelAnaMenu.Visibility = anaMenuAktif ? Visibility.Visible : Visibility.Collapsed;
            PanelYakitAlma.Visibility = anaMenuAktif ? Visibility.Collapsed : Visibility.Visible;

            var aktifMavi = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#38BDF8"));
            var pasifGri = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#94A3B8"));

            BtnTabAnaMenu.Foreground = anaMenuAktif ? aktifMavi : pasifGri;
            BtnTabAnaMenu.BorderBrush = anaMenuAktif ? aktifMavi : Brushes.Transparent;

            BtnTabYakitAlma.Foreground = !anaMenuAktif ? aktifMavi : pasifGri;
            BtnTabYakitAlma.BorderBrush = !anaMenuAktif ? aktifMavi : Brushes.Transparent;
        }

        private void BtnTabAnaMenu_Click(object sender, RoutedEventArgs e) => SekmeGecis(true);
        private void BtnTabYakitAlma_Click(object sender, RoutedEventArgs e) => SekmeGecis(false);

        private void TxtKantarAgirlik_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (TxtKantarUyari == null) return;

            string metin = TxtKantarAgirlik.Text.Trim().Replace(',', '.');
            if (!double.TryParse(metin, NumberStyles.Any, CultureInfo.InvariantCulture, out double kantar) || kantar <= 0)
            {
                TxtKantarUyari.Text = "Geçerli bir kantar ağırlığı (ton) girin.";
                TxtKantarUyari.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#94A3B8"));
                return;
            }

            double sapmaOrani = Math.Abs(kantar - _planlananTon) / _planlananTon;
            if (sapmaOrani > 0.05)
            {
                TxtKantarUyari.Text = $"⚠ Dikkat: Plandan %{(sapmaOrani * 100):0.#} sapma var (>%5). Bu kayıt sistem tarafından işaretlenecektir.";
                TxtKantarUyari.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F59E0B"));
            }
            else
            {
                TxtKantarUyari.Text = $"✓ Kantar ağırlığı planla uyumlu (Sapma: %{(sapmaOrani * 100):0.#}).";
                TxtKantarUyari.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#34D399"));
            }
        }

        private void BtnSeferAksiyon_Click(object sender, RoutedEventArgs e)
        {
            if (_seferDurumu == "Planlandi")
            {
                // 1) Cikis KM ve Kantar dogrulamasi
                if (!SayiOku(TxtCikisKm.Text, out double cikisKm) || cikisKm < _aracGuncelKm)
                {
                    MessageBox.Show($"Çıkış kilometresi aracın güncel kilometresinden ({_aracGuncelKm:N0} km) küçük olamaz.",
                        "KM Tutarlılık Hatası", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!SayiOku(TxtKantarAgirlik.Text, out double kantarTon) || kantarTon <= 0)
                {
                    MessageBox.Show("Lütfen geçerli bir kantar ağırlığı (ton) girin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // TODO: SQLite Sefer UPDATE (GerceklesenBaslangic = Now, CikisKm, KantarAgirlikTon, Durum = 'Yolda')
                _cikisKm = cikisKm;
                _aracGuncelKm = cikisKm;
                _gerceklesenBaslangic = DateTime.Now;
                _seferDurumu = "Yolda";

                // Arayuzu 'Yolda' moduna gecir
                TxtSeferDurum.Text = "YOLDA";
                TxtSeferDurum.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F59E0B"));
                BadgeSeferDurum.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#451A03"));
                BadgeSeferDurum.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D97706"));

                TxtGercekBaslangic.Text = _gerceklesenBaslangic.Value.ToString("dd.MM.yyyy HH:mm");
                TxtVarisKm.Text = (_cikisKm + _guzergahMesafeKm).ToString("0", CultureInfo.InvariantCulture);
                TxtAksiyonAciklama.Text = "Sefer devam ediyor. Varış noktasına ulaştığınızda güncel kilometreyi girip seferi tamamlayın.";

                PanelBaslatForm.Visibility = Visibility.Collapsed;
                PanelBitirForm.Visibility = Visibility.Visible;
                BtnSeferAksiyon.Content = "Seferi Tamamla";

                GuncelKmEkranlariniYenile();
            }
            else if (_seferDurumu == "Yolda")
            {
                if (!SayiOku(TxtVarisKm.Text, out double varisKm) || varisKm < _cikisKm)
                {
                    MessageBox.Show($"Varış kilometresi çıkış kilometresinden ({_cikisKm:N0} km) küçük olamaz.",
                        "KM Tutarlılık Hatası", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // TODO: SQLite Sefer UPDATE (GerceklesenBitis = Now, VarisKm, Durum = 'Tamamlandi') ve Cekici.GuncelKm UPDATE
                DateTime bitisZamani = DateTime.Now;
                double gidilenKm = varisKm - _cikisKm;
                _aracGuncelKm = varisKm;
                _seferDurumu = "Tamamlandi";

                TxtSeferDurum.Text = "TAMAMLANDI";
                TxtSeferDurum.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#34D399"));
                BadgeSeferDurum.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#064E3B"));
                BadgeSeferDurum.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#10B981"));

                TxtAksiyonAciklama.Text = "Bu sefer kapatıldı.";
                TxtTamamlandiDetay.Text =
                    $"Başlangıç: {_gerceklesenBaslangic:HH:mm}\n" +
                    $"Bitiş: {bitisZamani:HH:mm}\n" +
                    $"Gidilen Mesafe: {gidilenKm:N0} km\n" +
                    $"Yeni Araç KM: {_aracGuncelKm:N0} km";

                PanelBitirForm.Visibility = Visibility.Collapsed;
                PanelTamamlandiOzet.Visibility = Visibility.Visible;
                BtnSeferAksiyon.Content = "Sefer Tamamlandı";
                BtnSeferAksiyon.IsEnabled = false;

                GuncelKmEkranlariniYenile();
            }
        }

        private void TxtYakitLitre_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (TxtYakitTutar == null) return;
            if (SayiOku(TxtYakitLitre.Text, out double litre) && litre > 0)
            {
                TxtYakitTutar.Text = (litre * VarsayilanMotorinFiyatiTL).ToString("0.##", CultureInfo.InvariantCulture);
            }
        }

        private void BtnYakitAl_Click(object sender, RoutedEventArgs e)
        {
            if (!SayiOku(TxtYakitLitre.Text, out double litre) || litre <= 0)
            {
                MessageBox.Show("Lütfen sıfırdan büyük bir mazot miktarı (Litre) girin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!SayiOku(TxtYakitTutar.Text, out double tutar) || tutar <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir tutar (TL) girin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!SayiOku(TxtYakitKm.Text, out double km) || km < _aracGuncelKm)
            {
                MessageBox.Show($"Girilen KM sayacı aracın mevcut kilometresinden ({_aracGuncelKm:N0} km) küçük olamaz.",
                    "KM Tutarlılık Hatası", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // TODO: SQLite YakitKaydi INSERT ve Cekici.GuncelKm UPDATE
            _aracGuncelKm = km;
            GuncelKmEkranlariniYenile();

            TxtSonYakitOzeti.Text = $"Son kayıt ({DateTime.Now:HH:mm}): {_tirPlaka} • {litre:0.##} L • {tutar:N0} TL • {km:N0} km";
            TxtYakitLitre.Clear();
            TxtYakitTutar.Clear();

            MessageBox.Show("Yakıt kaydı başarıyla oluşturuldu.", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void GuncelKmEkranlariniYenile()
        {
            TxtGuncelKm.Text = $"{_aracGuncelKm:N0} km";
            TxtYakitKm.Text = _aracGuncelKm.ToString("0", CultureInfo.InvariantCulture);
            TxtYakitKmBilgi.Text = $"Mevcut sayaç: {_aracGuncelKm:N0} km (daha küçük değer girilemez)";
        }

        private static bool SayiOku(string metin, out double deger)
        {
            return double.TryParse(metin.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out deger);
        }

        private void BtnCikisYap_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Giris ekranina donulecek
            Close();
        }
    }
}