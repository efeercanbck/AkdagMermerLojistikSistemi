using System;

namespace AkdagMermerLojistikSistemi.data.Models
{
    public class Lokasyon
    {
        //Adı geçen lokasyonun sahip olduğu unique id. (Muğla ocak=1,İzmir fabrika = 4, Yalova Müşteri = 7)
        public int Id { get; set; }
        //Lokasyonun adı (Muğla merkez ocak,yatağan ocak,İzmir müşteri)
        public string Ad { get; set; } = string.Empty;
        //Ocak, Liman, Fabrika, Müşteri
        public string Tip { get; set; } = string.Empty;
        //Neyin nerde olduğu (örn: Ocak Muğlada, Fabrika İzmir, Müşteri Yalova)
        public string Il { get; set; } = string.Empty;
    }

    //Nereden, nereye hangi yolun kullanılacağını gösteren modül.
    public class Guzergah
    {
        //Güzergahın sahip olduğu unique id. (örn: ID=1 demek CikisLokasyonId=1 (Muğla Ocaktan), VarisLokasyonId=4 (İzmir Fabrikası) yolunu izleyecek anlamına gelir)
        //ÖRN: ID=2 demek CikisLokasyonId=1 (Muğla Ocaktan), VarisLokasyonId=7 (Yalova Müşterisine) yolunu izleyecek anlamına gelir.
        public int Id { get; set; }
        //Güzergahın başlangıç noktası (örn: Muğla Ocak)
        //Müşterinin seçtiği yer burasıdır
        public int CikisLokasyonId { get; set; }
        //Varış noktası (örn: İzmir Fabrika)
        //Müşteri neredeyse burası ona eşittir
        public int VarisLokasyonId { get; set; }
        //Güzergahın toplam mesafesi (örn: Muğla Ocak - İzmir Fabrika = 300 km)
        public double MesafeKm { get; set; }
        //Güzergahın ocak yolunda geçirdiği mesafe oranı.
        //ÖRN: Bu değişken olmazsa ocak yoluna giren kamyonlar mazot kaçırıyor gibi gözükür ve sistem yanlış rapor üretir.
        public double OcakYoluOrani { get; set; }
        //Güzergahın standart süresi (örn: Muğla Ocak - İzmir Fabrika = 5 saat)
        public double StandartSureSaat { get; set; }
    }

    public class Surucu
    {
        //Sürücünün sahip olduğu unique id.
        public int Id { get; set; }
        //Sürücünün adı soyadı (örn: Ahmet Yılmaz)
        public string AdSoyad { get; set; } = string.Empty;
        //Sürücünün sahip olduğu ehliyet sınıfı
        public string EhliyetSinifi { get; set; } = "CE";
        //Sürücünün günlük ne kadar saat sürüş yapabileceği
        public double GunlukSurusSiniriSaat { get; set; } = 9.0;
        //Buna yazılımda pasife alma (soft delete) denir.
        //Bir şoför işten ayrıldığında veya bir hesap kapatıldığında kaydı veritabanından silersek geçmiş 6 aylık sefer ve talep verileri bozulur (FOREIGN KEY hatası çıkar).
        //Silmek yerine AktifMi = false yaparız; geçmiş raporlarda görünür ama yeni seferde veya giriş ekranında çıkmaz.
        public bool AktifMi { get; set; } = true;
    }

    public class Kullanici
    {
        //Kullanıcının sahip olduğu unique id.
        public int Id { get; set; }
        //Kullanıcının sisteme giriş yaparken kullandığı ad.
        public string KullaniciAdi { get; set; } = string.Empty;
        //Şifre (Hashlanmiş olarak tutulmayacak) NOT: Sistem büyürse ve gerekli görürsek tutarız
        public string Sifre { get; set; } = string.Empty;
        //Kullanıcının adı soyadı
        public string AdSoyad { get; set; } = string.Empty;
        //Kişinin sistemdeki rolü (Müşteri,Sevk Planlayıcı,Sürücü,Filo Müdürü,Bakım ve Yakıt Sorumlusu)
        public string Rol { get; set; } = string.Empty;
        //Eğer ki kişi sürücü ise hangi sürücü olduğunu belirtir.
        //NOT: Kişi sürücü ise SurucuId ve Surucu:ID ile aynı olmalıdır. (örn: Surucu:ID=3 ise SurucuId=3 olmalıdır.)
        public int? SurucuId { get; set; }
        //Eğer ki kişi müşteri ise hangi lokasyonda olduğunu belirtir.
        //NOT: Kişi müşteri ise LokasyonId, VarisLokasyonId ve Lokasyon:ID ile aynı olmalıdır. (örn: Lokasyon:ID=7 ise VarisLokasyonId=7 ve LokasyonId=7 olmalıdır.)
        public int? LokasyonId { get; set; }
        //Buna yazılımda pasife alma (soft delete) denir.
        //Bir şoför işten ayrıldığında veya bir hesap kapatıldığında kaydı veritabanından silersek geçmiş 6 aylık sefer ve talep verileri bozulur (FOREIGN KEY hatası çıkar).
        //Silmek yerine AktifMi = false yaparız; geçmiş raporlarda görünür ama yeni seferde veya giriş ekranında çıkmaz.
        public bool AktifMi { get; set; } = true;
    }
    //Müşterinin oluşturduğu taşıma talebi
    public class TasimaTalebi
    {
        //Oluşturulan talebin sahip olduğu unique id.
        public int Id { get; set; }
        //Bu talebin hangi güzergahta (çıkış -> varış) yapılacağını belirtir (Guzergah:Id ile aynı olur).
        public int GuzergahId { get; set; }
        //Kullanici.Id sütununa bağlıdır.
        //İzmir müşterisinin Lokasyon.Id değeri 7 iken, sisteme giren kullanıcı hesabının Kullanici.Id değeri 22 olabilir; bu alana 22 yazılır.
        //Ayrıca talebi sadece müşteri değil, Sevk Planlayıcı da (ocaktan fabrikaya blok çekmek için) açabilir.
        public int? OlusturanKullaniciId { get; set; }
        //Ne zaman oluşturulduğu
        public DateTime TalepTarihi { get; set; }
        //Ne zamana istendiği
        public DateTime IstenenTarih { get; set; }
        //Talebin durumu
        public string Durum { get; set; } = TalepDurumlari.Beklemede;
    }

