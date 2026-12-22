using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AkdagMermerLojistikSistemi.data;
using Microsoft.Data.Sqlite;

namespace AkdagMermerLojistikSistemi.ui
{
    public partial class BakimSorumlusuPenceresi : Window
    {
        private double _yakitBirimFiyati = 45.0;

        public BakimSorumlusuPenceresi(string kullaniciAdi = "")
        {
            InitializeComponent();

            TxtKullaniciBaslik.Text = string.IsNullOrWhiteSpace(kullaniciAdi)
                ? "Bakım Sorumlusu"
                : $"Bakım Sorumlusu - {kullaniciAdi.Trim()}";

            DpTarih.SelectedDate = DateTime.Today;
            DpYakitTarih.SelectedDate = DateTime.Today;

            DbInitializer.VeritabaniniKur();
            TumVerileriYukle();
        }

        private void TumVerileriYukle()
        {
            try
            {
                using var baglanti = DatabaseConnection.BaglantiOlustur();

                // 0. Güncel Yakıt Birim Fiyatı (MaliyetParametresi tablosundan)
                using (var cmd = baglanti.CreateCommand())
                {
                    cmd.CommandText = "SELECT Deger FROM MaliyetParametresi WHERE Anahtar = 'YakitBirimFiyatiTL';";
                    var sonuc = cmd.ExecuteScalar();
                    if (sonuc != null && sonuc != DBNull.Value)
                        _yakitBirimFiyati = Convert.ToDouble(sonuc);
                }
                LblYakitTutar.Text = $"Toplam Tutar ({_yakitBirimFiyati:N1} TL/L)";

                // 1. Çekiciler
                var cekiciler = new List<CekiciItem>();
                using (var cmd = baglanti.CreateCommand())
                {
                    cmd.CommandText = "SELECT Id, Plaka, ModelYili, GuncelKm, AktifMi FROM Cekici ORDER BY Plaka;";
                    using var r = cmd.ExecuteReader();
                    while (r.Read())
                    {
                        cekiciler.Add(new CekiciItem
                        {
                            Id = r.GetInt32(0),
                            Plaka = r.GetString(1),
                            ModelYili = r.GetInt32(2),
                            GuncelKm = r.GetDouble(3),
                            AktifMi = r.GetInt32(4) == 1
                        });
                    }
                }

                CmbPlaka.ItemsSource = cekiciler;
                CmbYakitPlaka.ItemsSource = cekiciler;
                if (cekiciler.Count > 0)
                {
                    if (CmbPlaka.SelectedIndex < 0) CmbPlaka.SelectedIndex = 0;
                    if (CmbYakitPlaka.SelectedIndex < 0) CmbYakitPlaka.SelectedIndex = 0;
                }
                DgAracDurumu.ItemsSource = cekiciler;

                // 2. Bakım Kayıtları
                var bakimlar = new List<BakimDbSatir>();
                using (var cmd = baglanti.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT b.Id, b.CekiciId, c.Plaka, b.KayitTipi, b.BaslangicTarihi,
                               COALESCE(b.BitisTarihi, '-'), b.KmSayaci, b.Maliyet, b.Durum, COALESCE(b.Aciklama, '-')
                        FROM BakimKaydi b
                        INNER JOIN Cekici c ON c.Id = b.CekiciId
                        ORDER BY b.Id DESC;";
                    using var r = cmd.ExecuteReader();
                    while (r.Read())
                    {
                        bakimlar.Add(new BakimDbSatir
                        {
                            Id = r.GetInt32(0),
                            CekiciId = r.GetInt32(1),
                            Plaka = r.GetString(2),
                            KayitTipi = r.GetString(3),
                            BaslangicTarihi = r.GetString(4),
                            BitisTarihi = r.GetString(5),
                            KmSayaci = r.GetDouble(6),
                            Maliyet = r.GetDouble(7),
                            Durum = r.GetString(8),
                            Aciklama = r.GetString(9)
                        });
                    }
                }

                var devamEdenler = bakimlar.Where(x => x.Durum == "DevamEdiyor" || x.Durum == "Planlandi").ToList();
                var tamamlananlar = bakimlar.Where(x => x.Durum == "Tamamlandi").ToList();

                DgDevamEdenler.ItemsSource = devamEdenler;
                DgSonKayitlar.ItemsSource = devamEdenler;
                DgTumGecmis.ItemsSource = tamamlananlar;

                // 3. Bakım Planları
                var planlar = new List<BakimPlaniItem>();
                using (var cmd = baglanti.CreateCommand())
                {
                    cmd.CommandText = "SELECT BakimTuru, KmEsigi, GunEsigi, TahminiMaliyet FROM BakimPlani ORDER BY Id;";
                    using var r = cmd.ExecuteReader();
                    while (r.Read())
                    {
                        planlar.Add(new BakimPlaniItem
                        {
                            BakimTuru = r.GetString(0),
                            KmEsigi = r.GetDouble(1),
                            GunEsigi = r.GetInt32(2),
                            TahminiMaliyet = r.GetDouble(3)
                        });
                    }
                }
                DgBakimPlanlari.ItemsSource = planlar;

                // 4. Yakıt Kayıtları
                var yakitlar = new List<YakitDbSatir>();
                using (var cmd = baglanti.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT y.Tarih, c.Plaka, y.Litre, y.Tutar, y.KmSayaci
                        FROM YakitKaydi y
                        INNER JOIN Cekici c ON c.Id = y.CekiciId
                        ORDER BY y.Id DESC;";
                    using var r = cmd.ExecuteReader();
                    while (r.Read())
                    {
                        yakitlar.Add(new YakitDbSatir
                        {
                            Tarih = r.GetString(0),
                            Plaka = r.GetString(1),
                            Litre = r.GetDouble(2),
                            Tutar = r.GetDouble(3),
                            KmSayaci = r.GetDouble(4)
                        });
                    }
                }
                DgYakitKayitlari.ItemsSource = yakitlar;

                // KPI Kartları
                TxtKpiServisteki.Text = $"{devamEdenler.Count} Kayıt";
                TxtKpiToplamArac.Text = $"{cekiciler.Count} Araç";
                TxtKpiTamamlanan.Text = $"{tamamlananlar.Count} Kayıt";
                TxtKpiToplamMaliyet.Text = $"Toplam: {tamamlananlar.Sum(x => x.Maliyet):N0} TL";
                TxtKpiYakitGider.Text = $"{yakitlar.Sum(x => x.Tutar):N0} TL";
                TxtKpiYakitLitre.Text = $"Toplam: {yakitlar.Sum(x => x.Litre):N0} L";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veriler yüklenirken hata oluştu:\n{ex.Message}", "Veritabanı Hatası", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TxtYakitLitre_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (TxtYakitTutar == null) return;

            if (double.TryParse(TxtYakitLitre.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double litre) && litre > 0)
            {
                double tutar = litre * _yakitBirimFiyati;
                TxtYakitTutar.Text = tutar.ToString("0.00", CultureInfo.InvariantCulture);
            }
            else
            {
                TxtYakitTutar.Text = "";
            }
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
            SayfaAracDurumu.Visibility = Visibility.Collapsed;
            SayfaYakit.Visibility = Visibility.Collapsed;

            string hedef = tiklanan.Tag?.ToString() ?? "SayfaGenelBakis";
            if (FindName(hedef) is UIElement sayfa)
                sayfa.Visibility = Visibility.Visible;
        }

        private void BtnKayitEkle_Click(object sender, RoutedEventArgs e)
        {
            if (CmbPlaka.SelectedItem is not CekiciItem seciliArac)
            {
                MessageBox.Show("Lütfen bir araç seçin. (Cekici tablosunda araç olduğundan emin olun.)", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string tip = (CmbKayitTipi.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "PlanliBakim";
            string tarih = (DpTarih.SelectedDate ?? DateTime.Today).ToString("yyyy-MM-dd");
            string aciklama = string.IsNullOrWhiteSpace(TxtAciklama.Text) ? "" : TxtAciklama.Text.Trim();

            double.TryParse(TxtKm.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double km);
            double.TryParse(TxtMaliyet.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double maliyet);
            int.TryParse(TxtServisGun.Text.Trim(), out int servisGun);
            if (km < 0) km = 0;
            if (maliyet < 0) maliyet = 0;
            if (servisGun < 0) servisGun = 0;

            try
            {
                using var baglanti = DatabaseConnection.BaglantiOlustur();
                using var tx = baglanti.BeginTransaction();

                using (var cmd = baglanti.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
                        INSERT INTO BakimKaydi (CekiciId, KayitTipi, BaslangicTarihi, KmSayaci, Maliyet, ServisteKalinanGun, Durum, Aciklama)
                        VALUES ($cekiciId, $tip, $tarih, $km, $maliyet, $gun, 'DevamEdiyor', $aciklama);";
                    cmd.Parameters.AddWithValue("$cekiciId", seciliArac.Id);
                    cmd.Parameters.AddWithValue("$tip", tip);
                    cmd.Parameters.AddWithValue("$tarih", tarih);
                    cmd.Parameters.AddWithValue("$km", km);
                    cmd.Parameters.AddWithValue("$maliyet", maliyet);
                    cmd.Parameters.AddWithValue("$gun", servisGun);
                    cmd.Parameters.AddWithValue("$aciklama", string.IsNullOrEmpty(aciklama) ? DBNull.Value : aciklama);
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = baglanti.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = "UPDATE Cekici SET AktifMi = 0 WHERE Id = $id;";
                    cmd.Parameters.AddWithValue("$id", seciliArac.Id);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();

                TxtKm.Clear();
                TxtMaliyet.Clear();
                TxtAciklama.Clear();
                TumVerileriYukle();

                MessageBox.Show("Bakım/arıza kaydı SQLite veritabanına eklendi.", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kayıt eklenirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnTamamlandiYap_Click(object sender, RoutedEventArgs e)
        {
            if (DgSonKayitlar.SelectedItem is not BakimDbSatir secili)
            {
                MessageBox.Show("Lütfen tablodan bir kayıt seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using var baglanti = DatabaseConnection.BaglantiOlustur();
                using var tx = baglanti.BeginTransaction();

                using (var cmd = baglanti.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
                        UPDATE BakimKaydi
                        SET Durum = 'Tamamlandi', BitisTarihi = $bitis
                        WHERE Id = $id;";
                    cmd.Parameters.AddWithValue("$bitis", DateTime.Today.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("$id", secili.Id);
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = baglanti.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
                        SELECT COUNT(*) FROM BakimKaydi
                        WHERE CekiciId = $cekiciId AND Durum IN ('Planlandi', 'DevamEdiyor');";
                    cmd.Parameters.AddWithValue("$cekiciId", secili.CekiciId);
                    long aktifSayi = (long)(cmd.ExecuteScalar() ?? 0);

                    if (aktifSayi == 0)
                    {
                        using var updateCmd = baglanti.CreateCommand();
                        updateCmd.Transaction = tx;
                        updateCmd.CommandText = "UPDATE Cekici SET AktifMi = 1 WHERE Id = $id;";
                        updateCmd.Parameters.AddWithValue("$id", secili.CekiciId);
                        updateCmd.ExecuteNonQuery();
                    }
                }

                tx.Commit();
                TumVerileriYukle();

                MessageBox.Show($"{secili.Plaka} plakalı kayıt tamamlandı ve Bakım Geçmişi'ne taşındı.",
                                "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Güncelleme hatası:\n{ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnYakitEkle_Click(object sender, RoutedEventArgs e)
        {
            if (CmbYakitPlaka.SelectedItem is not CekiciItem seciliArac)
            {
                MessageBox.Show("Lütfen bir araç seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!double.TryParse(TxtYakitLitre.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double litre) || litre <= 0)
            {
                MessageBox.Show("Litre 0'dan büyük olmalıdır.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            double tutar = litre * _yakitBirimFiyati;
            double.TryParse(TxtYakitKm.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double km);
            if (km < 0) km = 0;

            string tarih = (DpYakitTarih.SelectedDate ?? DateTime.Today).ToString("yyyy-MM-dd");

            try
            {
                using var baglanti = DatabaseConnection.BaglantiOlustur();
                using var cmd = baglanti.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO YakitKaydi (CekiciId, Tarih, Litre, Tutar, KmSayaci)
                    VALUES ($cekiciId, $tarih, $litre, $tutar, $km);";
                cmd.Parameters.AddWithValue("$cekiciId", seciliArac.Id);
                cmd.Parameters.AddWithValue("$tarih", tarih);
                cmd.Parameters.AddWithValue("$litre", litre);
                cmd.Parameters.AddWithValue("$tutar", tutar);
                cmd.Parameters.AddWithValue("$km", km);
                cmd.ExecuteNonQuery();

                TxtYakitLitre.Clear();
                TxtYakitTutar.Clear();
                TxtYakitKm.Clear();
                TumVerileriYukle();

                MessageBox.Show("Yakıt kaydı SQLite veritabanına eklendi.", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Yakıt kaydı eklenirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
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

    public class CekiciItem
    {
        public int Id { get; set; }
        public string Plaka { get; set; } = "";
        public int ModelYili { get; set; }
        public double GuncelKm { get; set; }
        public bool AktifMi { get; set; }

        public string GuncelKmYazi => $"{GuncelKm:N0} km";
        public string DurumYazi => AktifMi ? "Aktif (Filoda)" : "Pasif / Serviste";
    }

    public class BakimDbSatir
    {
        public int Id { get; set; }
        public int CekiciId { get; set; }
        public string Plaka { get; set; } = "";
        public string KayitTipi { get; set; } = "";
        public string BaslangicTarihi { get; set; } = "";
        public string BitisTarihi { get; set; } = "";
        public double KmSayaci { get; set; }
        public double Maliyet { get; set; }
        public string Durum { get; set; } = "";
        public string Aciklama { get; set; } = "";

        public string KmYazi => $"{KmSayaci:N0} km";
        public string MaliyetYazi => $"{Maliyet:N0} TL";
    }

    public class BakimPlaniItem
    {
        public string BakimTuru { get; set; } = "";
        public double KmEsigi { get; set; }
        public int GunEsigi { get; set; }
        public double TahminiMaliyet { get; set; }

        public string KmEsigiYazi => $"{KmEsigi:N0} km";
        public string GunEsigiYazi => $"{GunEsigi} Gün";
        public string MaliyetYazi => $"{TahminiMaliyet:N0} TL";
    }

    public class YakitDbSatir
    {
        public string Tarih { get; set; } = "";
        public string Plaka { get; set; } = "";
        public double Litre { get; set; }
        public double Tutar { get; set; }
        public double KmSayaci { get; set; }

        public string LitreYazi => $"{Litre:N0} L";
        public string TutarYazi => $"{Tutar:N0} TL";
        public string KmYazi => $"{KmSayaci:N0} km";
    }
}