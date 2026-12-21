using System;

namespace AkdagMermerLojistikSistemi.data.Models
{
    public class Cekici
    {
        //Çekicinin sahip olduğu unique id.
        public int Id { get; set; }
        //Çekicinin plakası
        public string Plaka { get; set; } = string.Empty;
        //Çekicinin kendi ağırlığı
        public double DaraTon { get; set; }
        //Çekicinin kaça alındığı
        public double AlimBedeli { get; set; }
        //Çekicinin model yılı
        public int ModelYili { get; set; }
        //Çekicinin sahip olduğu dingil sayısı
        public int DingilSayisi { get; set; } = 2;
        //Çekicinin güncel kilometre sayacı
        public double GuncelKm { get; set; }
        //Araç satıldığında, hurdaya ayrıldığında veya 3PL firmasıyla anlaşma bittiğinde geçmiş TCO/yakıt/sefer kayıtları silinmesin diye kaydı yok etmeyiz,
        //AktifMi = false yapıp yeni atamalardan gizleriz.
        public bool AktifMi { get; set; } = true;

        // Yas degeri ham veriden (ModelYili) turetilir
        public int Yas => DateTime.Now.Year - ModelYili;
    }

    public class Dorse
    {
        //Dorsenin sahip olduğu inique id.
        public int Id { get; set; }
        //Dorsenin plakası
        public string Plaka { get; set; } = string.Empty;
        //Dorse tipi
        public string DorseTipi { get; set; } = "BlokDorse"; // BlokDorse | PlakaDorse
        //Dorsenin kendi ağırlığı
        public double DaraTon { get; set; }
        //Dorsenin azami yük kapasitesi
        public double AzamiYukTon { get; set; }
        //Dorsenin kaça alındığı
        public double AlimBedeli { get; set; }
        //Dorsenin model yılı
        public int ModelYili { get; set; }
        //Dorsenin sahip olduğu dingil sayısı
        public int DingilSayisi { get; set; } = 3;
        //Araç satıldığında, hurdaya ayrıldığında veya 3PL firmasıyla anlaşma bittiğinde geçmiş TCO/yakıt/sefer kayıtları silinmesin diye kaydı yok etmeyiz,
        //AktifMi = false yapıp yeni atamalardan gizleriz.
        public bool AktifMi { get; set; } = true;
    }

    public class DisTasiyici
    {
        //Dış taşıyıcıın sahip olduğu unique id.
        public int Id { get; set; }
        //Dış taşıyıcının adı
        public string FirmaAdi { get; set; } = string.Empty;
        //Araç satıldığında, hurdaya ayrıldığında veya 3PL firmasıyla anlaşma bittiğinde geçmiş TCO/yakıt/sefer kayıtları silinmesin diye kaydı yok etmeyiz,
        //AktifMi = false yapıp yeni atamalardan gizleriz.
        public bool AktifMi { get; set; } = true;
    }

    public class DisTasiyiciTarifesi
    {
        //Dış taşıyıcı tarifesini belirten unique id.
        public int Id { get; set; }
        //Dış taşıyıcının kim olduğu NOT: DisTasiyici:ID ile aynı olmalıdır. (örn: DisTasiyici:ID=3 ise DisTasiyiciId=3 olmalıdır.)
        public int DisTasiyiciId { get; set; }
        //Hangi güzergah için geçerli olduğu NOT: Guzergah:ID ile aynı olmalıdır. (örn: Guzergah:ID=5 ise GuzergahId=5 olmalıdır.)
        //NOT: Guzergah:ID=5 demek Guzergah:CikisLokasyonId=1 ve Guzergah:VarisLokasyonId=4 demektir. (örn: Muğla Ocak - İzmir Fabrika) 
        public int GuzergahId { get; set; }
        //Ton bazlımı yoksa sefer bazlı mı olduğu
        public string TarifeTipi { get; set; } = "SeferBasi"; // SeferBasi | TonBasi
        //Dış taşıyıcının güzergah için belirlediği birim fiyat
        public double BirimFiyat { get; set; }
    }

