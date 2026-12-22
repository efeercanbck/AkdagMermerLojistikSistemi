 using System;
using System.Collections.Generic;

namespace AkdagMermerLojistikSistemi.services.Interfaces
{
    public interface IBakimServisi
    {
        // Belirtilen tarihte cekici bakimda/arizali degilse true doner
        bool AracMusaitMi(int cekiciId, DateTime tarih);

        // O gun sefere cikabilecek tum musait cekicilerin ID listesini doner
        List<int> MusaitCekiciIdleriniGetir(DateTime tarih);
    }
}