    //Oluşturulan talebin içinde ki her bir yük kalemini gösteren modül. (örn: 10 ton blok mermer, 5 ton plaka paleti)
    public class YukKalemi
    {
        //Oluşturulan talebin içinde ki mevcut yükün sahip olduğu unique id.
        public int Id { get; set; }
        //Hangi talebin içinde olduğu NOT: TasimaTalebi:ID ile aynı olmalıdır. (örn: TasimaTalebi:ID=3 ise TalepId=3 olmalıdır.)
        public int TalepId { get; set; }
        //Yükün tipi
        public string YukTipi { get; set; } = "Blok"; // Blok | PlakaPaleti
        //Yükün kaç ton olduğu
        public double AgirlikTon { get; set; }
        //Yük eğer ki filoya verildiyse hangi sefer ile taşındığını gösterir. NOT: Sefer:ID ile aynı olmalıdır. (örn: Sefer:ID=3 ise SeferId=3 olmalıdır.)
        //Eğer ki yük Dış taşıyıcı ile giderse burası null olur
        public int? SeferId { get; set; }
        //Yük eğer ki Dış taşıyıcı ile giderse hangi Dış taşıyıcı ataması ile taşındığını gösterir. NOT: DisTasiyiciAtamasi:ID ile aynı olmalıdır. (örn: DisTasiyiciAtamasi:ID=3 ise DisTasiyiciAtamaId=3 olmalıdır.)
        //Eğer ki yük filoya verildiyse burası null olur
        public int? DisTasiyiciAtamaId { get; set; }
    }

    public class Sefer
    {
        //Seferin sahip olduğu unique id.
        public int Id { get; set; }
        //Hangi çekici ile yapılacağı NOT: Cekici:ID ile aynı olmalıdır. (örn: Cekici:ID=3 ise CekiciId=3 olmalıdır.)
        public int CekiciId { get; set; }
        //Hangi dorse ile yapılacağı NOT: Dorse:ID ile aynı olmalıdır. (örn: Dorse:ID=3 ise DorseId=3 olmalıdır.)
        public int DorseId { get; set; }
        //Hangi sürücü ile yapılacağı NOT: Surucu:ID ile aynı olmalıdır. (örn: Surucu:ID=3 ise SurucuId=3 olmalıdır.)
        public int SurucuId { get; set; }
        //Hangi güzergah için yapılacağı NOT: Guzergah:ID ile aynı olmalıdır. (örn: Guzergah:ID=5 ise GuzergahId=5 olmalıdır.)
        public int GuzergahId { get; set; }
        //Seferin planlanan başlangıç tarihi
        public DateTime PlanlananBaslangic { get; set; }
        //Seferin planlanan bitiş tarihi
        public DateTime PlanlananBitis { get; set; }
        //Seferin gerçekleşen başlangıç tarihi
        public DateTime? GerceklesenBaslangic { get; set; }
        //Seferin gerçekleşen bitiş tarihi
        public DateTime? GerceklesenBitis { get; set; }
        //Şoför sefere başlarken kamyonun kilometre sayacında yazan başlangıç kilometresi (sefer henüz Planlandi durumundayken null olur).
        public double? CikisKm { get; set; }
        //Şoför yükü bırakıp seferi bitirdiğinde sayaçta yazan bitiş kilometresi.
        //İkisinin farkı (VarisKm - CikisKm) o seferde gidilen gerçek yüklü kilometreyi verir ve aracın GuncelKm değerini günceller.
        public double? VarisKm { get; set; }
        //Yük gönderildikten sonra boş dönüşte kaç km yapıldığı
        public double BosDonusKm { get; set; }
        //Seferin kantar ağırlığı
        public double? KantarAgirlikTon { get; set; }
        //Seferin durumu
        public string Durum { get; set; } = SeferDurumlari.Planlandi;
    }
}