using System;
using System.Collections.Generic;
using System.Text;

namespace AkdagMermerLojistikSistemi.services.Interfaces
{
    public interface IMaliyetServisi
    {
        // Kendi aracımızın o güzergahtaki değişken sefer maliyetini hesaplar
        double DegiskenSeferMaliyetiGetir(int CekiciId, int GuzergahId);

        // Dış nakliye (3PL) firmasının o güzergah ve tonaj için tarifesini getirir
        double UcuncuPartiSeferMaliyetiGetir(int GuzergahId, double ToplamTon);
    }
}