    //Eğer ki yük Dış taşıyıcı ile gidicekse burası çalışır
    public class DisTasiyiciAtamasi
    {
        //Bu atamanın sahip olduğu unique id.
        public int Id { get; set; }
        //Dış taşıyıcının kim olduğu NOT: DisTasiyici:ID ile aynı olmalıdır. (örn: DisTasiyici:ID=3 ise DisTasiyiciId=3 olmalıdır.)
        public int DisTasiyiciId { get; set; }
        //Hangi güzergah için geçerli olduğu NOT: Guzergah:ID ile aynı olmalıdır. (örn: Guzergah:ID=5 ise GuzergahId=5 olmalıdır.)
        //NOT: Guzergah:ID=5 demek Guzergah:CikisLokasyonId=1 ve Guzergah:VarisLokasyonId=4 demektir. (örn: Muğla Ocak - İzmir Fabrika) 
        public int GuzergahId { get; set; }
        //Hangi gün biteceğinin plandığı
        public DateTime PlanlananTarih { get; set; }
        //3PL firmasının işi gerçekte hangi tarihte teslim ettiğini tutar (henüz bitmediyse null kalır).
        public DateTime? TamamlanmaTarihi { get; set; }
        //Atama yapıldığı zaman ne kadar tutacağı
        public double Tutar { get; set; }
        //Seferin zamanında tamamlanıp tamamlanmadığını gösterir. (TamamlanmaTarihi <= PlanlananTarih ise true, TamamlanmaTarihi >  PlanlananTarihise false, TamamlanmaTarihi null ise null)
        public bool? ZamanindaTamamlandiMi =>
            TamamlanmaTarihi.HasValue ? TamamlanmaTarihi.Value.Date <= PlanlananTarih.Date : null;

        //Sefer durumu (Planlandi,Yolda,Tamamlandi,Iptal)
        public string Durum { get; set; } = SeferDurumlari.Planlandi;
    }

    public class YakitKaydi
    {
        //Kaçıncı yakıt kaydı olduğu
        public int Id { get; set; }
        //Hangi çekiciye ait olduğu NOT: Cekici:ID ile aynı olmalıdır. (örn: Cekici:ID=3 ise CekiciId=3 olmalıdır.)
        public int CekiciId { get; set; }
        //Hangi sefer için olduğu NOT: Sefer:ID ile aynı olmalıdır. (örn: Sefer:ID=3 ise SeferId=3 olmalıdır.)
        public int? SeferId { get; set; }
        //Yakıtın alındığı tarih
        public DateTime Tarih { get; set; }
        //Yakıtın kaç litre alındığı
        public double Litre { get; set; }
        //Yakıtın ne kadar tuttuğu
        public double Tutar { get; set; }
        //Yakıt alındığında çekicinin kaç kilometrede olduğu
        public double KmSayaci { get; set; }
    }

    public class BakimPlani
    {
        //Kaçıncı bakım planı olduğu
        public int Id { get; set; }
        //Bakımın hangi tür olduğu (Yağ bakımı,Lastik değişimi,)
        public string BakimTuru { get; set; } = string.Empty;
        //Bakımın kaç kilometrede yapılması gerektiği
        public double KmEsigi { get; set; }
        //Bakımın kaç günde bir yapılması gerektiği
        public int GunEsigi { get; set; }
        //Bakımın tahmini kaç gün süreceği
        public int TahminiSureGun { get; set; } = 1;
        //Bakımın tahmini ne kadaa tutacağı
        public double TahminiMaliyet { get; set; }
    }

    public class BakimKaydi
    {
        //Kaçıncı bakım kaydı olduğu
        public int Id { get; set; }
        //Hangi çekiciye ait olduğu NOT: Cekici:ID ile aynı olmalıdır. (örn: Cekici:ID=3 ise CekiciId=3 olmalıdır.)
        public int CekiciId { get; set; }
        //Hangi bakım planına ait olduğu NOT: BakimPlani:ID ile aynı olmalıdır. (örn: BakimPlani:ID=3 ise BakimPlaniId=3 olmalıdır.)
        public int? BakimPlaniId { get; set; }
        //Bakım kaydının hangi tip olduğu (Planlı, Arıza)
        public string KayitTipi { get; set; } = "PlanliBakim"; // PlanliBakim | Ariza
        //Bakım kaydının başlama tarihi
        public DateTime BaslangicTarihi { get; set; }
        //Bakım kaydının bitiş tarihi
        public DateTime? BitisTarihi { get; set; }
        //Bakım kaydının kaç kilometrede yapıldığı
        public double KmSayaci { get; set; }
        //Bakım kaydının maliyeti
        public double Maliyet { get; set; }
        //Aracın serviste kaç gün kaldığı
        public int ServisteKalinanGun { get; set; }
        //Bakım kaydının durumu
        public string Durum { get; set; } = "Planlandi"; // Planlandi | DevamEdiyor | Tamamlandi
        public string? Aciklama { get; set; }
    }

    //Değiştirebilir maliyet parametreleri
    public class MaliyetParametresi
    {
        public int Id { get; set; }
        //Parametrenin anahtarı (örn: "YakitBirimFiyat")
        public string Anahtar { get; set; } = string.Empty;
        //Ayarlar ekranından değiştirilebilen değer (örn: 45.0 -> 50.0)
        public double Deger { get; set; }
        //Değerin birimi (örn: TL, Ton, Litre, Km)
        public string Birim { get; set; } = string.Empty;
        //Kullanıcının ayarlar ekranında göreceği türkçe tanım
        public string Aciklama { get; set; } = string.Empty;
        //Parametrenin en son ne zaman güncellendiğini gösterir
        public DateTime GuncellemeTarihi { get; set; }
    }
}