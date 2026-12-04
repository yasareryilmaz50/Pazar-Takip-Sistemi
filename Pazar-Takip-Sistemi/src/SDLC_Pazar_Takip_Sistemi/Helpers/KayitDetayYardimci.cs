// KayitDetayYardimci.cs - Rapor metni (8+ alan, farkli veri turleri)
using SDLC_Pazar_Takip_Sistemi.Entities;

namespace SDLC_Pazar_Takip_Sistemi.Helpers;

public static class KayitDetayYardimci
{
    // Proje isteri: secilen kaydin TUM alanlarini tek metinde birlestirir
    public static string UrunDetayMetni(UrunDepoKayit k)
    {
        return
            "========================================\r\n" +
            "         VERI RAPORLAMA - DETAY\r\n" +
            "========================================\r\n\r\n" +
            "1. UrunID (Primary Key - int)     : " + k.UrunID + "\r\n" +
            "2. UrunAdi (string)               : " + k.UrunAdi + "\r\n" +
            "3. StokMiktari (int)              : " + k.StokMiktari + "\r\n" +
            "4. DepoID (int)                   : " + k.DepoID + "\r\n" +
            "5. Sehir (string)                 : " + k.Sehir + "\r\n" +
            "6. SevkMiktari (int)              : " + k.SevkMiktari + "\r\n" +
            "7. TalepOrani (double)            : " + k.TalepOrani.ToString("P2") + "\r\n" +
            "8. KayitTarihi (DateTime)         : " + k.KayitTarihi.ToString("dd.MM.yyyy HH:mm") + "\r\n" +
            "9. KritikStokSeviyesi (int)       : " + k.KritikStokSeviyesi + "\r\n" +
            "10. BirimFiyat (decimal)          : " + k.BirimFiyat.ToString("N2") + " " + k.ParaBirimi + "\r\n" +
            "11. ParaBirimi (string)           : " + k.ParaBirimi + "\r\n" +
            "12. AktifMi (bool)                : " + (k.AktifMi ? "Evet" : "Hayir") + "\r\n" +
            "13. OncelikSeviyesi (string)      : " + k.OncelikSeviyesi + "\r\n" +
            "14. Aciklama (string)             : " + (k.Aciklama ?? "-") + "\r\n\r\n" +
            "Rapor olusturma zamani (DateTime) : " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
    }
}
