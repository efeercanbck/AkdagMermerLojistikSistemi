namespace AkdagMermerLojistikSistemi.data.Models
{
    public static class LokasyonTipleri
    {
        public const string Ocak = "Ocak";
        public const string Fabrika = "Fabrika";
        public const string Liman = "Liman";
        public const string Musteri = "Musteri";
    }

    public static class Roller
    {
        public const string SevkPlanlayici = "SevkPlanlayici";
        public const string Surucu = "Surucu";
        public const string BakimSorumlusu = "BakimSorumlusu";
        public const string FiloMuduru = "FiloMuduru";
        public const string Musteri = "Musteri";
    }

    public static class SeferDurumlari
    {
        public const string Planlandi = "Planlandi";
        public const string Yolda = "Yolda";
        public const string Tamamlandi = "Tamamlandi";
        public const string Iptal = "Iptal";
    }

    public static class TalepDurumlari
    {
        public const string Beklemede = "Beklemede";
        public const string Planlandi = "Planlandi";
        public const string Yolda = "Yolda";
        public const string Tamamlandi = "Tamamlandi";
        public const string Iptal = "Iptal";
    }
}