using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace AkdagMermerLojistikSistemi.data
{
    public static class DatabaseConnection
    {
        // Birim testlerde gecici veritabani verebilmek icin degistirilebilir yol
        public static string VeritabaniYolu { get; set; } =
            Path.Combine(AppContext.BaseDirectory, "AkdagMermerVeritabani.db");

        public static string BaglantiMetni =>
            $"Data Source={VeritabaniYolu};Default Timeout=5;";

        public static SqliteConnection BaglantiOlustur()
        {
            var baglanti = new SqliteConnection(BaglantiMetni);
            baglanti.Open();

            // SQLite her yeni baglantida foreign key kontrolunu sifirlar, burada zorunlu kiliyoruz
            using var komut = baglanti.CreateCommand();
            komut.CommandText = "PRAGMA foreign_keys = ON;";
            komut.ExecuteNonQuery();

            return baglanti;
        }
    }
}