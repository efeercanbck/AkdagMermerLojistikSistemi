using System;

namespace AkdagMermerLojistikSistemi.data.Models
{
    public class Cekici
    {
        public int Id { get; set; }
        public string Plaka { get; set; } = string.Empty;
        public double DaraTon { get; set; }
        public double AlimBedeli { get; set; }
        public int ModelYili { get; set; }
        public int DingilSayisi { get; set; } = 2;
        public double GuncelKm { get; set; }
        public bool AktifMi { get; set; } = true;

        // Yas degeri ham veriden (ModelYili) turetilir
        public int Yas => DateTime.Now.Year - ModelYili;
    }

    public class Dorse
    {
        public int Id { get; set; }
        public string Plaka { get; set; } = string.Empty;
        public string DorseTipi { get; set; } = "BlokDorse"; // BlokDorse | PlakaDorse
        public double DaraTon { get; set; }
        public double AzamiYukTon { get; set; }
        public double AlimBedeli { get; set; }
        public int ModelYili { get; set; }
        public int DingilSayisi { get; set; } = 3;
        public bool AktifMi { get; set; } = true;
    }

    public class DisTasiyici
    {
        public int Id { get; set; }
        public string FirmaAdi { get; set; } = string.Empty;
        public bool AktifMi { get; set; } = true;
    }

    public class DisTasiyiciTarifesi
    {
        public int Id { get; set; }
        public int DisTasiyiciId { get; set; }
        public int GuzergahId { get; set; }
        public string TarifeTipi { get; set; } = "SeferBasi"; // SeferBasi | TonBasi
        public double BirimFiyat { get; set; }
    }

    public class DisTasiyiciAtamasi
    {
        public int Id { get; set; }
        public int DisTasiyiciId { get; set; }
        public int GuzergahId { get; set; }
        public DateTime PlanlananTarih { get; set; }
        public DateTime? TamamlanmaTarihi { get; set; }
        public double Tutar { get; set; }
        public bool? ZamanindaTamamlandiMi { get; set; }
        public string Durum { get; set; } = SeferDurumlari.Planlandi;
    }

    public class YakitKaydi
    {
        public int Id { get; set; }
        public int CekiciId { get; set; }
        public int? SeferId { get; set; }
        public DateTime Tarih { get; set; }
        public double Litre { get; set; }
        public double Tutar { get; set; }
        public double KmSayaci { get; set; }
    }

    public class BakimPlani
    {
        public int Id { get; set; }
        public string BakimTuru { get; set; } = string.Empty;
        public double KmEsigi { get; set; }
        public int GunEsigi { get; set; }
        public int TahminiSureGun { get; set; } = 1;
        public double TahminiMaliyet { get; set; }
    }

    public class BakimKaydi
    {
        public int Id { get; set; }
        public int CekiciId { get; set; }
        public int? BakimPlaniId { get; set; }
        public string KayitTipi { get; set; } = "PlanliBakim"; // PlanliBakim | Ariza
        public DateTime BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }
        public double KmSayaci { get; set; }
        public double Maliyet { get; set; }
        public int ServisteKalinanGun { get; set; }
        public string Durum { get; set; } = "Planlandi"; // Planlandi | DevamEdiyor | Tamamlandi
        public string? Aciklama { get; set; }
    }

    public class MaliyetParametresi
    {
        public int Id { get; set; }
        public string Anahtar { get; set; } = string.Empty;
        public double Deger { get; set; }
        public string Birim { get; set; } = string.Empty;
        public string Aciklama { get; set; } = string.Empty;
        public DateTime GuncellemeTarihi { get; set; }
    }
}