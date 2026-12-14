using System;
using System.Collections.Generic;

namespace AkdagMermerLojistikSistemi.services.Interfaces
{
    // Furkan'in yakit regresyonu ve maliyet icin senden alacagi ozet veri paketi
    public class SeferAnalizOzeti
    {
        public int SeferId { get; set; }
        public int CekiciId { get; set; }
        public DateTime Tarih { get; set; }
        public double YukluKm { get; set; }
        public double BosKm { get; set; }
        public double TasinanTon { get; set; }
        public double OcakYoluOrani { get; set; }
    }

    public interface ISeferVeriServisi
    {
        // TCO'daki K (yillik km) ve bakimdaki son 30 gun ortalamasi icin
        double ToplamKmGetir(int cekiciId, DateTime baslangic, DateTime bitis);

        // TCO'daki TK (toplam ton-km) hesabi icin
        double ToplamTonKmGetir(int cekiciId, DateTime baslangic, DateTime bitis);

        // Sefer sayisi (N_sefer) icin
        int TamamlananSeferSayisiGetir(int cekiciId, DateTime baslangic, DateTime bitis);

        // Yakit anomalisi regresyon modeli icin tamamlanan sefer detaylari
        List<SeferAnalizOzeti> TamamlananSeferleriGetir(int cekiciId, DateTime baslangic, DateTime bitis);
    }
}