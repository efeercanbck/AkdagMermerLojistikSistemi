using System;

namespace AkdagMermerLojistikSistemi.data.Models
{
    public class Lokasyon
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Tip { get; set; } = string.Empty;
        public string IlceIl { get; set; } = string.Empty;
        public double Enlem { get; set; }
        public double Boylam { get; set; }
    }

    public class Guzergah
    {
        public int Id { get; set; }
        public int CikisLokasyonId { get; set; }
        public int VarisLokasyonId { get; set; }
        public double MesafeKm { get; set; }
        public double OcakYoluOrani { get; set; }
        public double StandartSureSaat { get; set; }
        public string YolTipi { get; set; } = string.Empty;
    }

    public class Surucu
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string EhliyetSinifi { get; set; } = "CE";
        public double GunlukSurusSiniriSaat { get; set; } = 9.0;
        public bool AktifMi { get; set; } = true;
    }

    public class Kullanici
    {
        public int Id { get; set; }
        public string KullaniciAdi { get; set; } = string.Empty;
        public string Sifre { get; set; } = string.Empty;
        public string AdSoyad { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public int? SurucuId { get; set; }
        public int? LokasyonId { get; set; }
        public bool AktifMi { get; set; } = true;
    }

    public class TasimaTalebi
    {
        public int Id { get; set; }
        public int GuzergahId { get; set; }
        public int? OlusturanKullaniciId { get; set; }
        public DateTime TalepTarihi { get; set; }
        public DateTime IstenenTarih { get; set; }
        public string Durum { get; set; } = TalepDurumlari.Beklemede;
        public string? Aciklama { get; set; }
    }

    public class YukKalemi
    {
        public int Id { get; set; }
        public int TalepId { get; set; }
        public string YukTipi { get; set; } = "Blok"; // Blok | PlakaPaleti
        public double AgirlikTon { get; set; }
        public string? Boyut { get; set; }
        public int? SeferId { get; set; }
        public int? DisTasiyiciAtamaId { get; set; }
    }

    public class Sefer
    {
        public int Id { get; set; }
        public int CekiciId { get; set; }
        public int DorseId { get; set; }
        public int SurucuId { get; set; }
        public int GuzergahId { get; set; }
        public DateTime PlanlananBaslangic { get; set; }
        public DateTime PlanlananBitis { get; set; }
        public DateTime? GerceklesenBaslangic { get; set; }
        public DateTime? GerceklesenBitis { get; set; }
        public double? CikisKm { get; set; }
        public double? VarisKm { get; set; }
        public double BosDonusKm { get; set; }
        public double? KantarAgirlikTon { get; set; }
        public string Durum { get; set; } = SeferDurumlari.Planlandi;
        public string? Notlar { get; set; }
    }
}