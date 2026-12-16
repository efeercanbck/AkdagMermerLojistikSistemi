using System;
using Microsoft.Data.Sqlite;

namespace AkdagMermerLojistikSistemi.data
{
    // Veritabanini olusturur ve gerekli tablolar ile varsayilan parametreleri ekler
    public static class DbInitializer
    {
        public static void VeritabaniniKur()
        {
            using var baglanti = DatabaseConnection.BaglantiOlustur();

            // WPF ve Surucu Web ayni dosyaya erisirken kilitlenmeyi onlemek icin WAL modu
            //Aynı veritabanı dosyasına birden fazla bağlantının aynı anda yazabilmesini sağlar ve okuma işlemleri sırasında yazma işlemlerinin engellenmesini önler.
            using (var walKomut = baglanti.CreateCommand())
            {
                walKomut.CommandText = "PRAGMA journal_mode = WAL;";
                walKomut.ExecuteNonQuery();
            }

            //Müşteri giriş yaptığında LokasyonId değişkeni Lokasyon daki ID'e atanacak ve VarisLokasyonId ile eşleşecek. Böylece müşteri sadece kendi lokasyonuna ait talepleri görebilecek.
            //Lokasyonda seçilen ID ise Guzergah tablosundaki CikisLokasyonId ile eşleşecek ve sadece o lokasyondan başlayan güzergahlar listelenecek.
            //Bu eşleşmeler sonucunda sevk planlayıcı sadece kendi lokasyonuna ait güzergahları ve müşterileri görebilecek. Böylece sistemdeki tüm lokasyonlar ve güzergahlar tek bir veritabanında tutulacak, ancak kullanıcılar sadece kendi lokasyonlarına ait verilere erişebilecek.


            string sql = @"
            -- 1. Lokasyon (Ocak, Fabrika, Liman, Musteri)
            CREATE TABLE IF NOT EXISTS Lokasyon (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Ad TEXT NOT NULL,
                Tip TEXT NOT NULL CHECK (Tip IN ('Ocak', 'Fabrika', 'Liman', 'Musteri')),
                Il TEXT NOT NULL
            );

            -- 2. Guzergah
            CREATE TABLE IF NOT EXISTS Guzergah (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                CikisLokasyonId INTEGER NOT NULL,
                VarisLokasyonId INTEGER NOT NULL,
                MesafeKm REAL NOT NULL CHECK (MesafeKm > 0),
                OcakYoluOrani REAL NOT NULL CHECK (OcakYoluOrani >= 0 AND OcakYoluOrani <= 1),
                StandartSureSaat REAL NOT NULL CHECK (StandartSureSaat > 0),
                CHECK (CikisLokasyonId <> VarisLokasyonId),
                FOREIGN KEY (CikisLokasyonId) REFERENCES Lokasyon(Id),
                FOREIGN KEY (VarisLokasyonId) REFERENCES Lokasyon(Id)
            );

            -- 3. Cekici
            CREATE TABLE IF NOT EXISTS Cekici (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Plaka TEXT NOT NULL UNIQUE,
                DaraTon REAL NOT NULL CHECK (DaraTon > 0),
                AlimBedeli REAL NOT NULL CHECK (AlimBedeli > 0),
                ModelYili INTEGER NOT NULL CHECK (ModelYili >= 1995),
                DingilSayisi INTEGER NOT NULL DEFAULT 2 CHECK (DingilSayisi >= 2),
                GuncelKm REAL NOT NULL DEFAULT 0 CHECK (GuncelKm >= 0),
                AktifMi INTEGER NOT NULL DEFAULT 1 CHECK (AktifMi IN (0, 1))
            );

            -- 4. Dorse (2 tip: BlokDorse, PlakaDorse)
            CREATE TABLE IF NOT EXISTS Dorse (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Plaka TEXT NOT NULL UNIQUE,
                DorseTipi TEXT NOT NULL CHECK (DorseTipi IN ('BlokDorse', 'PlakaDorse')),
                DaraTon REAL NOT NULL CHECK (DaraTon > 0),
                AzamiYukTon REAL NOT NULL CHECK (AzamiYukTon > 0),
                AlimBedeli REAL NOT NULL CHECK (AlimBedeli >= 0),
                ModelYili INTEGER NOT NULL CHECK (ModelYili >= 1995),
                DingilSayisi INTEGER NOT NULL DEFAULT 3 CHECK (DingilSayisi >= 2),
                AktifMi INTEGER NOT NULL DEFAULT 1 CHECK (AktifMi IN (0, 1))
            );

            -- 5. Surucu
            CREATE TABLE IF NOT EXISTS Surucu (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                AdSoyad TEXT NOT NULL,
                EhliyetSinifi TEXT NOT NULL DEFAULT 'CE',
                GunlukSurusSiniriSaat REAL NOT NULL DEFAULT 9.0 CHECK (GunlukSurusSiniriSaat > 0),
                AktifMi INTEGER NOT NULL DEFAULT 1 CHECK (AktifMi IN (0, 1))
            );

            -- 6. Kullanici (4 zorunlu rol + Musteri rolu)
            CREATE TABLE IF NOT EXISTS Kullanici (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                KullaniciAdi TEXT NOT NULL UNIQUE,
                Sifre TEXT NOT NULL,
                AdSoyad TEXT NOT NULL,
                Rol TEXT NOT NULL CHECK (Rol IN ('SevkPlanlayici', 'Surucu', 'BakimSorumlusu', 'FiloMuduru', 'Musteri')),
                SurucuId INTEGER NULL,
                LokasyonId INTEGER NULL,
                AktifMi INTEGER NOT NULL DEFAULT 1 CHECK (AktifMi IN (0, 1)),
                FOREIGN KEY (SurucuId) REFERENCES Surucu(Id),
                FOREIGN KEY (LokasyonId) REFERENCES Lokasyon(Id)
            );

            -- 7. Tasima Talebi
            CREATE TABLE IF NOT EXISTS TasimaTalebi (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                GuzergahId INTEGER NOT NULL,
                OlusturanKullaniciId INTEGER NULL,
                TalepTarihi TEXT NOT NULL,
                IstenenTarih TEXT NOT NULL,
                Durum TEXT NOT NULL DEFAULT 'Beklemede'
                    CHECK (Durum IN ('Beklemede', 'Planlandi', 'Yolda', 'Tamamlandi', 'Iptal')),
                FOREIGN KEY (GuzergahId) REFERENCES Guzergah(Id),
                FOREIGN KEY (OlusturanKullaniciId) REFERENCES Kullanici(Id)
            );

            -- 8. Dis Tasiyici (3PL Firmasi)
            CREATE TABLE IF NOT EXISTS DisTasiyici (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                FirmaAdi TEXT NOT NULL UNIQUE,
                AktifMi INTEGER NOT NULL DEFAULT 1 CHECK (AktifMi IN (0, 1))
            );

            -- 9. Dis Tasiyici Tarifesi (Guzergah bazinda sefer/ton basi)
            CREATE TABLE IF NOT EXISTS DisTasiyiciTarifesi (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                DisTasiyiciId INTEGER NOT NULL,
                GuzergahId INTEGER NOT NULL,
                TarifeTipi TEXT NOT NULL CHECK (TarifeTipi IN ('SeferBasi', 'TonBasi')),
                BirimFiyat REAL NOT NULL CHECK (BirimFiyat > 0),
                UNIQUE (DisTasiyiciId, GuzergahId, TarifeTipi),
                FOREIGN KEY (DisTasiyiciId) REFERENCES DisTasiyici(Id),
                FOREIGN KEY (GuzergahId) REFERENCES Guzergah(Id)
            );

            -- 10. Dis Tasiyici Atamasi (3PL'e verilen is)
            CREATE TABLE IF NOT EXISTS DisTasiyiciAtamasi (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                DisTasiyiciId INTEGER NOT NULL,
                GuzergahId INTEGER NOT NULL,
                PlanlananTarih TEXT NOT NULL,
                TamamlanmaTarihi TEXT NULL,
                Tutar REAL NOT NULL CHECK (Tutar >= 0),
                ZamanindaTamamlandiMi INTEGER NULL CHECK (ZamanindaTamamlandiMi IN (0, 1)),
                Durum TEXT NOT NULL DEFAULT 'Planlandi'
                    CHECK (Durum IN ('Planlandi', 'Yolda', 'Tamamlandi', 'Iptal')),
                FOREIGN KEY (DisTasiyiciId) REFERENCES DisTasiyici(Id),
                FOREIGN KEY (GuzergahId) REFERENCES Guzergah(Id)
            );

            -- 11. Sefer (Kendi Filo)
            CREATE TABLE IF NOT EXISTS Sefer (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                CekiciId INTEGER NOT NULL,
                DorseId INTEGER NOT NULL,
                SurucuId INTEGER NOT NULL,
                GuzergahId INTEGER NOT NULL,
                PlanlananBaslangic TEXT NOT NULL,
                PlanlananBitis TEXT NOT NULL,
                GerceklesenBaslangic TEXT NULL,
                GerceklesenBitis TEXT NULL,
                CikisKm REAL NULL CHECK (CikisKm >= 0),
                VarisKm REAL NULL CHECK (VarisKm >= 0),
                BosDonusKm REAL NOT NULL DEFAULT 0 CHECK (BosDonusKm >= 0),
                KantarAgirlikTon REAL NULL CHECK (KantarAgirlikTon > 0),
                Durum TEXT NOT NULL DEFAULT 'Planlandi'
                    CHECK (Durum IN ('Planlandi', 'Yolda', 'Tamamlandi', 'Iptal')),
                CHECK (VarisKm IS NULL OR CikisKm IS NULL OR VarisKm >= CikisKm),
                FOREIGN KEY (CekiciId) REFERENCES Cekici(Id),
                FOREIGN KEY (DorseId) REFERENCES Dorse(Id),
                FOREIGN KEY (SurucuId) REFERENCES Surucu(Id),
                FOREIGN KEY (GuzergahId) REFERENCES Guzergah(Id)
            );

            -- 12. Yuk Kalemi (Blok veya Plaka Paleti)
            CREATE TABLE IF NOT EXISTS YukKalemi (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                TalepId INTEGER NOT NULL,
                YukTipi TEXT NOT NULL CHECK (YukTipi IN ('Blok', 'PlakaPaleti')),
                AgirlikTon REAL NOT NULL CHECK (AgirlikTon > 0),
                SeferId INTEGER NULL,
                DisTasiyiciAtamaId INTEGER NULL,
                CHECK (NOT (SeferId IS NOT NULL AND DisTasiyiciAtamaId IS NOT NULL)),
                FOREIGN KEY (TalepId) REFERENCES TasimaTalebi(Id) ON DELETE CASCADE,
                FOREIGN KEY (SeferId) REFERENCES Sefer(Id) ON DELETE SET NULL,
                FOREIGN KEY (DisTasiyiciAtamaId) REFERENCES DisTasiyiciAtamasi(Id) ON DELETE SET NULL
            );

            -- 13. Yakit Kaydi
            CREATE TABLE IF NOT EXISTS YakitKaydi (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                CekiciId INTEGER NOT NULL,
                SeferId INTEGER NULL,
                Tarih TEXT NOT NULL,
                Litre REAL NOT NULL CHECK (Litre > 0),
                Tutar REAL NOT NULL CHECK (Tutar > 0),
                KmSayaci REAL NOT NULL CHECK (KmSayaci >= 0),
                FOREIGN KEY (CekiciId) REFERENCES Cekici(Id),
                FOREIGN KEY (SeferId) REFERENCES Sefer(Id) ON DELETE SET NULL
            );

            -- 14. Bakim Plani (Km ve Gun Esikleri)
            CREATE TABLE IF NOT EXISTS BakimPlani (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                BakimTuru TEXT NOT NULL UNIQUE,
                KmEsigi REAL NOT NULL CHECK (KmEsigi > 0),
                GunEsigi INTEGER NOT NULL CHECK (GunEsigi > 0),
                TahminiSureGun INTEGER NOT NULL DEFAULT 1 CHECK (TahminiSureGun > 0),
                TahminiMaliyet REAL NOT NULL CHECK (TahminiMaliyet >= 0)
            );

            -- 15. Bakim ve Ariza Kaydi
            CREATE TABLE IF NOT EXISTS BakimKaydi (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                CekiciId INTEGER NOT NULL,
                BakimPlaniId INTEGER NULL,
                KayitTipi TEXT NOT NULL CHECK (KayitTipi IN ('PlanliBakim', 'Ariza')),
                BaslangicTarihi TEXT NOT NULL,
                BitisTarihi TEXT NULL,
                KmSayaci REAL NOT NULL CHECK (KmSayaci >= 0),
                Maliyet REAL NOT NULL DEFAULT 0 CHECK (Maliyet >= 0),
                ServisteKalinanGun INTEGER NOT NULL DEFAULT 0 CHECK (ServisteKalinanGun >= 0),
                Durum TEXT NOT NULL DEFAULT 'Planlandi'
                    CHECK (Durum IN ('Planlandi', 'DevamEdiyor', 'Tamamlandi')),
                Aciklama TEXT NULL,
                FOREIGN KEY (CekiciId) REFERENCES Cekici(Id),
                FOREIGN KEY (BakimPlaniId) REFERENCES BakimPlani(Id)
            );

            -- 16. Maliyet ve Sistem Parametreleri (Ayarlar ekranindan degistirilebilir)
            CREATE TABLE IF NOT EXISTS MaliyetParametresi (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Anahtar TEXT NOT NULL UNIQUE,
                Deger REAL NOT NULL,
                Birim TEXT NOT NULL,
                Aciklama TEXT NOT NULL,
                GuncellemeTarihi TEXT NOT NULL
            );";

            using (var komut = baglanti.CreateCommand())
            {
                komut.CommandText = sql;
                komut.ExecuteNonQuery();
            }

            VarsayilanParametreleriEkle(baglanti);
        }

        private static void VarsayilanParametreleriEkle(SqliteConnection baglanti)
        {
            string bugun = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var parametreler = new (string Anahtar, double Deger, string Birim, string Aciklama)[]
            {
                ("YasalBrutSinir_5Dingil", 40.0, "ton", "5 dingilli cekici+dorse yasal azami yuklu agirlik siniri"),
                ("YasalBrutSinir_6Dingil", 44.0, "ton", "6 dingilli cekici+dorse yasal azami yuklu agirlik siniri"),
                ("GunlukSurusSiniriSaat", 9.0, "saat", "Surucu gunluk yasal azami surus suresi"),
                ("KantarSapmaEsigiOran", 0.05, "oran", "Kantar agirligi plan sapma uyari esigi (%5)"),
                ("YakitAnomaliEsigiOran", 0.15, "oran", "Beklenen yakit tuketimi ustu anomali esigi (%15)"),
                ("YakitBirimFiyatiTL", 45.0, "TL/L", "Guncel motorin litre fiyati (senaryo analizinde degisir)"),
                ("AmortismanSuresiYil", 8.0, "yil", "Cekici/dorse dogrusal amortisman suresi"),
                ("YillikSigortaTL", 85000.0, "TL/yil", "Arac basina yillik kasko ve trafik sigortasi"),
                ("YillikVergiTL", 35000.0, "TL/yil", "Arac basina yillik MTV ve belge giderleri"),
                ("YillikSurucuMaliyetiTL", 480000.0, "TL/yil", "Arac basina yillik brut surucu isveren maliyeti"),
                ("YillikFinansmanOrani", 0.12, "oran", "Arac alim bedeli uzerinden yillik finansman orani"),
                ("LastikMaliyetiKmTL", 3.50, "TL/km", "Km basina ortalama lastik asinma maliyeti")
            };

            using var komut = baglanti.CreateCommand();
            komut.CommandText = @"
                INSERT OR IGNORE INTO MaliyetParametresi (Anahtar, Deger, Birim, Aciklama, GuncellemeTarihi)
                VALUES ($anahtar, $deger, $birim, $aciklama, $tarih);";

            var pAnahtar = komut.Parameters.Add("$anahtar", SqliteType.Text);
            var pDeger = komut.Parameters.Add("$deger", SqliteType.Real);
            var pBirim = komut.Parameters.Add("$birim", SqliteType.Text);
            var pAciklama = komut.Parameters.Add("$aciklama", SqliteType.Text);
            var pTarih = komut.Parameters.Add("$tarih", SqliteType.Text);

            foreach (var p in parametreler)
            {
                pAnahtar.Value = p.Anahtar;
                pDeger.Value = p.Deger;
                pBirim.Value = p.Birim;
                pAciklama.Value = p.Aciklama;
                pTarih.Value = bugun;
                komut.ExecuteNonQuery();
            }
        }
    }
}