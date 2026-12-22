using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AkdagMermerLojistikSistemi.ui
{
    public partial class SevkPlanlayiciPaneli : Window
    {
        // Ekrana ozel gecici modeller (Repository baglaninca SQLite'dan dolacak)
        public class TalepOzet
        {
            public int Id { get; set; }
            public string TalepNo { get; set; } = string.Empty;
            public string Nereden { get; set; } = string.Empty;
            public string Nereye { get; set; } = string.Empty;
            public string YukTipi { get; set; } = "Blok";
            public double ToplamTon { get; set; }
            public double MesafeKm { get; set; }
            public double KendiFiloTahminiMaliyet { get; set; }
            public DateTime IstenenTarih { get; set; }
            public string Durum { get; set; } = "Beklemede";
            public string AtananKanal { get; set; } = "Henüz Atanmadı";

            public string GuzergahBaslik => $"{Nereden} → {Nereye}";
            public string TonText => $"{ToplamTon:0.##} ton";
            public string IstenenTarihText => IstenenTarih.ToString("dd.MM.yyyy");
            public string AltOzet => $"{YukTipi} • {ToplamTon:0.##} t • {MesafeKm:0} km • İstenen: {IstenenTarih:dd.MM.yyyy}";
        }

        public class TirSecenek
        {
            public int Id { get; set; }
            public string Plaka { get; set; } = string.Empty;
            public double DaraTon { get; set; }
            public int DingilSayisi { get; set; }
            public double GuncelKm { get; set; }
            public string Gorunum => $"{Plaka}  (Dara: {DaraTon:0.#} t • {DingilSayisi} Dingil)";
        }

        public class DorseSecenek
        {
            public int Id { get; set; }
            public string Plaka { get; set; } = string.Empty;
            public string Tip { get; set; } = string.Empty;
            public double DaraTon { get; set; }
            public double AzamiYukTon { get; set; }
            public int DingilSayisi { get; set; }
            public string Gorunum => $"{Plaka} • {Tip}  (Dara: {DaraTon:0.#} t • Maks Yük: {AzamiYukTon:0.#} t)";
        }

        public class SoforSecenek
        {
            public int Id { get; set; }
            public string AdSoyad { get; set; } = string.Empty;
            public double KalanSurusSaati { get; set; }
            public string Gorunum => $"{AdSoyad}  (Bugün Kalan Sürüş: {KalanSurusSaati:0.#} saat)";
        }

        public class DisTasiyiciSecenek
        {
            public int Id { get; set; }
            public string FirmaAdi { get; set; } = string.Empty;
            public string TarifeTipi { get; set; } = "TonBasi"; // TonBasi | SeferBasi
            public double BirimFiyat { get; set; }
        }

        private readonly ObservableCollection<TalepOzet> _bekleyenSiparisler = new();
        private readonly ObservableCollection<TalepOzet> _tumSiparisler = new();
        private readonly List<TirSecenek> _tirlar = new();
        private readonly List<DorseSecenek> _dorseler = new();
        private readonly List<SoforSecenek> _soforler = new();
        private readonly List<DisTasiyiciSecenek> _firmalar3PL = new();

        private TalepOzet? _seciliTalep;

        public SevkPlanlayiciPaneli()
        {
            InitializeComponent();

            LstBekleyenSiparisler.ItemsSource = _bekleyenSiparisler;
            DgTumSiparisler.ItemsSource = _tumSiparisler;

            OrnekVerileriYukle();
            EkranGoster("AnaMenu");
        }

        private void OrnekVerileriYukle()
        {
            // TODO: SQLite'dan DisTasiyici + DisTasiyiciTarifesi cekilecek
            _firmalar3PL.Add(new DisTasiyiciSecenek { Id = 1, FirmaAdi = "Ege Ağır Nakliyat (3PL)", TarifeTipi = "TonBasi", BirimFiyat = 540 });
            _firmalar3PL.Add(new DisTasiyiciSecenek { Id = 2, FirmaAdi = "Muğla Trans Lojistik (3PL)", TarifeTipi = "SeferBasi", BirimFiyat = 11800 });

            CmbAna3PLFirma.ItemsSource = _firmalar3PL;
            CmbAna3PLFirma.SelectedIndex = 0;

            Cmb3PLFirmaSec.ItemsSource = _firmalar3PL;
            Cmb3PLFirmaSec.SelectedIndex = 0;

            // TODO: SQLite'dan bakimda olmayan musait araclar ve soforler cekilecek
            _tirlar.Add(new TirSecenek { Id = 1, Plaka = "48 ABC 101", DaraTon = 8.2, DingilSayisi = 2, GuncelKm = 148520 });
            _tirlar.Add(new TirSecenek { Id = 2, Plaka = "48 GUL 303", DaraTon = 9.0, DingilSayisi = 3, GuncelKm = 94210 });

            _dorseler.Add(new DorseSecenek { Id = 1, Plaka = "48 D 011", Tip = "BlokDorse", DaraTon = 6.8, AzamiYukTon = 26.0, DingilSayisi = 3 });
            _dorseler.Add(new DorseSecenek { Id = 2, Plaka = "48 D 024", Tip = "PlakaDorse", DaraTon = 6.2, AzamiYukTon = 25.0, DingilSayisi = 3 });

            _soforler.Add(new SoforSecenek { Id = 1, AdSoyad = "Ahmet Yılmaz", KalanSurusSaati = 9.0 });
            _soforler.Add(new SoforSecenek { Id = 2, AdSoyad = "Mehmet Kaya", KalanSurusSaati = 6.5 });
            _soforler.Add(new SoforSecenek { Id = 3, AdSoyad = "Hasan Demir", KalanSurusSaati = 9.0 });

            CmbUygunTir.ItemsSource = _tirlar;
            CmbUygunDorse.ItemsSource = _dorseler;
            CmbUygunSofor.ItemsSource = _soforler;

            // TODO: SQLite TasimaTalebi tablosundan cekilecek
            var t1 = new TalepOzet
            {
                Id = 201,
                TalepNo = "TLP-201",
                Nereden = "Ocak 1 (Milas)",
                Nereye = "İzmir",
                YukTipi = "Blok",
                ToplamTon = 22.5,
                MesafeKm = 185,
                KendiFiloTahminiMaliyet = 9850,
                IstenenTarih = DateTime.Today.AddDays(1),
                Durum = "Beklemede"
            };
            var t2 = new TalepOzet
            {
                Id = 202,
                TalepNo = "TLP-202",
                Nereden = "Ocak 2 (Yatağan)",
                Nereye = "Antalya",
                YukTipi = "Blok",
                ToplamTon = 26.5,
                MesafeKm = 310,
                KendiFiloTahminiMaliyet = 14900,
                IstenenTarih = DateTime.Today.AddDays(2),
                Durum = "Beklemede"
            };
            var t3 = new TalepOzet
            {
                Id = 203,
                TalepNo = "TLP-203",
                Nereden = "Fabrika (Milas)",
                Nereye = "Aydın",
                YukTipi = "Plaka Paleti",
                ToplamTon = 18.0,
                MesafeKm = 105,
                KendiFiloTahminiMaliyet = 6200,
                IstenenTarih = DateTime.Today,
                Durum = "Yolda",
                AtananKanal = "Kendi Filo (48 ABC 101)"
            };

            _bekleyenSiparisler.Add(t1);
            _bekleyenSiparisler.Add(t2);

            _tumSiparisler.Add(t1);
            _tumSiparisler.Add(t2);
            _tumSiparisler.Add(t3);
        }

        private void EkranGoster(string ekran)
        {
            PanelAnaMenu.Visibility = ekran == "AnaMenu" ? Visibility.Visible : Visibility.Collapsed;
            PanelSiparisler.Visibility = ekran == "Siparisler" ? Visibility.Visible : Visibility.Collapsed;
            PanelFiloyaVer.Visibility = ekran == "FiloyaVer" ? Visibility.Visible : Visibility.Collapsed;
            Panel3PLVer.Visibility = ekran == "3PLVer" ? Visibility.Visible : Visibility.Collapsed;

            // Alt atama ekranlarindayken ust sekme cubugunu gizle ki odak bozulmasin
            NavBarBorder.Visibility = (ekran == "AnaMenu" || ekran == "Siparisler") ? Visibility.Visible : Visibility.Collapsed;

            var aktifMavi = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#38BDF8"));
            var pasifGri = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#94A3B8"));

            BtnTabAnaMenu.Foreground = ekran == "AnaMenu" ? aktifMavi : pasifGri;
            BtnTabAnaMenu.BorderBrush = ekran == "AnaMenu" ? aktifMavi : Brushes.Transparent;

            BtnTabSiparisler.Foreground = ekran == "Siparisler" ? aktifMavi : pasifGri;
            BtnTabSiparisler.BorderBrush = ekran == "Siparisler" ? aktifMavi : Brushes.Transparent;
        }

        private void BtnTabAnaMenu_Click(object sender, RoutedEventArgs e) => EkranGoster("AnaMenu");
        private void BtnTabSiparisler_Click(object sender, RoutedEventArgs e) => EkranGoster("Siparisler");
        private void BtnGeriDon_Click(object sender, RoutedEventArgs e) => EkranGoster("AnaMenu");

        private void LstBekleyenSiparisler_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _seciliTalep = LstBekleyenSiparisler.SelectedItem as TalepOzet;
            MaliyetKarsilastirmasiniGuncelle();
        }

        private void CmbAna3PLFirma_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            MaliyetKarsilastirmasiniGuncelle();
        }

        private double Hesapla3PLTutar(TalepOzet talep, DisTasiyiciSecenek firma)
        {
            return firma.TarifeTipi == "TonBasi"
                ? talep.ToplamTon * firma.BirimFiyat
                : firma.BirimFiyat;
        }

        private void MaliyetKarsilastirmasiniGuncelle()
        {
            if (_seciliTalep == null || CmbAna3PLFirma.SelectedItem is not DisTasiyiciSecenek firma)
            {
                TxtFiloTutar.Text = "—";
                Txt3PLTutar.Text = "—";
                TxtFiloDetay.Text = "Karşılaştırmayı görmek için soldan bir sipariş seçin.";
                Txt3PLDetay.Text = "Karşılaştırmayı görmek için soldan bir sipariş seçin.";
                BadgeFiloOneri.Visibility = Visibility.Collapsed;
                Badge3PLOneri.Visibility = Visibility.Collapsed;
                BtnFiloyaVer.IsEnabled = false;
                Btn3PLVer.IsEnabled = false;
                return;
            }

            double filoTutar = _seciliTalep.KendiFiloTahminiMaliyet;
            double tutar3PL = Hesapla3PLTutar(_seciliTalep, firma);

            TxtFiloTutar.Text = $"{filoTutar:N0} TL";
            TxtFiloDetay.Text =
                $"Güzergah: {_seciliTalep.GuzergahBaslik}\n" +
                $"Toplam Yük: {_seciliTalep.ToplamTon:0.##} ton ({_seciliTalep.YukTipi})\n" +
                $"Gidiş + Boş Dönüş: {_seciliTalep.MesafeKm * 2:0} km";

            Txt3PLTutar.Text = $"{tutar3PL:N0} TL";
            string tarifeAciklama = firma.TarifeTipi == "TonBasi"
                ? $"Ton Başı ({firma.BirimFiyat:N0} TL/t × {_seciliTalep.ToplamTon:0.##} t)"
                : $"Sefer Başı Sabit ({firma.BirimFiyat:N0} TL)";
            Txt3PLDetay.Text =
                $"Firma: {firma.FirmaAdi}\n" +
                $"Tarife: {tarifeAciklama}\n" +
                $"Fark: {(tutar3PL - filoTutar):+N0;-N0;0} TL";

            BadgeFiloOneri.Visibility = filoTutar <= tutar3PL ? Visibility.Visible : Visibility.Collapsed;
            Badge3PLOneri.Visibility = tutar3PL < filoTutar ? Visibility.Visible : Visibility.Collapsed;

            BtnFiloyaVer.IsEnabled = true;
            Btn3PLVer.IsEnabled = true;
        }

        // EKRAN 3: FILOYA VER ACILISI
        private void BtnFiloyaVer_Click(object sender, RoutedEventArgs e)
        {
            if (_seciliTalep == null) return;

            TxtFiloTalepNo.Text = _seciliTalep.TalepNo;
            TxtFiloNereden.Text = _seciliTalep.Nereden;
            TxtFiloNereye.Text = _seciliTalep.Nereye;
            TxtFiloTon.Text = $"{_seciliTalep.ToplamTon:0.##} ton";
            TxtFiloYukDetay.Text = $"Yük Tipi: {_seciliTalep.YukTipi} • Mesafe: {_seciliTalep.MesafeKm:0} km";
            TxtBosDonusKm.Text = $"{_seciliTalep.MesafeKm:0} km";

            DpPlanBaslangic.SelectedDate = _seciliTalep.IstenenTarih;
            DpPlanBitis.SelectedDate = _seciliTalep.IstenenTarih;

            // Sistemin otomatik onerdigi ilk uygun arac/dorse/sofor
            CmbUygunTir.SelectedIndex = 0;
            CmbUygunDorse.SelectedIndex = _seciliTalep.YukTipi == "Blok" ? 0 : 1;
            CmbUygunSofor.SelectedIndex = 0;

            FiloHesaplariniGuncelle();
            EkranGoster("FiloyaVer");
        }

        private void FiloSecimDegisti(object sender, SelectionChangedEventArgs e)
        {
            FiloHesaplariniGuncelle();
        }

        private void FiloHesaplariniGuncelle()
        {
            if (_seciliTalep == null ||
                CmbUygunTir.SelectedItem is not TirSecenek tir ||
                CmbUygunDorse.SelectedItem is not DorseSecenek dorse)
                return;

            TxtAracGuncelKm.Text = $"{tir.GuncelKm:N0} km";

            double toplamBrut = tir.DaraTon + dorse.DaraTon + _seciliTalep.ToplamTon;
            int toplamDingil = tir.DingilSayisi + dorse.DingilSayisi;
            double yasalSinir = toplamDingil >= 6 ? 44.0 : 40.0; // MaliyetParametresi'nden gelecek

            TxtTotalAgirlik.Text = $"{toplamBrut:0.##} ton  (Sınır: {yasalSinir:0} t • {toplamDingil} Dingil)";

            bool agirlikUygun = toplamBrut <= yasalSinir && _seciliTalep.ToplamTon <= dorse.AzamiYukTon;
            if (agirlikUygun)
            {
                TxtAgirlikDurum.Text = "✓ Yasal Sınıra Uygun";
                TxtAgirlikDurum.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#34D399"));
                BtnFiloOnayla.IsEnabled = true;
            }
            else
            {
                TxtAgirlikDurum.Text = "⚠ Yasal Sınır / Dorse Kapasitesi Aşıldı!";
                TxtAgirlikDurum.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F87171"));
                BtnFiloOnayla.IsEnabled = false;
            }
        }

        private void BtnFiloOnayla_Click(object sender, RoutedEventArgs e)
        {
            if (_seciliTalep == null || CmbUygunTir.SelectedItem is not TirSecenek tir || CmbUygunSofor.SelectedItem is not SoforSecenek sofor)
                return;

            // TODO: SQLite Sefer tablosuna INSERT, YukKalemi.SeferId UPDATE, TasimaTalebi.Durum = 'Planlandi'
            _seciliTalep.Durum = "Planlandı";
            _seciliTalep.AtananKanal = $"Kendi Filo ({tir.Plaka} - {sofor.AdSoyad})";

            _bekleyenSiparisler.Remove(_seciliTalep);
            DgTumSiparisler.Items.Refresh();

            MessageBox.Show($"{_seciliTalep.TalepNo} talebi {tir.Plaka} plakalı araca ve {sofor.AdSoyad} şoförüne başarıyla atandı.",
                "Sefer Oluşturuldu", MessageBoxButton.OK, MessageBoxImage.Information);

            _seciliTalep = null;
            MaliyetKarsilastirmasiniGuncelle();
            EkranGoster("AnaMenu");
        }

        // EKRAN 4: 3PL'E VER ACILISI
        private void Btn3PLVer_Click(object sender, RoutedEventArgs e)
        {
            if (_seciliTalep == null) return;

            Txt3PLTalepNo.Text = _seciliTalep.TalepNo;
            Txt3PLNereden.Text = _seciliTalep.Nereden;
            Txt3PLNereye.Text = _seciliTalep.Nereye;
            Txt3PLTon.Text = $"{_seciliTalep.ToplamTon:0.##} ton";
            Txt3PLYukDetay.Text = $"Yük Tipi: {_seciliTalep.YukTipi} • Mesafe: {_seciliTalep.MesafeKm:0} km";

            Dp3PLPlanTarih.SelectedDate = _seciliTalep.IstenenTarih;
            Cmb3PLFirmaSec.SelectedIndex = CmbAna3PLFirma.SelectedIndex >= 0 ? CmbAna3PLFirma.SelectedIndex : 0;

            Tutar3PLGuncelle();
            EkranGoster("3PLVer");
        }

        private void Cmb3PLFirmaSec_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Tutar3PLGuncelle();
        }

        private void Tutar3PLGuncelle()
        {
            if (_seciliTalep == null || Cmb3PLFirmaSec.SelectedItem is not DisTasiyiciSecenek firma) return;

            double tutar = Hesapla3PLTutar(_seciliTalep, firma);
            Txt3PLOnayTutar.Text = $"{tutar:N0} TL";
            Txt3PLTarifeBilgi.Text = firma.TarifeTipi == "TonBasi"
                ? $"Tarife: Ton Başı ({firma.BirimFiyat:N0} TL/ton × {_seciliTalep.ToplamTon:0.##} ton)"
                : $"Tarife: Sefer Başı Sabit ({firma.BirimFiyat:N0} TL)";
        }

        private void Btn3PLOnayla_Click(object sender, RoutedEventArgs e)
        {
            if (_seciliTalep == null || Cmb3PLFirmaSec.SelectedItem is not DisTasiyiciSecenek firma) return;

            // TODO: SQLite DisTasiyiciAtamasi tablosuna INSERT, YukKalemi.DisTasiyiciAtamaId UPDATE, TasimaTalebi.Durum = 'Planlandi'
            _seciliTalep.Durum = "Planlandı";
            _seciliTalep.AtananKanal = firma.FirmaAdi;

            _bekleyenSiparisler.Remove(_seciliTalep);
            DgTumSiparisler.Items.Refresh();

            MessageBox.Show($"{_seciliTalep.TalepNo} talebi {firma.FirmaAdi} firmasına başarıyla devredildi.",
                "3PL Ataması Tamamlandı", MessageBoxButton.OK, MessageBoxImage.Information);

            _seciliTalep = null;
            MaliyetKarsilastirmasiniGuncelle();
            EkranGoster("AnaMenu");
        }

        private void BtnCikisYap_Click(object sender, RoutedEventArgs e)
        {
            var GirisPenceresi = new GirisPenceresi();
            GirisPenceresi.Show();
            this.Close();
        }
    }
}